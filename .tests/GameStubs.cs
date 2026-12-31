// Stand-ins for the game and mod types GrandTournamentScheduler.cs and GrandTournamentRoster.cs use. CampaignTime does the same arithmetic as the game's.
using System;
using System.Collections.Generic;

namespace TaleWorlds.Library
{
    public class MBReadOnlyList<T> : List<T> { }
    public class MBList<T> : MBReadOnlyList<T> { public MBList() { } public MBList(int capacity) { Capacity = capacity; } }
}

namespace TaleWorlds.Core { }

namespace TaleWorlds.Localization
{
    public class TextObject(string id)
    {
        public readonly string Id = id;
        public void SetTextVariable(string name, string value) { }
    }
}

namespace Bannerlord.ButterLib.Common.Helpers
{
    public static class LocalizationHelper
    {
        public static void SetNumericVariable(TaleWorlds.Localization.TextObject text, string name, int value) { }
    }
}

namespace TaleWorlds.CampaignSystem
{
    using Settlements;
    using TournamentGames;
    using ComponentInterfaces;

    public struct CampaignTime(long ticks)
    {
        public enum Seasons { Spring, Summer, Autumn, Winter }
        public const long Hour = 36_000_000, Day = 24 * Hour;
        public static int DaysInSeason = 21;
        public const int SeasonsInYear = 4;
        public static long NowTicks;
        public readonly long Ticks = ticks;

        public static CampaignTime Now => new(NowTicks);
        public bool IsFuture => NowTicks < Ticks;
        public int GetDayOfSeason => (int) (Ticks / Day % DaysInSeason);
        public Seasons GetSeasonOfYear => (Seasons) (Ticks / (Day * DaysInSeason) % SeasonsInYear);
        public int GetYear => (int) (Ticks / (Day * DaysInSeason * SeasonsInYear));
        public float CurrentHourInDay => (float) (Ticks % Day / (Hour / 3600)) / 3600f;
        public float RemainingDaysFromNow => (float) (Ticks - NowTicks) / Day;
        public static CampaignTime Days(float days) => new((long) (days * (float) Day));
        public static CampaignTime Hours(float hours) => new((long) (hours * (float) Hour));
        public static CampaignTime operator +(CampaignTime a, CampaignTime b) => new(a.Ticks + b.Ticks);
        public static CampaignTime operator -(CampaignTime a, CampaignTime b) => new(a.Ticks - b.Ticks);
    }

    public interface IFaction { }

    public class Clan
    {
        public bool IsUnderMercenaryService;
        public float Renown;
        public Kingdom Kingdom;
        public TaleWorlds.Library.MBReadOnlyList<Town> Fiefs = [];
    }

    public class Kingdom : IFaction
    {
        public static TaleWorlds.Library.MBReadOnlyList<Kingdom> All = [];
        public string Name;
        public bool IsEliminated;
        public CultureObject Culture;
        public Clan RulingClan;
        public TaleWorlds.Library.MBReadOnlyList<Town> Fiefs = [];
    }

    public class Hero
    {
        public enum CharacterStates { NotSpawned, Active, Dead }
        public static Hero MainHero;
        public CharacterStates HeroState = CharacterStates.Active;
        public static TaleWorlds.Library.MBReadOnlyList<Hero> AllAliveHeroes = [];
        public bool IsLord = true, IsWounded, IsNoncombatant;
        public string StringId = "";
        public float Age = 30;
        public Clan Clan;
        public CharacterObject CharacterObject;
        public MobileParty PartyBelongedTo;
        public IFaction MapFaction => Clan?.Kingdom;
        public Hero() => CharacterObject = new CharacterObject { HeroObject = this };
    }

    public class MobileParty { public object MapEvent, SiegeEvent; }

    public class CharacterObject
    {
        public static CharacterObject PlayerCharacter;
        public Hero HeroObject;
        public bool IsHero => HeroObject != null;
        public int Tier;
        public CharacterObject[] UpgradeTargets = [];
        public float Score;
    }

    public class CultureObject { public CharacterObject BasicTroop, EliteBasicTroop; }

    public static class FactionManager
    {
        public static readonly HashSet<(IFaction, IFaction)> Wars = [];
        public static bool IsAtWarAgainstFaction(IFaction a, IFaction b) => Wars.Contains((a, b)) || Wars.Contains((b, a));
    }

    public class GameModels { public AgeModel AgeModel = new(); public TournamentModel TournamentModel = new(); }

