using ArenaOverhaul.Data;
using ArenaOverhaul.Diagnostics;

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

using TaleWorlds.CampaignSystem;

namespace ArenaOverhaul.Core;

// The only place mod code reads settings from. MCM loaded -> MCM. MCM not loaded -> ModConfiguration.xml.
internal static class ModSettings
{
    private static ModConfiguration _xml = new();
    private static XmlSerializer? _serializer;
    private static McmBridge? _mcm;
    private static bool _heroPracticeSettingsInMcm;

    #region Default Arena Practice settings for heroes
    internal static bool HeroDefaultEnableLoadoutChoice => _mcm != null ? _mcm.HeroDefaultEnableLoadoutChoice() : _xml.HeroPracticeDefaults.HeroDefaultEnableLoadoutChoice;
    internal static bool HeroDefaultOnlyPriorityLoadouts => _mcm != null ? _mcm.HeroDefaultOnlyPriorityLoadouts() : _xml.HeroPracticeDefaults.HeroDefaultOnlyPriorityLoadouts;
    internal static bool HeroDefaultPrioritizeExpensiveEquipment => _mcm != null ? _mcm.HeroDefaultPrioritizeExpensiveEquipment() : _xml.HeroPracticeDefaults.HeroDefaultPrioritizeExpensiveEquipment;
    #endregion

    #region Arena Practice settings
    internal static bool PracticeEnableAgentSwitching => _mcm != null ? _mcm.PracticeEnableAgentSwitching() : _xml.ArenaPractice.PracticeEnableAgentSwitching;
    internal static int PracticeTotalParticipants => _mcm != null ? _mcm.PracticeTotalParticipants() : _xml.ArenaPractice.PracticeTotalParticipants;
    internal static int PracticeActiveParticipants => _mcm != null ? _mcm.PracticeActiveParticipants() : _xml.ArenaPractice.PracticeActiveParticipants;
    internal static int PracticeActiveParticipantsMinimum => _mcm != null ? _mcm.PracticeActiveParticipantsMinimum() : _xml.ArenaPractice.PracticeActiveParticipantsMinimum;
    internal static int PracticeInitialParticipants => _mcm != null ? _mcm.PracticeInitialParticipants() : _xml.ArenaPractice.PracticeInitialParticipants;
    internal static int PracticeAITeamsCount => _mcm != null ? _mcm.PracticeAITeamsCount() : _xml.ArenaPractice.PracticeAITeamsCount;
    internal static bool PracticeEnableLoadoutChoice => _mcm != null ? _mcm.PracticeEnableLoadoutChoice() : _xml.ArenaPractice.PracticeEnableLoadoutChoice;
    internal static int PracticeLoadoutChoiceCost => _mcm != null ? _mcm.PracticeLoadoutChoiceCost() : _xml.ArenaPractice.PracticeLoadoutChoiceCost;
    internal static PracticeEquipmentType PracticeEquipment => _mcm != null ? _mcm.PracticeEquipment() : _xml.ArenaPractice.PracticeEquipment;
    internal static int PracticeValorReward1 => _mcm != null ? _mcm.PracticeValorReward1() : _xml.ArenaPractice.PracticeValorReward1;
    internal static int PracticeValorReward2 => _mcm != null ? _mcm.PracticeValorReward2() : _xml.ArenaPractice.PracticeValorReward2;
    internal static int PracticeValorReward3 => _mcm != null ? _mcm.PracticeValorReward3() : _xml.ArenaPractice.PracticeValorReward3;
    internal static int PracticeValorReward4 => _mcm != null ? _mcm.PracticeValorReward4() : _xml.ArenaPractice.PracticeValorReward4;
    internal static int PracticeValorReward5 => _mcm != null ? _mcm.PracticeValorReward5() : _xml.ArenaPractice.PracticeValorReward5;
    internal static ChampionPrizeCalculationType PracticeChampionPrizeCalculation => _mcm != null ? _mcm.PracticeChampionPrizeCalculation() : _xml.ArenaPractice.PracticeChampionPrizeCalculation;
    internal static int PracticeChampionReward => _mcm != null ? _mcm.PracticeChampionReward() : _xml.ArenaPractice.PracticeChampionReward;
    internal static float PracticeExperienceRate => _mcm != null ? _mcm.PracticeExperienceRate() : _xml.ArenaPractice.PracticeExperienceRate;
    #endregion

