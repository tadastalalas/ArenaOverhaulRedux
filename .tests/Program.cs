// Runs the real tournament schedule day by day and compares what was held with what the settings promise, and checks who fights.
using System;
using System.Collections.Generic;
using System.Linq;

using ArenaOverhaul.Core;
using ArenaOverhaul.Data;
using ArenaOverhaul.Managers;

using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.TournamentGames;

const int StartYear = 1084;
int checks = 0, failed = 0;
void Check(bool ok, string what) { checks++; if (!ok && ++failed <= 15) Console.WriteLine("FAILED: " + what); }

TournamentManager manager = null!;
Kingdom north = null!, south = null!;

void NewWorld(int daysInSeason, int season, int day)
{
    CampaignTime.DaysInSeason = daysInSeason;
    SetDay((StartYear * 4 + season) * daysInSeason + day);
    Campaign.Current.TournamentManager = manager = new TournamentManager();
    AOArenaBehaviorManager.Instance = new AOArenaBehaviorManager();
    Town.AllTowns.Clear(); Kingdom.All.Clear(); Hero.AllAliveHeroes.Clear(); FactionManager.Wars.Clear();
    north = NewKingdom("north"); south = NewKingdom("south");
    manager.Leaderboard = [new(Hero.AllAliveHeroes[0], 5)];
}
Kingdom NewKingdom(string name)
{
    Kingdom kingdom = new() { Name = name };
    kingdom.RulingClan = new Clan { Kingdom = kingdom };
    for (int i = 0; i < 3; i++)
    {
        Town town = new() { Name = name + i, Prosperity = 100 - i };
        town.Settlement.MapFaction = kingdom;
        kingdom.Fiefs.Add(town); Town.AllTowns.Add(town);
    }
    Kingdom.All.Add(kingdom);
    //Noble troops of tier 2 to 6, with a branch, and 20 lords.
    CharacterObject top = new() { Tier = 6 }, five = new() { Tier = 5, UpgradeTargets = [top] }, other = new() { Tier = 5 };
    CharacterObject four = new() { Tier = 4, UpgradeTargets = [five, other] }, three = new() { Tier = 3, UpgradeTargets = [four] };
    kingdom.Culture = new CultureObject { EliteBasicTroop = new CharacterObject { Tier = 2, UpgradeTargets = [three] } };
    for (int i = 0; i < 20; i++)
    {
        Hero lord = new() { Clan = kingdom.RulingClan, StringId = name + i };
        lord.CharacterObject.Score = 10 - i * 0.1f;
        Hero.AllAliveHeroes.Add(lord);
    }
    return kingdom;
}
//The daily tick comes a moment after 9:00.
void SetDay(int day) => CampaignTime.NowTicks = day * CampaignTime.Day + 9 * CampaignTime.Hour + 1234567;
int Today() => (int) (CampaignTime.NowTicks / CampaignTime.Day);
void Run(int days) { for (int i = 0; i < days; i++) { GrandTournamentScheduler.OnDailyTick(); SetDay(Today() + 1); } }
void Settings(int season, int grandDay, int kingdomDay, int announce, int duration, int interval)
{
    ModSettings.GrandTournamentSeason = (GrandTournamentSeason) season;
    ModSettings.GrandTournamentDayOfSeason = grandDay; ModSettings.KingdomTournamentDayOfSeason = kingdomDay;
    ModSettings.GrandTournamentAnnounceDays = announce; ModSettings.GrandTournamentDurationDays = duration;
    ModSettings.KingdomTournamentIntervalSeasons = interval;
}
//Day on which a tournament opened, counted from day 0 of the calendar.
int StartDay(GrandTournamentGame g) => (int) Math.Round((double) g.StartTime.Ticks / CampaignTime.Day);
//Announced as many days ahead as the setting says, or as soon as the one before is over.
bool OnTime(List<GrandTournamentGame> games, int first, int announce, int duration)
{
    int free = first;
    foreach (GrandTournamentGame g in games)
    {
        if ((int) (g.CreatedAt.Ticks / CampaignTime.Day) != Math.Max(free, StartDay(g) - announce)) return false;
        free = StartDay(g) + duration;
    }
    return true;
}
List<int> Held(Kingdom? host) => manager.Resolved.Where(g => g.HostKingdom == host).Select(StartDay).ToList();