    public class Campaign
    {
        public static Campaign Current = new();
        public ITournamentManager TournamentManager = new TournamentManager();
        public GameModels Models = new();
    }

    public class CampaignEventDispatcher
    {
        public static CampaignEventDispatcher Instance = new();
        public void OnTournamentCancelled(Town town) { }
    }
}

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
    public class AgeModel { public int HeroComesOfAge = 18; }
    public class TournamentModel { public float GetTournamentSimulationScore(CharacterObject character) => character.Score; }
}

namespace TaleWorlds.CampaignSystem.Settlements
{
    public class Settlement { public IFaction MapFaction; }

    public class Town
    {
        public static TaleWorlds.Library.MBReadOnlyList<Town> AllTowns = [];
        public string Name;
        public bool IsTown = true, IsUnderSiege, InRebelliousState;
        public float Prosperity;
        public Settlement Settlement = new();
    }
}

namespace TaleWorlds.CampaignSystem.TournamentGames
{
    using ArenaOverhaul.Data;
    using Settlements;

    public interface ITournamentManager
    {
        object GetTournamentGame(Town town);
        void AddTournament(GrandTournamentGame game);
        void ResolveTournament(GrandTournamentGame game, Town town);
        List<KeyValuePair<Hero, int>> GetLeaderboard();
    }

    public static class FightTournamentGame { public const int ParticipantTroopMinimumTierLimit = 3; }

    public class TournamentManager : ITournamentManager
    {
        public readonly List<GrandTournamentGame> Games = [], Resolved = [];
        public List<KeyValuePair<Hero, int>> Leaderboard = [];
        public object GetTournamentGame(Town town) => Games.Find(g => g.Town == town);
        public void AddTournament(GrandTournamentGame game) => Games.Add(game);
        public void RemoveTournament(GrandTournamentGame game) => Games.Remove(game);
        public void ResolveTournament(GrandTournamentGame game, Town town) { Games.Remove(game); Resolved.Add(game); }
        public List<KeyValuePair<Hero, int>> GetLeaderboard() => [.. Leaderboard];
    }
}

namespace ArenaOverhaul.Data
{
    using ArenaOverhaul.Core;
    using TaleWorlds.CampaignSystem;
    using TaleWorlds.CampaignSystem.Settlements;

    public enum GrandTournamentSeason : byte { Spring, Summer, Autumn, Winter }

    public class GrandTournamentGame(Town town, Kingdom hostKingdom, CampaignTime start)
    {
        public Town Town = town;
        public Kingdom HostKingdom = hostKingdom;
        public bool IsKingdomTournament => HostKingdom != null;
        public int MaximumParticipantCount => 16;
        public CampaignTime StartTime = start, CreatedAt = CampaignTime.Now;
        public CampaignTime EndTime => StartTime + CampaignTime.Days(ModSettings.GrandTournamentDurationDays);
    }
}

namespace ArenaOverhaul.Core
{
    using ArenaOverhaul.Data;
    using TaleWorlds.Localization;

    public static class ModConfiguration { public const int GrandTournamentDayOfSeasonMax = 21; }

    public static class ModSettings
    {
        public static bool GrandTournamentEnabled = true, KingdomTournamentsEnabled = true, GrandTournamentAnnouncePopup;
        public static GrandTournamentSeason GrandTournamentSeason;
        public static int GrandTournamentDayOfSeason, KingdomTournamentDayOfSeason, GrandTournamentAnnounceDays,
            GrandTournamentDurationDays, KingdomTournamentIntervalSeasons;
    }

    public static class MessageHelper
    {
        public static string Last;
        public static void QuickInformationMessage(TextObject text) { }
        public static void SimpleMessage(TextObject text) => Last = text.Id;
    }

    public static class Texts
    {
        public static class Ids
        {
            public const string GrandTournamentAnnounced = "grand", KingdomTournamentAnnounced = "seasonal", YearlyKingdomTournamentAnnounced = "yearly";
        }
    }
}

namespace ArenaOverhaul.Managers
{
    using ArenaOverhaul.Data;
    using TaleWorlds.CampaignSystem;

    public class AOArenaBehaviorManager
    {
        public static AOArenaBehaviorManager Instance = new();
        public int LastGrandTournamentRound = -1, LastKingdomTournamentRound = -1;
    }

    public static class GrandTournamentNotifier { public static void NotifyAnnounced(GrandTournamentGame game) { } }
}