    #region Expansive Arena Practice settings
    internal static bool ExpansivePracticeEnableAgentSwitching => _mcm != null ? _mcm.ExpansivePracticeEnableAgentSwitching() : _xml.ExpansiveArenaPractice.ExpansivePracticeEnableAgentSwitching;
    internal static int ExpansivePracticeTotalParticipants => _mcm != null ? _mcm.ExpansivePracticeTotalParticipants() : _xml.ExpansiveArenaPractice.ExpansivePracticeTotalParticipants;
    internal static int ExpansivePracticeActiveParticipants => _mcm != null ? _mcm.ExpansivePracticeActiveParticipants() : _xml.ExpansiveArenaPractice.ExpansivePracticeActiveParticipants;
    internal static int ExpansivePracticeActiveParticipantsMinimum => _mcm != null ? _mcm.ExpansivePracticeActiveParticipantsMinimum() : _xml.ExpansiveArenaPractice.ExpansivePracticeActiveParticipantsMinimum;
    internal static int ExpansivePracticeInitialParticipants => _mcm != null ? _mcm.ExpansivePracticeInitialParticipants() : _xml.ExpansiveArenaPractice.ExpansivePracticeInitialParticipants;
    internal static int ExpansivePracticeAITeamsCount => _mcm != null ? _mcm.ExpansivePracticeAITeamsCount() : _xml.ExpansiveArenaPractice.ExpansivePracticeAITeamsCount;
    internal static bool ExpansivePracticeEnableLoadoutChoice => _mcm != null ? _mcm.ExpansivePracticeEnableLoadoutChoice() : _xml.ExpansiveArenaPractice.ExpansivePracticeEnableLoadoutChoice;
    internal static int ExpansivePracticeLoadoutChoiceCost => _mcm != null ? _mcm.ExpansivePracticeLoadoutChoiceCost() : _xml.ExpansiveArenaPractice.ExpansivePracticeLoadoutChoiceCost;
    internal static PracticeEquipmentType ExpansivePracticeEquipment => _mcm != null ? _mcm.ExpansivePracticeEquipment() : _xml.ExpansiveArenaPractice.ExpansivePracticeEquipment;
    internal static int ExpansivePracticeValorReward1 => _mcm != null ? _mcm.ExpansivePracticeValorReward1() : _xml.ExpansiveArenaPractice.ExpansivePracticeValorReward1;
    internal static int ExpansivePracticeValorReward2 => _mcm != null ? _mcm.ExpansivePracticeValorReward2() : _xml.ExpansiveArenaPractice.ExpansivePracticeValorReward2;
    internal static int ExpansivePracticeValorReward3 => _mcm != null ? _mcm.ExpansivePracticeValorReward3() : _xml.ExpansiveArenaPractice.ExpansivePracticeValorReward3;
    internal static int ExpansivePracticeValorReward4 => _mcm != null ? _mcm.ExpansivePracticeValorReward4() : _xml.ExpansiveArenaPractice.ExpansivePracticeValorReward4;
    internal static int ExpansivePracticeValorReward5 => _mcm != null ? _mcm.ExpansivePracticeValorReward5() : _xml.ExpansiveArenaPractice.ExpansivePracticeValorReward5;
    internal static ChampionPrizeCalculationType ExpansivePracticeChampionPrizeCalculation => _mcm != null ? _mcm.ExpansivePracticeChampionPrizeCalculation() : _xml.ExpansiveArenaPractice.ExpansivePracticeChampionPrizeCalculation;
    internal static int ExpansivePracticeChampionReward => _mcm != null ? _mcm.ExpansivePracticeChampionReward() : _xml.ExpansiveArenaPractice.ExpansivePracticeChampionReward;
    internal static bool ExpansivePracticeEnableViewerExperienceGain => _mcm != null ? _mcm.ExpansivePracticeEnableViewerExperienceGain() : _xml.ExpansiveArenaPractice.ExpansivePracticeEnableViewerExperienceGain;
    internal static float ExpansivePracticeExperienceRate => _mcm != null ? _mcm.ExpansivePracticeExperienceRate() : _xml.ExpansiveArenaPractice.ExpansivePracticeExperienceRate;
    #endregion

