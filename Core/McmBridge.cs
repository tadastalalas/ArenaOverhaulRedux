using ArenaOverhaul.Data;
using ArenaOverhaul.Diagnostics;

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

using TaleWorlds.CampaignSystem;
using TaleWorlds.ModuleManager;

namespace ArenaOverhaul.Core;

// The way to the settings in Mod Configuration Menu (MCM), which is optional.
// No type of this DLL may be built on an MCM type (base class, field, property, signature): the game reads all types of it at launch and stops
// when MCM is not installed. MCMSettings is therefore in ArenaOverhaulRedux.MCM.dll (folder Mcm), which is loaded only when MCM is active.
internal abstract class McmBridge
{
    private const string McmModuleId = "Bannerlord.MBOptionScreen";
    private const string SettingsDllName = ModInfo.ModuleId + ".MCM.dll";
    private const string ReaderTypeName = "ArenaOverhaul.Mcm.McmSettingsReader";

    // null = MCM is not there, ModConfiguration.xml is used.
    internal static McmBridge? Current { get; private set; }

    // False when MCM knows no settings of this mod.
    internal abstract bool HasSettings();

    // Fills the missing entries and shows the per-save "AO Hero Practice Settings" menu.
    internal abstract void RegisterHeroPracticeSettings(Dictionary<Hero, HeroPracticeSettings> heroPracticeSettings);

    internal abstract void UnregisterHeroPracticeSettings();

    internal abstract bool HeroDefaultEnableLoadoutChoice();

    internal abstract bool HeroDefaultOnlyPriorityLoadouts();

    internal abstract bool HeroDefaultPrioritizeExpensiveEquipment();

    internal abstract bool PracticeEnableAgentSwitching();

    internal abstract int PracticeTotalParticipants();

    internal abstract int PracticeActiveParticipants();

    internal abstract int PracticeActiveParticipantsMinimum();

    internal abstract int PracticeInitialParticipants();

    internal abstract int PracticeAITeamsCount();

    internal abstract bool PracticeEnableLoadoutChoice();

    internal abstract int PracticeLoadoutChoiceCost();

    internal abstract PracticeEquipmentType PracticeEquipment();

    internal abstract int PracticeValorReward1();

    internal abstract int PracticeValorReward2();

    internal abstract int PracticeValorReward3();

    internal abstract int PracticeValorReward4();

    internal abstract int PracticeValorReward5();

    internal abstract ChampionPrizeCalculationType PracticeChampionPrizeCalculation();

    internal abstract int PracticeChampionReward();

    internal abstract float PracticeExperienceRate();

    internal abstract bool ExpansivePracticeEnableAgentSwitching();

    internal abstract int ExpansivePracticeTotalParticipants();

    internal abstract int ExpansivePracticeActiveParticipants();

    internal abstract int ExpansivePracticeActiveParticipantsMinimum();

    internal abstract int ExpansivePracticeInitialParticipants();

    internal abstract int ExpansivePracticeAITeamsCount();

    internal abstract bool ExpansivePracticeEnableLoadoutChoice();

    internal abstract int ExpansivePracticeLoadoutChoiceCost();

    internal abstract PracticeEquipmentType ExpansivePracticeEquipment();

    internal abstract int ExpansivePracticeValorReward1();

    internal abstract int ExpansivePracticeValorReward2();

    internal abstract int ExpansivePracticeValorReward3();

    internal abstract int ExpansivePracticeValorReward4();

    internal abstract int ExpansivePracticeValorReward5();

    internal abstract ChampionPrizeCalculationType ExpansivePracticeChampionPrizeCalculation();

    internal abstract int ExpansivePracticeChampionReward();

    internal abstract bool ExpansivePracticeEnableViewerExperienceGain();

    internal abstract float ExpansivePracticeExperienceRate();

    internal abstract bool ParryPracticeEnabled();

    internal abstract int ParryPracticeSetupCost();

    internal abstract bool ParryPracticeEnableAgentSwitching();

    internal abstract int ParryPracticeTotalParticipants();

    internal abstract int ParryPracticeActiveParticipants();

    internal abstract int ParryPracticeActiveParticipantsMinimum();

    internal abstract int ParryPracticeInitialParticipants();

    internal abstract int ParryPracticeAITeamsCount();

    internal abstract bool ParryPracticeEnableLoadoutChoice();

    internal abstract int ParryPracticeLoadoutChoiceCost();

    internal abstract PracticeEquipmentType ParryPracticeEquipment();

    internal abstract float ParryPracticeExperienceRate();

    internal abstract bool TeamPracticeEnabled();

    internal abstract int TeamPracticeSetupCost();

    internal abstract bool TeamPracticeEnableAgentSwitching();

    internal abstract int TeamPracticeTotalParticipants();

    internal abstract int TeamPracticeActiveParticipants();

    internal abstract int TeamPracticeActiveParticipantsMinimum();