//1. Every combination: what the settings promise is held, on that day, once, and nothing else.
int[] days = [1, 2, 7, 8, 11, 14, 15, 20, 21], announces = [0, 1, 5, 6, 7, 12, 13, 20], durations = [1, 2, 7];
foreach (int length in new[] { 21, 6 })
{
    bool fast = length == 6;
    int years = fast ? 5 : 3;
    foreach (int season in new[] { 0, 1, 2, 3 }) foreach (int grandDay in days) foreach (int kingdomDay in days)
    foreach (int announce in announces) foreach (int duration in durations) for (int interval = 1; interval <= 8; interval++)
    {
        //The full grid of both day settings only with the default announcement and duration.
        if (kingdomDay != grandDay && (announce != 7 || duration != 2)) continue;
        NewWorld(length, season: 1, day: 0);
        Settings(season, grandDay, kingdomDay, announce, duration, interval);
        int first = Today(), last = first + years * 4 * length;
        Run(last - first);

        List<int> grand = [], kingdom = [];
        for (int round = StartYear * 4 + 1; round * length < last; round++)
        {
            bool isGrand = round % 4 == season;
            int day = isGrand ? grandDay : kingdomDay;
            int opens = round * length + (fast ? (day - 1) * 6 / 21 : day - 1);
            if (opens + duration <= first || opens + duration >= last) continue;
            if (isGrand) grand.Add(opens);
            else if (fast || interval is 4 or 8 ? round % 4 == (season + 2) % 4 && (interval <= 4 || round / 4 % 2 == 0) : round % interval == 0) kingdom.Add(opens);
        }
        string name = $"{length} days, grand season {season} day {grandDay}, kingdom day {kingdomDay}, announce {announce}, duration {duration}, interval {interval}";
        Check(Held(null).SequenceEqual(grand), "grand: " + name);
        Check(Held(north).SequenceEqual(kingdom), "north: " + name);
        Check(Held(south).SequenceEqual(kingdom), "south: " + name);
        Check(kingdom.Count > 0, "no kingdom tournament in all the years: " + name);
        foreach (Kingdom? host in new[] { null, north, south })
            Check(OnTime(manager.Resolved.Where(g => g.HostKingdom == host).ToList(), first, announce, duration), "announced on another day: " + name);
    }
}

//2. The defaults in fast mode: kingdoms on Autumn 3, the Grand Tournament on Spring 3, 12 days apart, called yearly.
Settings(0, 11, 11, 7, 2, 3);
NewWorld(6, 1, 0); Run(48);
Check(Held(north).SequenceEqual([(1084 * 4 + 2) * 6 + 2, (1085 * 4 + 2) * 6 + 2]), "defaults, kingdom days");
Check(Held(null).SequenceEqual([1085 * 24 + 2, 1086 * 24 + 2]), "defaults, grand days");
Check(MessageHelper.Last == "grand" || MessageHelper.Last == "yearly", "defaults, text");
NewWorld(6, 1, 0); Run(3); Check(MessageHelper.Last == "yearly", "yearly text in fast mode");
NewWorld(21, 1, 0); Run(30); Check(MessageHelper.Last == "seasonal", "seasonal text in a normal campaign");
Settings(0, 11, 11, 7, 2, 4); NewWorld(21, 1, 0); Run(30); Check(MessageHelper.Last == "yearly", "yearly text with an interval of a year");
Settings(0, 11, 11, 7, 2, 3);

//3. A venue lost before the opening is replaced, one lost after it is not.
foreach (int length in new[] { 21, 6 })
{
    NewWorld(length, 2, 0);
    int opens = (1084 * 4 + 2) * length + (length == 6 ? 2 : 10);
    Run(opens - 1 - Today());
    GrandTournamentGame? before = manager.Games.Find(g => g.HostKingdom == north);
    Check(before != null, $"announced before the opening, {length} days");
    if (before == null) continue;
    before.Town.Settlement.MapFaction = south; before.Town.IsUnderSiege = true;
    Run(1);
    GrandTournamentGame? after = manager.Games.Find(g => g.HostKingdom == north);
    Check(after != null && after != before && StartDay(after) == opens, $"new venue before the opening, {length} days");
    if (after == null) continue;
    SetDay(opens); Run(1);
    after.Town.InRebelliousState = true;
    Run(3);
    Check(Held(north).Count == 0 && manager.Games.All(g => g.HostKingdom != north), $"no second venue after the opening, {length} days");
    Check(Held(south).Count == 1, $"the other kingdom is not touched, {length} days");
}