    #region Parry Practice settings
    internal static bool ParryPracticeEnabled => _mcm != null ? _mcm.ParryPracticeEnabled() : _xml.ParryPractice.ParryPracticeEnabled;
    internal static int ParryPracticeSetupCost => _mcm != null ? _mcm.ParryPracticeSetupCost() : _xml.ParryPractice.ParryPracticeSetupCost;
    internal static bool ParryPracticeEnableAgentSwitching => _mcm != null ? _mcm.ParryPracticeEnableAgentSwitching() : _xml.ParryPractice.ParryPracticeEnableAgentSwitching;
    internal static int ParryPracticeTotalParticipants => _mcm != null ? _mcm.ParryPracticeTotalParticipants() : _xml.ParryPractice.ParryPracticeTotalParticipants;
    internal static int ParryPracticeActiveParticipants => _mcm != null ? _mcm.ParryPracticeActiveParticipants() : _xml.ParryPractice.ParryPracticeActiveParticipants;
    internal static int ParryPracticeActiveParticipantsMinimum => _mcm != null ? _mcm.ParryPracticeActiveParticipantsMinimum() : _xml.ParryPractice.ParryPracticeActiveParticipantsMinimum;
    internal static int ParryPracticeInitialParticipants => _mcm != null ? _mcm.ParryPracticeInitialParticipants() : _xml.ParryPractice.ParryPracticeInitialParticipants;
    internal static int ParryPracticeAITeamsCount => _mcm != null ? _mcm.ParryPracticeAITeamsCount() : _xml.ParryPractice.ParryPracticeAITeamsCount;
    internal static bool ParryPracticeEnableLoadoutChoice => _mcm != null ? _mcm.ParryPracticeEnableLoadoutChoice() : _xml.ParryPractice.ParryPracticeEnableLoadoutChoice;
    internal static int ParryPracticeLoadoutChoiceCost => _mcm != null ? _mcm.ParryPracticeLoadoutChoiceCost() : _xml.ParryPractice.ParryPracticeLoadoutChoiceCost;
    internal static PracticeEquipmentType ParryPracticeEquipment => _mcm != null ? _mcm.ParryPracticeEquipment() : _xml.ParryPractice.ParryPracticeEquipment;
    internal static float ParryPracticeExperienceRate => _mcm != null ? _mcm.ParryPracticeExperienceRate() : _xml.ParryPractice.ParryPracticeExperienceRate;
    #endregion