    internal abstract int TeamPracticeInitialParticipants();

    internal abstract int TeamPracticeAITeamsCount();

    internal abstract bool TeamPracticeEnableLoadoutChoice();

    internal abstract int TeamPracticeLoadoutChoiceCost();

    internal abstract PracticeEquipmentType TeamPracticeEquipment();

    internal abstract int TeamPracticeValorReward1();

    internal abstract int TeamPracticeValorReward2();

    internal abstract int TeamPracticeValorReward3();

    internal abstract int TeamPracticeValorReward4();

    internal abstract int TeamPracticeValorReward5();

    internal abstract ChampionPrizeCalculationType TeamPracticeChampionPrizeCalculation();

    internal abstract int TeamPracticeChampionReward();

    internal abstract bool TeamPracticeEnableViewerExperienceGain();

    internal abstract float TeamPracticeExperienceRate();

    internal abstract int TeamPracticeTeamOneColor();

    internal abstract int TeamPracticeTeamTwoColor();

    internal abstract int TeamPracticeTeamThreeColor();

    internal abstract int TeamPracticeTeamFourColor();

    internal abstract int TeamPracticeTeamFiveColor();

    internal abstract int TeamPracticeTeamSixColor();

    internal abstract int TournamentMaximumBet();

    internal abstract bool TournamentEnableRandomizedBettingOdds();

    internal abstract bool TournamentAllowNotablesParticipation();

    internal abstract PrizeRerollCondition TournamentPrizeRerollCondition();

    internal abstract bool TournamentEnableGoldPrizes();

    internal abstract bool TournamentEnablePrizeScaling();

    internal abstract bool TournamentEnableHighQualityPrizes();

    internal abstract CultureRestrictedPrizesMode TournamentCultureRestrictedPrizes();

    internal abstract int TournamentRoundWonReward();

    internal abstract int TournamentBaseRenownReward();

    internal abstract int TournamentTakedownRenownReward();

    internal abstract int TournamentInfluenceReward();

    internal abstract float TournamentExperienceRate();

    internal abstract bool TournamentEnableInjuries();

    internal abstract int TournamentInjuryHitPointsLoss();

    internal abstract bool TournamentHostingEnabled();

    internal abstract int TournamentHostingBaseGold();

    internal abstract int TournamentHostingBaseInfluence();

    internal abstract int TournamentHostingCooldownDays();

    internal abstract bool TournamentHostingRequireAffiliation();

    internal abstract bool GrandTournamentEnabled();

    internal abstract bool KingdomTournamentsEnabled();

    internal abstract GrandTournamentSeason GrandTournamentSeason();

    internal abstract int GrandTournamentDayOfSeason();

    internal abstract int KingdomTournamentDayOfSeason();

    internal abstract int GrandTournamentAnnounceDays();

    internal abstract int GrandTournamentDurationDays();

    internal abstract bool GrandTournamentLegendaryPrize();

    internal abstract int GrandTournamentGoldPrize();

    internal abstract int GrandTournamentRenownReward();

    internal abstract int GrandTournamentInfluenceReward();

    internal abstract int GrandTournamentLeaderboardWeight();

    internal abstract int KingdomTournamentLeaderboardWeight();

    internal abstract int KingdomTournamentRewardPercent();

    internal abstract bool GrandTournamentAnnouncePopup();

    internal abstract bool GrandTournamentResultPopup();

    internal abstract int KingdomTournamentIntervalSeasons();

    internal abstract bool TeamTournamentEnabled();

    internal abstract int TeamTournamentTeamSizeMin();

    internal abstract int TeamTournamentTeamSizeMax();

    internal abstract int TeamTournamentTeamsCountMax();

    internal abstract bool TeamTournamentScoresForWinningTeam();

    internal abstract int TeamTournamentTeamOneColor();

    internal abstract int TeamTournamentTeamTwoColor();

    internal abstract int TeamTournamentTeamThreeColor();

    internal abstract int TeamTournamentTeamFourColor();

    internal abstract int PracticeLoadoutStages();

    internal abstract bool LoggingEnabled();

    // Called in SubModule.OnSubModuleLoad: MCM looks for settings classes only once, right before the main menu.
    internal static void Load()
    {
        if (Current != null || !ModuleHelper.IsModuleActive(McmModuleId)) return;

        try
        {
            string folder = Path.GetDirectoryName(typeof(McmBridge).Assembly.Location) ?? string.Empty;
            Type reader = Assembly.LoadFrom(Path.Combine(folder, SettingsDllName)).GetType(ReaderTypeName, throwOnError: true)!;
            Current = (McmBridge)Activator.CreateInstance(reader, nonPublic: true)!;
        }
        catch (Exception ex)
        {
            AorLog.Warn(SettingsDllName + " could not be loaded. Using " + ModInfo.ConfigurationFileName + " instead. Reason: " + ex.GetType().Name + ": " + ex.Message);
        }
    }
}