//4. A fast mode save of the old version: its late kingdom tournament (announced Autumn 4, opens Winter 5) is still held, and
//   the next year goes by the new rule. Loaded on every day of that time.
for (int day = 0; day < 24; day++)
{
    NewWorld(6, 1, 0); SetDay(Today() + day);
    int oldOpens = (1084 * 4 + 3) * 6 + 4;
    bool announced = Today() >= oldOpens - 7 && Today() < oldOpens + 2;
    if (announced)
    {
        manager.Games.Add(new GrandTournamentGame(north.Fiefs[0], north, new CampaignTime(oldOpens * CampaignTime.Day)));
        if (Today() >= oldOpens) AOArenaBehaviorManager.Instance.LastKingdomTournamentRound = 1084 * 4 + 2;
    }
    int loaded = Today();
    Run((1086 * 24) - loaded);
    List<int> held = Held(north);
    Check(!announced || held.Contains(oldOpens), $"old tournament kept, loaded on day {day}");
    Check(held.Contains((1085 * 4 + 2) * 6 + 2), $"next year held, loaded on day {day}");
    Check(held.Count <= 2, $"no extra tournament, loaded on day {day}: {string.Join(",", held)}");
}

//5. Who fights in a kingdom tournament: 16 places, the kingdom's own free lords, then its noble troops, never lords of another kingdom.
CharacterObject player = CharacterObject.PlayerCharacter = new CharacterObject { HeroObject = Hero.MainHero };
Hero.MainHero = new Hero { CharacterObject = player }; player.HeroObject = Hero.MainHero;
foreach (bool withPlayer in new[] { false, true }) for (int busy = 0; busy <= 20; busy++) for (int reason = 0; reason < 5; reason++)
{
    NewWorld(6, 1, 0);
    List<Hero> lords = Hero.AllAliveHeroes.Where(h => h.Clan.Kingdom == north).ToList();
    foreach (Hero lord in lords.Take(busy))
    {
        if (reason == 0) lord.IsWounded = true;
        else if (reason == 1) lord.HeroState = Hero.CharacterStates.NotSpawned;
        else if (reason == 2) lord.PartyBelongedTo = new MobileParty { MapEvent = new object() };
        else if (reason == 3) lord.PartyBelongedTo = new MobileParty { SiegeEvent = new object() };
        else lord.Clan = south.RulingClan;
    }
    List<CharacterObject> fighters = GrandTournamentRoster.Build(new GrandTournamentGame(north.Fiefs[0], north, CampaignTime.Now), withPlayer);
    string name = $"{busy} lords away (reason {reason}), player {withPlayer}";
    int free = 20 - busy, places = withPlayer ? 15 : 16;
    Check(fighters.Count == 16, "full bracket: " + name);
    Check(fighters.Contains(player) == withPlayer, "player: " + name);
    List<CharacterObject> heroes = fighters.Where(c => c.IsHero && c != player).ToList(), troops = fighters.Where(c => !c.IsHero).ToList();
    Check(heroes.Count == Math.Min(free, places) && heroes.Distinct().Count() == heroes.Count, "all free lords fight, once: " + name);
    Check(heroes.All(c => c.HeroObject.Clan.Kingdom == north), "own lords only: " + name);
    Check(troops.All(c => c.Tier >= 3), "troops of tier 3 and more: " + name);
}

//6. The Grand Tournament still takes lords of every kingdom that is not at war with the host.
NewWorld(6, 1, 0);
List<CharacterObject> champions = GrandTournamentRoster.Build(new GrandTournamentGame(north.Fiefs[0], null, CampaignTime.Now), false);
Check(champions.Count == 16 && champions.Any(c => c.HeroObject.Clan.Kingdom == south) && champions.Any(c => c.HeroObject.Clan.Kingdom == north), "Grand Tournament, lords of both");
FactionManager.Wars.Add((north, south));
champions = GrandTournamentRoster.Build(new GrandTournamentGame(north.Fiefs[0], null, CampaignTime.Now), false);
Check(champions.Count == 16 && champions.All(c => c.HeroObject.Clan.Kingdom == north), "Grand Tournament, no enemies of the host");

//7. Switched off: nothing is held.
ModSettings.GrandTournamentEnabled = ModSettings.KingdomTournamentsEnabled = false;
NewWorld(6, 1, 0); Run(48);
Check(manager.Resolved.Count == 0 && manager.Games.Count == 0, "switched off");

Console.WriteLine($"{checks} checks, {failed} failed");
return failed == 0 ? 0 : 1;