    #region Team Arena Practice settings
    internal static bool TeamPracticeEnabled => _mcm != null ? _mcm.TeamPracticeEnabled() : _xml.TeamArenaPractice.TeamPracticeEnabled;
    internal static int TeamPracticeSetupCost => _mcm != null ? _mcm.TeamPracticeSetupCost() : _xml.TeamArenaPractice.TeamPracticeSetupCost;
    internal static bool TeamPracticeEnableAgentSwitching => _mcm != null ? _mcm.TeamPracticeEnableAgentSwitching() : _xml.TeamArenaPractice.TeamPracticeEnableAgentSwitching;
    internal static int TeamPracticeTotalParticipants => _mcm != null ? _mcm.TeamPracticeTotalParticipants() : _xml.TeamArenaPractice.TeamPracticeTotalParticipants;
    internal static int TeamPracticeActiveParticipants => _mcm != null ? _mcm.TeamPracticeActiveParticipants() : _xml.TeamArenaPractice.TeamPracticeActiveParticipants;
    internal static int TeamPracticeActiveParticipantsMinimum => _mcm != null ? _mcm.TeamPracticeActiveParticipantsMinimum() : _xml.TeamArenaPractice.TeamPracticeActiveParticipantsMinimum;
    internal static int TeamPracticeInitialParticipants => _mcm != null ? _mcm.TeamPracticeInitialParticipants() : _xml.TeamArenaPractice.TeamPracticeInitialParticipants;
    internal static int TeamPracticeAITeamsCount => _mcm != null ? _mcm.TeamPracticeAITeamsCount() : _xml.TeamArenaPractice.TeamPracticeAITeamsCount;
    internal static bool TeamPracticeEnableLoadoutChoice => _mcm != null ? _mcm.TeamPracticeEnableLoadoutChoice() : _xml.TeamArenaPractice.TeamPracticeEnableLoadoutChoice;
    internal static int TeamPracticeLoadoutChoiceCost => _mcm != null ? _mcm.TeamPracticeLoadoutChoiceCost() : _xml.TeamArenaPractice.TeamPracticeLoadoutChoiceCost;
    internal static PracticeEquipmentType TeamPracticeEquipment => _mcm != null ? _mcm.TeamPracticeEquipment() : _xml.TeamArenaPractice.TeamPracticeEquipment;
    internal static int TeamPracticeValorReward1 => _mcm != null ? _mcm.TeamPracticeValorReward1() : _xml.TeamArenaPractice.TeamPracticeValorReward1;
    internal static int TeamPracticeValorReward2 => _mcm != null ? _mcm.TeamPracticeValorReward2() : _xml.TeamArenaPractice.TeamPracticeValorReward2;
    internal static int TeamPracticeValorReward3 => _mcm != null ? _mcm.TeamPracticeValorReward3() : _xml.TeamArenaPractice.TeamPracticeValorReward3;
    internal static int TeamPracticeValorReward4 => _mcm != null ? _mcm.TeamPracticeValorReward4() : _xml.TeamArenaPractice.TeamPracticeValorReward4;
    internal static int TeamPracticeValorReward5 => _mcm != null ? _mcm.TeamPracticeValorReward5() : _xml.TeamArenaPractice.TeamPracticeValorReward5;
    internal static ChampionPrizeCalculationType TeamPracticeChampionPrizeCalculation => _mcm != null ? _mcm.TeamPracticeChampionPrizeCalculation() : _xml.TeamArenaPractice.TeamPracticeChampionPrizeCalculation;
    internal static int TeamPracticeChampionReward => _mcm != null ? _mcm.TeamPracticeChampionReward() : _xml.TeamArenaPractice.TeamPracticeChampionReward;
    internal static bool TeamPracticeEnableViewerExperienceGain => _mcm != null ? _mcm.TeamPracticeEnableViewerExperienceGain() : _xml.TeamArenaPractice.TeamPracticeEnableViewerExperienceGain;
    internal static float TeamPracticeExperienceRate => _mcm != null ? _mcm.TeamPracticeExperienceRate() : _xml.TeamArenaPractice.TeamPracticeExperienceRate;
    internal static int TeamPracticeTeamOneColor => _mcm != null ? _mcm.TeamPracticeTeamOneColor() : _xml.TeamArenaPractice.TeamPracticeTeamOneColor;
    internal static int TeamPracticeTeamTwoColor => _mcm != null ? _mcm.TeamPracticeTeamTwoColor() : _xml.TeamArenaPractice.TeamPracticeTeamTwoColor;
    internal static int TeamPracticeTeamThreeColor => _mcm != null ? _mcm.TeamPracticeTeamThreeColor() : _xml.TeamArenaPractice.TeamPracticeTeamThreeColor;
    internal static int TeamPracticeTeamFourColor => _mcm != null ? _mcm.TeamPracticeTeamFourColor() : _xml.TeamArenaPractice.TeamPracticeTeamFourColor;
    internal static int TeamPracticeTeamFiveColor => _mcm != null ? _mcm.TeamPracticeTeamFiveColor() : _xml.TeamArenaPractice.TeamPracticeTeamFiveColor;
    internal static int TeamPracticeTeamSixColor => _mcm != null ? _mcm.TeamPracticeTeamSixColor() : _xml.TeamArenaPractice.TeamPracticeTeamSixColor;
    #endregion

    #region Tournament settings
    internal static int TournamentMaximumBet => _mcm != null ? _mcm.TournamentMaximumBet() : _xml.Tournaments.TournamentMaximumBet;
    internal static bool TournamentEnableRandomizedBettingOdds => _mcm != null ? _mcm.TournamentEnableRandomizedBettingOdds() : _xml.Tournaments.TournamentEnableRandomizedBettingOdds;
    internal static bool TournamentAllowNotablesParticipation => _mcm != null ? _mcm.TournamentAllowNotablesParticipation() : _xml.Tournaments.TournamentAllowNotablesParticipation;
    internal static PrizeRerollCondition TournamentPrizeRerollCondition => _mcm != null ? _mcm.TournamentPrizeRerollCondition() : _xml.Tournaments.TournamentPrizeRerollCondition;
    internal static bool TournamentEnableGoldPrizes => _mcm != null ? _mcm.TournamentEnableGoldPrizes() : _xml.Tournaments.TournamentEnableGoldPrizes;
    internal static bool TournamentEnablePrizeScaling => _mcm != null ? _mcm.TournamentEnablePrizeScaling() : _xml.Tournaments.TournamentEnablePrizeScaling;
    internal static bool TournamentEnableHighQualityPrizes => _mcm != null ? _mcm.TournamentEnableHighQualityPrizes() : _xml.Tournaments.TournamentEnableHighQualityPrizes;
    internal static CultureRestrictedPrizesMode TournamentCultureRestrictedPrizes => _mcm != null ? _mcm.TournamentCultureRestrictedPrizes() : _xml.Tournaments.TournamentCultureRestrictedPrizes;
    internal static int TournamentRoundWonReward => _mcm != null ? _mcm.TournamentRoundWonReward() : _xml.Tournaments.TournamentRoundWonReward;
    internal static int TournamentBaseRenownReward => _mcm != null ? _mcm.TournamentBaseRenownReward() : _xml.Tournaments.TournamentBaseRenownReward;
    internal static int TournamentTakedownRenownReward => _mcm != null ? _mcm.TournamentTakedownRenownReward() : _xml.Tournaments.TournamentTakedownRenownReward;
    internal static int TournamentInfluenceReward => _mcm != null ? _mcm.TournamentInfluenceReward() : _xml.Tournaments.TournamentInfluenceReward;
    internal static float TournamentExperienceRate => _mcm != null ? _mcm.TournamentExperienceRate() : _xml.Tournaments.TournamentExperienceRate;
    internal static bool TournamentEnableInjuries => _mcm != null ? _mcm.TournamentEnableInjuries() : _xml.Tournaments.TournamentEnableInjuries;
    internal static int TournamentInjuryHitPointsLoss => _mcm != null ? _mcm.TournamentInjuryHitPointsLoss() : _xml.Tournaments.TournamentInjuryHitPointsLoss;
    internal static bool TournamentHostingEnabled => _mcm != null ? _mcm.TournamentHostingEnabled() : _xml.Tournaments.TournamentHostingEnabled;
    internal static int TournamentHostingBaseGold => _mcm != null ? _mcm.TournamentHostingBaseGold() : _xml.Tournaments.TournamentHostingBaseGold;
    internal static int TournamentHostingBaseInfluence => _mcm != null ? _mcm.TournamentHostingBaseInfluence() : _xml.Tournaments.TournamentHostingBaseInfluence;
    internal static int TournamentHostingCooldownDays => _mcm != null ? _mcm.TournamentHostingCooldownDays() : _xml.Tournaments.TournamentHostingCooldownDays;
    internal static bool TournamentHostingRequireAffiliation => _mcm != null ? _mcm.TournamentHostingRequireAffiliation() : _xml.Tournaments.TournamentHostingRequireAffiliation;
    internal static bool GrandTournamentEnabled => _mcm != null ? _mcm.GrandTournamentEnabled() : _xml.Tournaments.GrandTournamentEnabled;
    internal static bool KingdomTournamentsEnabled => _mcm != null ? _mcm.KingdomTournamentsEnabled() : _xml.Tournaments.KingdomTournamentsEnabled;
    internal static GrandTournamentSeason GrandTournamentSeason => _mcm != null ? _mcm.GrandTournamentSeason() : _xml.Tournaments.GrandTournamentSeason;
    internal static int GrandTournamentDayOfSeason => _mcm != null ? _mcm.GrandTournamentDayOfSeason() : _xml.Tournaments.GrandTournamentDayOfSeason;
    internal static int KingdomTournamentDayOfSeason => _mcm != null ? _mcm.KingdomTournamentDayOfSeason() : _xml.Tournaments.KingdomTournamentDayOfSeason;
    internal static int GrandTournamentAnnounceDays => _mcm != null ? _mcm.GrandTournamentAnnounceDays() : _xml.Tournaments.GrandTournamentAnnounceDays;
    internal static int GrandTournamentDurationDays => _mcm != null ? _mcm.GrandTournamentDurationDays() : _xml.Tournaments.GrandTournamentDurationDays;
    internal static bool GrandTournamentLegendaryPrize => _mcm != null ? _mcm.GrandTournamentLegendaryPrize() : _xml.Tournaments.GrandTournamentLegendaryPrize;
    internal static int GrandTournamentGoldPrize => _mcm != null ? _mcm.GrandTournamentGoldPrize() : _xml.Tournaments.GrandTournamentGoldPrize;
    internal static int GrandTournamentRenownReward => _mcm != null ? _mcm.GrandTournamentRenownReward() : _xml.Tournaments.GrandTournamentRenownReward;
    internal static int GrandTournamentInfluenceReward => _mcm != null ? _mcm.GrandTournamentInfluenceReward() : _xml.Tournaments.GrandTournamentInfluenceReward;
    internal static int GrandTournamentLeaderboardWeight => _mcm != null ? _mcm.GrandTournamentLeaderboardWeight() : _xml.Tournaments.GrandTournamentLeaderboardWeight;
    internal static int KingdomTournamentLeaderboardWeight => _mcm != null ? _mcm.KingdomTournamentLeaderboardWeight() : _xml.Tournaments.KingdomTournamentLeaderboardWeight;
    internal static int KingdomTournamentRewardPercent => _mcm != null ? _mcm.KingdomTournamentRewardPercent() : _xml.Tournaments.KingdomTournamentRewardPercent;
    internal static bool GrandTournamentAnnouncePopup => _mcm != null ? _mcm.GrandTournamentAnnouncePopup() : _xml.Tournaments.GrandTournamentAnnouncePopup;
    internal static bool GrandTournamentResultPopup => _mcm != null ? _mcm.GrandTournamentResultPopup() : _xml.Tournaments.GrandTournamentResultPopup;
    internal static int KingdomTournamentIntervalSeasons => _mcm != null ? _mcm.KingdomTournamentIntervalSeasons() : _xml.Tournaments.KingdomTournamentIntervalSeasons;
    internal static bool TeamTournamentEnabled => _mcm != null ? _mcm.TeamTournamentEnabled() : _xml.Tournaments.TeamTournamentEnabled;
    internal static int TeamTournamentTeamSizeMin => _mcm != null ? _mcm.TeamTournamentTeamSizeMin() : _xml.Tournaments.TeamTournamentTeamSizeMin;
    internal static int TeamTournamentTeamSizeMax => _mcm != null ? _mcm.TeamTournamentTeamSizeMax() : _xml.Tournaments.TeamTournamentTeamSizeMax;
    internal static int TeamTournamentTeamsCountMax => _mcm != null ? _mcm.TeamTournamentTeamsCountMax() : _xml.Tournaments.TeamTournamentTeamsCountMax;
    internal static bool TeamTournamentScoresForWinningTeam => _mcm != null ? _mcm.TeamTournamentScoresForWinningTeam() : _xml.Tournaments.TeamTournamentScoresForWinningTeam;
    internal static int TeamTournamentTeamOneColor => _mcm != null ? _mcm.TeamTournamentTeamOneColor() : _xml.Tournaments.TeamTournamentTeamOneColor;
    internal static int TeamTournamentTeamTwoColor => _mcm != null ? _mcm.TeamTournamentTeamTwoColor() : _xml.Tournaments.TeamTournamentTeamTwoColor;
    internal static int TeamTournamentTeamThreeColor => _mcm != null ? _mcm.TeamTournamentTeamThreeColor() : _xml.Tournaments.TeamTournamentTeamThreeColor;
    internal static int TeamTournamentTeamFourColor => _mcm != null ? _mcm.TeamTournamentTeamFourColor() : _xml.Tournaments.TeamTournamentTeamFourColor;
    #endregion

    #region Compatibility settings
    internal static int PracticeLoadoutStages => _mcm != null ? _mcm.PracticeLoadoutStages() : _xml.Compatibility.PracticeLoadoutStages;
    #endregion

    #region Technical settings
    internal static bool LoggingEnabled => _mcm != null ? _mcm.LoggingEnabled() : _xml.TechnicalSettings.LoggingEnabled;
    #endregion

    private static XmlSerializer Serializer => _serializer ??= new XmlSerializer(typeof(ModConfiguration));

    // Called on every game start, and once at the main menu before the Harmony patches are applied.
    internal static void Reload()
    {
        _mcm = null;
        _xml = new ModConfiguration();

        if (McmBridge.Current is { } mcm)
        {
            if (mcm.HasSettings())
            {
                _mcm = mcm;
                return;
            }

            AorLog.Warn("MCM is loaded but returned no settings for this mod. Using " + ModInfo.ConfigurationFileName + " instead.");
        }

        _xml = LoadFromFile();
    }

    #region Per-hero practice settings
    // MCM: the per-save "AO Hero Practice Settings" menu fills and edits the entries.
    // No MCM: every clan hero gets the "Default Arena Practice settings for heroes" values and no weapon priorities.
    internal static void RegisterHeroPracticeSettings(Dictionary<Hero, HeroPracticeSettings> heroPracticeSettings)
    {
        if (_mcm != null)
        {
            _mcm.RegisterHeroPracticeSettings(heroPracticeSettings);
            _heroPracticeSettingsInMcm = true;
            return;
        }

        AddDefaultHeroPracticeSettings(heroPracticeSettings, Hero.MainHero);
        foreach (Hero hero in Hero.FindAll(x => x.IsAlive && !x.IsChild && x.Clan == Clan.PlayerClan && x != Hero.MainHero))
        {
            AddDefaultHeroPracticeSettings(heroPracticeSettings, hero);
        }
    }

    internal static void UnregisterHeroPracticeSettings()
    {
        if (!_heroPracticeSettingsInMcm)
            return;

        _heroPracticeSettingsInMcm = false;
        McmBridge.Current?.UnregisterHeroPracticeSettings();
    }

    private static void AddDefaultHeroPracticeSettings(Dictionary<Hero, HeroPracticeSettings> heroPracticeSettings, Hero? hero)
    {
        if (hero != null && !heroPracticeSettings.ContainsKey(hero))
            heroPracticeSettings[hero] = new HeroPracticeSettings();
    }
    #endregion

    #region ModConfiguration.xml
    private static ModConfiguration LoadFromFile()
    {
        string path = Path.Combine(ModInfo.ModuleRoot, ModInfo.ConfigurationFileName);
        ModConfiguration configuration = new();

        if (!File.Exists(path))
        {
            AorLog.Warn(ModInfo.ConfigurationFileName + " was missing. Created it with the default settings.");
            TryWrite(path, configuration);
            return configuration;
        }

        try
        {
            configuration = Read(path);
            if (!HasEverySetting(path, configuration))
            {
                AorLog.Warn(ModInfo.ConfigurationFileName + " had missing settings. Added them with their default values.");
                TryWrite(path, configuration);
            }
        }
        catch (Exception ex) when (ex is InvalidOperationException or XmlException)
        {
            AorLog.Warn(ModInfo.ConfigurationFileName + " was broken and was replaced with the default settings. Reason: " + (ex.InnerException?.Message ?? ex.Message));
            configuration = new ModConfiguration();
            TryWrite(path, configuration);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            AorLog.Warn(ModInfo.ConfigurationFileName + " could not be opened. Using the default settings. Reason: " + ex.Message);
            configuration = new ModConfiguration();
        }

        // Out-of-range values are corrected in memory only; the file keeps what the player typed.
        configuration.Clamp();
        return configuration;
    }

    private static ModConfiguration Read(string path)
    {
        using FileStream stream = File.OpenRead(path);
        return Serializer.Deserialize(stream) as ModConfiguration ?? new ModConfiguration();
    }

    private static void TryWrite(string path, ModConfiguration configuration)
    {
        try
        {
            XmlWriterSettings writerSettings = new() { Indent = true, Encoding = Encoding.UTF8 };
            using XmlWriter writer = XmlWriter.Create(path, writerSettings);
            Serializer.Serialize(writer, configuration, NoNamespaces());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            AorLog.Warn(ModInfo.ConfigurationFileName + " could not be written. The settings are kept in memory for this session. Reason: " + ex.Message);
        }
    }

    private static bool HasEverySetting(string path, ModConfiguration configuration)
    {
        XDocument complete = new();
        using (XmlWriter writer = complete.CreateWriter())
        {
            Serializer.Serialize(writer, configuration, NoNamespaces());
        }

        XElement? fileRoot = XDocument.Load(path).Root;
        return fileRoot != null && complete.Root != null && ContainsEveryElement(fileRoot, complete.Root);
    }

    private static bool ContainsEveryElement(XElement actual, XElement expected)
    {
        foreach (XElement expectedChild in expected.Elements())
        {
            XElement? actualChild = actual.Element(expectedChild.Name);
            if (actualChild == null || !ContainsEveryElement(actualChild, expectedChild)) return false;
        }

        return true;
    }

    private static XmlSerializerNamespaces NoNamespaces()
    {
        XmlSerializerNamespaces namespaces = new();
        namespaces.Add(string.Empty, string.Empty);
        return namespaces;
    }
    #endregion
}