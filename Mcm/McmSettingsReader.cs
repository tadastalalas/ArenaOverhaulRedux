using ArenaOverhaul.Core;
using ArenaOverhaul.Data;

using System.Collections.Generic;

using TaleWorlds.CampaignSystem;

namespace ArenaOverhaul.Mcm;

// Created by McmBridge.Load. Reads the live values, players change them in the middle of a game.
internal sealed class McmSettingsReader : McmBridge
{
    internal override bool HasSettings() => MCMSettings.Instance != null;

    internal override void RegisterHeroPracticeSettings(Dictionary<Hero, HeroPracticeSettings> heroPracticeSettings) => MCMSettings.RegisterHeroPracticeSettings(heroPracticeSettings);

    internal override void UnregisterHeroPracticeSettings() => MCMSettings.UnregisterHeroPracticeSettings();

    internal override bool HeroDefaultEnableLoadoutChoice() => MCMSettings.Instance?.HeroDefaultEnableLoadoutChoice ?? ModConfiguration.HeroDefaultEnableLoadoutChoiceDefault;

    internal override bool HeroDefaultOnlyPriorityLoadouts() => MCMSettings.Instance?.HeroDefaultOnlyPriorityLoadouts ?? ModConfiguration.HeroDefaultOnlyPriorityLoadoutsDefault;

    internal override bool HeroDefaultPrioritizeExpensiveEquipment() => MCMSettings.Instance?.HeroDefaultPrioritizeExpensiveEquipment ?? ModConfiguration.HeroDefaultPrioritizeExpensiveEquipmentDefault;

    internal override bool PracticeEnableAgentSwitching() => MCMSettings.Instance?.PracticeEnableAgentSwitching ?? ModConfiguration.PracticeEnableAgentSwitchingDefault;

    internal override int PracticeTotalParticipants() => MCMSettings.Instance?.PracticeTotalParticipants ?? ModConfiguration.PracticeTotalParticipantsDefault;

    internal override int PracticeActiveParticipants() => MCMSettings.Instance?.PracticeActiveParticipants ?? ModConfiguration.PracticeActiveParticipantsDefault;

    internal override int PracticeActiveParticipantsMinimum() => MCMSettings.Instance?.PracticeActiveParticipantsMinimum ?? ModConfiguration.PracticeActiveParticipantsMinimumDefault;

    internal override int PracticeInitialParticipants() => MCMSettings.Instance?.PracticeInitialParticipants ?? ModConfiguration.PracticeInitialParticipantsDefault;

    internal override int PracticeAITeamsCount() => MCMSettings.Instance?.PracticeAITeamsCount ?? ModConfiguration.PracticeAITeamsCountDefault;

    internal override bool PracticeEnableLoadoutChoice() => MCMSettings.Instance?.PracticeEnableLoadoutChoice ?? ModConfiguration.PracticeEnableLoadoutChoiceDefault;

    internal override int PracticeLoadoutChoiceCost() => MCMSettings.Instance?.PracticeLoadoutChoiceCost ?? ModConfiguration.PracticeLoadoutChoiceCostDefault;

    internal override PracticeEquipmentType PracticeEquipment() => MCMSettings.Instance?.PracticeEquipment.SelectedValue.EnumValue ?? ModConfiguration.PracticeEquipmentDefault;

    internal override int PracticeValorReward1() => MCMSettings.Instance?.PracticeValorReward1 ?? ModConfiguration.PracticeValorReward1Default;

    internal override int PracticeValorReward2() => MCMSettings.Instance?.PracticeValorReward2 ?? ModConfiguration.PracticeValorReward2Default;

    internal override int PracticeValorReward3() => MCMSettings.Instance?.PracticeValorReward3 ?? ModConfiguration.PracticeValorReward3Default;

    internal override int PracticeValorReward4() => MCMSettings.Instance?.PracticeValorReward4 ?? ModConfiguration.PracticeValorReward4Default;

    internal override int PracticeValorReward5() => MCMSettings.Instance?.PracticeValorReward5 ?? ModConfiguration.PracticeValorReward5Default;

    internal override ChampionPrizeCalculationType PracticeChampionPrizeCalculation() => MCMSettings.Instance?.PracticeChampionPrizeCalculation.SelectedValue.EnumValue ?? ModConfiguration.PracticeChampionPrizeCalculationDefault;

    internal override int PracticeChampionReward() => MCMSettings.Instance?.PracticeChampionReward ?? ModConfiguration.PracticeChampionRewardDefault;

    internal override float PracticeExperienceRate() => MCMSettings.Instance?.PracticeExperienceRate ?? ModConfiguration.PracticeExperienceRateDefault;

    internal override bool ExpansivePracticeEnableAgentSwitching() => MCMSettings.Instance?.ExpansivePracticeEnableAgentSwitching ?? ModConfiguration.ExpansivePracticeEnableAgentSwitchingDefault;

    internal override int ExpansivePracticeTotalParticipants() => MCMSettings.Instance?.ExpansivePracticeTotalParticipants ?? ModConfiguration.ExpansivePracticeTotalParticipantsDefault;

    internal override int ExpansivePracticeActiveParticipants() => MCMSettings.Instance?.ExpansivePracticeActiveParticipants ?? ModConfiguration.ExpansivePracticeActiveParticipantsDefault;

    internal override int ExpansivePracticeActiveParticipantsMinimum() => MCMSettings.Instance?.ExpansivePracticeActiveParticipantsMinimum ?? ModConfiguration.ExpansivePracticeActiveParticipantsMinimumDefault;

    internal override int ExpansivePracticeInitialParticipants() => MCMSettings.Instance?.ExpansivePracticeInitialParticipants ?? ModConfiguration.ExpansivePracticeInitialParticipantsDefault;

    internal override int ExpansivePracticeAITeamsCount() => MCMSettings.Instance?.ExpansivePracticeAITeamsCount ?? ModConfiguration.ExpansivePracticeAITeamsCountDefault;

    internal override bool ExpansivePracticeEnableLoadoutChoice() => MCMSettings.Instance?.ExpansivePracticeEnableLoadoutChoice ?? ModConfiguration.ExpansivePracticeEnableLoadoutChoiceDefault;

    internal override int ExpansivePracticeLoadoutChoiceCost() => MCMSettings.Instance?.ExpansivePracticeLoadoutChoiceCost ?? ModConfiguration.ExpansivePracticeLoadoutChoiceCostDefault;

    internal override PracticeEquipmentType ExpansivePracticeEquipment() => MCMSettings.Instance?.ExpansivePracticeEquipment.SelectedValue.EnumValue ?? ModConfiguration.ExpansivePracticeEquipmentDefault;

    internal override int ExpansivePracticeValorReward1() => MCMSettings.Instance?.ExpansivePracticeValorReward1 ?? ModConfiguration.ExpansivePracticeValorReward1Default;

    internal override int ExpansivePracticeValorReward2() => MCMSettings.Instance?.ExpansivePracticeValorReward2 ?? ModConfiguration.ExpansivePracticeValorReward2Default;

    internal override int ExpansivePracticeValorReward3() => MCMSettings.Instance?.ExpansivePracticeValorReward3 ?? ModConfiguration.ExpansivePracticeValorReward3Default;

    internal override int ExpansivePracticeValorReward4() => MCMSettings.Instance?.ExpansivePracticeValorReward4 ?? ModConfiguration.ExpansivePracticeValorReward4Default;

    internal override int ExpansivePracticeValorReward5() => MCMSettings.Instance?.ExpansivePracticeValorReward5 ?? ModConfiguration.ExpansivePracticeValorReward5Default;

    internal override ChampionPrizeCalculationType ExpansivePracticeChampionPrizeCalculation() => MCMSettings.Instance?.ExpansivePracticeChampionPrizeCalculation.SelectedValue.EnumValue ?? ModConfiguration.ExpansivePracticeChampionPrizeCalculationDefault;

    internal override int ExpansivePracticeChampionReward() => MCMSettings.Instance?.ExpansivePracticeChampionReward ?? ModConfiguration.ExpansivePracticeChampionRewardDefault;

    internal override bool ExpansivePracticeEnableViewerExperienceGain() => MCMSettings.Instance?.ExpansivePracticeEnableViewerExperienceGain ?? ModConfiguration.ExpansivePracticeEnableViewerExperienceGainDefault;

    internal override float ExpansivePracticeExperienceRate() => MCMSettings.Instance?.ExpansivePracticeExperienceRate ?? ModConfiguration.ExpansivePracticeExperienceRateDefault;

    internal override bool ParryPracticeEnabled() => MCMSettings.Instance?.ParryPracticeEnabled ?? ModConfiguration.ParryPracticeEnabledDefault;

    internal override int ParryPracticeSetupCost() => MCMSettings.Instance?.ParryPracticeSetupCost ?? ModConfiguration.ParryPracticeSetupCostDefault;

    internal override bool ParryPracticeEnableAgentSwitching() => MCMSettings.Instance?.ParryPracticeEnableAgentSwitching ?? ModConfiguration.ParryPracticeEnableAgentSwitchingDefault;

    internal override int ParryPracticeTotalParticipants() => MCMSettings.Instance?.ParryPracticeTotalParticipants ?? ModConfiguration.ParryPracticeTotalParticipantsDefault;

    internal override int ParryPracticeActiveParticipants() => MCMSettings.Instance?.ParryPracticeActiveParticipants ?? ModConfiguration.ParryPracticeActiveParticipantsDefault;

    internal override int ParryPracticeActiveParticipantsMinimum() => MCMSettings.Instance?.ParryPracticeActiveParticipantsMinimum ?? ModConfiguration.ParryPracticeActiveParticipantsMinimumDefault;

    internal override int ParryPracticeInitialParticipants() => MCMSettings.Instance?.ParryPracticeInitialParticipants ?? ModConfiguration.ParryPracticeInitialParticipantsDefault;

    internal override int ParryPracticeAITeamsCount() => MCMSettings.Instance?.ParryPracticeAITeamsCount ?? ModConfiguration.ParryPracticeAITeamsCountDefault;

    internal override bool ParryPracticeEnableLoadoutChoice() => MCMSettings.Instance?.ParryPracticeEnableLoadoutChoice ?? ModConfiguration.ParryPracticeEnableLoadoutChoiceDefault;

    internal override int ParryPracticeLoadoutChoiceCost() => MCMSettings.Instance?.ParryPracticeLoadoutChoiceCost ?? ModConfiguration.ParryPracticeLoadoutChoiceCostDefault;

    internal override PracticeEquipmentType ParryPracticeEquipment() => MCMSettings.Instance?.ParryPracticeEquipment.SelectedValue.EnumValue ?? ModConfiguration.ParryPracticeEquipmentDefault;

    internal override float ParryPracticeExperienceRate() => MCMSettings.Instance?.ParryPracticeExperienceRate ?? ModConfiguration.ParryPracticeExperienceRateDefault;

    internal override bool TeamPracticeEnabled() => MCMSettings.Instance?.TeamPracticeEnabled ?? ModConfiguration.TeamPracticeEnabledDefault;

    internal override int TeamPracticeSetupCost() => MCMSettings.Instance?.TeamPracticeSetupCost ?? ModConfiguration.TeamPracticeSetupCostDefault;

    internal override bool TeamPracticeEnableAgentSwitching() => MCMSettings.Instance?.TeamPracticeEnableAgentSwitching ?? ModConfiguration.TeamPracticeEnableAgentSwitchingDefault;

    internal override int TeamPracticeTotalParticipants() => MCMSettings.Instance?.TeamPracticeTotalParticipants ?? ModConfiguration.TeamPracticeTotalParticipantsDefault;

    internal override int TeamPracticeActiveParticipants() => MCMSettings.Instance?.TeamPracticeActiveParticipants ?? ModConfiguration.TeamPracticeActiveParticipantsDefault;

    internal override int TeamPracticeActiveParticipantsMinimum() => MCMSettings.Instance?.TeamPracticeActiveParticipantsMinimum ?? ModConfiguration.TeamPracticeActiveParticipantsMinimumDefault;

    internal override int TeamPracticeInitialParticipants() => MCMSettings.Instance?.TeamPracticeInitialParticipants ?? ModConfiguration.TeamPracticeInitialParticipantsDefault;

    internal override int TeamPracticeAITeamsCount() => MCMSettings.Instance?.TeamPracticeAITeamsCount ?? ModConfiguration.TeamPracticeAITeamsCountDefault;

    internal override bool TeamPracticeEnableLoadoutChoice() => MCMSettings.Instance?.TeamPracticeEnableLoadoutChoice ?? ModConfiguration.TeamPracticeEnableLoadoutChoiceDefault;

    internal override int TeamPracticeLoadoutChoiceCost() => MCMSettings.Instance?.TeamPracticeLoadoutChoiceCost ?? ModConfiguration.TeamPracticeLoadoutChoiceCostDefault;

    internal override PracticeEquipmentType TeamPracticeEquipment() => MCMSettings.Instance?.TeamPracticeEquipment.SelectedValue.EnumValue ?? ModConfiguration.TeamPracticeEquipmentDefault;

    internal override int TeamPracticeValorReward1() => MCMSettings.Instance?.TeamPracticeValorReward1 ?? ModConfiguration.TeamPracticeValorReward1Default;

    internal override int TeamPracticeValorReward2() => MCMSettings.Instance?.TeamPracticeValorReward2 ?? ModConfiguration.TeamPracticeValorReward2Default;

    internal override int TeamPracticeValorReward3() => MCMSettings.Instance?.TeamPracticeValorReward3 ?? ModConfiguration.TeamPracticeValorReward3Default;

    internal override int TeamPracticeValorReward4() => MCMSettings.Instance?.TeamPracticeValorReward4 ?? ModConfiguration.TeamPracticeValorReward4Default;

    internal override int TeamPracticeValorReward5() => MCMSettings.Instance?.TeamPracticeValorReward5 ?? ModConfiguration.TeamPracticeValorReward5Default;

    internal override ChampionPrizeCalculationType TeamPracticeChampionPrizeCalculation() => MCMSettings.Instance?.TeamPracticeChampionPrizeCalculation.SelectedValue.EnumValue ?? ModConfiguration.TeamPracticeChampionPrizeCalculationDefault;

    internal override int TeamPracticeChampionReward() => MCMSettings.Instance?.TeamPracticeChampionReward ?? ModConfiguration.TeamPracticeChampionRewardDefault;

    internal override bool TeamPracticeEnableViewerExperienceGain() => MCMSettings.Instance?.TeamPracticeEnableViewerExperienceGain ?? ModConfiguration.TeamPracticeEnableViewerExperienceGainDefault;

    internal override float TeamPracticeExperienceRate() => MCMSettings.Instance?.TeamPracticeExperienceRate ?? ModConfiguration.TeamPracticeExperienceRateDefault;

    internal override int TeamPracticeTeamOneColor() => MCMSettings.Instance?.TeamPracticeTeamOneColor ?? ModConfiguration.TeamPracticeTeamOneColorDefault;

    internal override int TeamPracticeTeamTwoColor() => MCMSettings.Instance?.TeamPracticeTeamTwoColor ?? ModConfiguration.TeamPracticeTeamTwoColorDefault;

    internal override int TeamPracticeTeamThreeColor() => MCMSettings.Instance?.TeamPracticeTeamThreeColor ?? ModConfiguration.TeamPracticeTeamThreeColorDefault;

    internal override int TeamPracticeTeamFourColor() => MCMSettings.Instance?.TeamPracticeTeamFourColor ?? ModConfiguration.TeamPracticeTeamFourColorDefault;

    internal override int TeamPracticeTeamFiveColor() => MCMSettings.Instance?.TeamPracticeTeamFiveColor ?? ModConfiguration.TeamPracticeTeamFiveColorDefault;

    internal override int TeamPracticeTeamSixColor() => MCMSettings.Instance?.TeamPracticeTeamSixColor ?? ModConfiguration.TeamPracticeTeamSixColorDefault;

    internal override int TournamentMaximumBet() => MCMSettings.Instance?.TournamentMaximumBet ?? ModConfiguration.TournamentMaximumBetDefault;

    internal override bool TournamentEnableRandomizedBettingOdds() => MCMSettings.Instance?.TournamentEnableRandomizedBettingOdds ?? ModConfiguration.TournamentEnableRandomizedBettingOddsDefault;

    internal override bool TournamentAllowNotablesParticipation() => MCMSettings.Instance?.TournamentAllowNotablesParticipation ?? ModConfiguration.TournamentAllowNotablesParticipationDefault;

    internal override PrizeRerollCondition TournamentPrizeRerollCondition() => MCMSettings.Instance?.TournamentPrizeRerollCondition.SelectedValue.EnumValue ?? ModConfiguration.TournamentPrizeRerollConditionDefault;

    internal override bool TournamentEnableGoldPrizes() => MCMSettings.Instance?.TournamentEnableGoldPrizes ?? ModConfiguration.TournamentEnableGoldPrizesDefault;

    internal override bool TournamentEnablePrizeScaling() => MCMSettings.Instance?.TournamentEnablePrizeScaling ?? ModConfiguration.TournamentEnablePrizeScalingDefault;

    internal override bool TournamentEnableHighQualityPrizes() => MCMSettings.Instance?.TournamentEnableHighQualityPrizes ?? ModConfiguration.TournamentEnableHighQualityPrizesDefault;

    internal override CultureRestrictedPrizesMode TournamentCultureRestrictedPrizes() => MCMSettings.Instance?.TournamentCultureRestrictedPrizes.SelectedValue.EnumValue ?? ModConfiguration.TournamentCultureRestrictedPrizesDefault;

    internal override int TournamentRoundWonReward() => MCMSettings.Instance?.TournamentRoundWonReward ?? ModConfiguration.TournamentRoundWonRewardDefault;

    internal override int TournamentBaseRenownReward() => MCMSettings.Instance?.TournamentBaseRenownReward ?? ModConfiguration.TournamentBaseRenownRewardDefault;

    internal override int TournamentTakedownRenownReward() => MCMSettings.Instance?.TournamentTakedownRenownReward ?? ModConfiguration.TournamentTakedownRenownRewardDefault;

    internal override int TournamentInfluenceReward() => MCMSettings.Instance?.TournamentInfluenceReward ?? ModConfiguration.TournamentInfluenceRewardDefault;

    internal override float TournamentExperienceRate() => MCMSettings.Instance?.TournamentExperienceRate ?? ModConfiguration.TournamentExperienceRateDefault;

    internal override bool TournamentEnableInjuries() => MCMSettings.Instance?.TournamentEnableInjuries ?? ModConfiguration.TournamentEnableInjuriesDefault;

    internal override int TournamentInjuryHitPointsLoss() => MCMSettings.Instance?.TournamentInjuryHitPointsLoss ?? ModConfiguration.TournamentInjuryHitPointsLossDefault;

    internal override bool TournamentHostingEnabled() => MCMSettings.Instance?.TournamentHostingEnabled ?? ModConfiguration.TournamentHostingEnabledDefault;

    internal override int TournamentHostingBaseGold() => MCMSettings.Instance?.TournamentHostingBaseGold ?? ModConfiguration.TournamentHostingBaseGoldDefault;

    internal override int TournamentHostingBaseInfluence() => MCMSettings.Instance?.TournamentHostingBaseInfluence ?? ModConfiguration.TournamentHostingBaseInfluenceDefault;

    internal override int TournamentHostingCooldownDays() => MCMSettings.Instance?.TournamentHostingCooldownDays ?? ModConfiguration.TournamentHostingCooldownDaysDefault;

    internal override bool TournamentHostingRequireAffiliation() => MCMSettings.Instance?.TournamentHostingRequireAffiliation ?? ModConfiguration.TournamentHostingRequireAffiliationDefault;

    internal override bool GrandTournamentEnabled() => MCMSettings.Instance?.GrandTournamentEnabled ?? ModConfiguration.GrandTournamentEnabledDefault;

    internal override bool KingdomTournamentsEnabled() => MCMSettings.Instance?.KingdomTournamentsEnabled ?? ModConfiguration.KingdomTournamentsEnabledDefault;

    internal override GrandTournamentSeason GrandTournamentSeason() => MCMSettings.Instance?.GrandTournamentSeason.SelectedValue.EnumValue ?? ModConfiguration.GrandTournamentSeasonDefault;

    internal override int GrandTournamentDayOfSeason() => MCMSettings.Instance?.GrandTournamentDayOfSeason ?? ModConfiguration.GrandTournamentDayOfSeasonDefault;

    internal override int KingdomTournamentDayOfSeason() => MCMSettings.Instance?.KingdomTournamentDayOfSeason ?? ModConfiguration.KingdomTournamentDayOfSeasonDefault;

    internal override int GrandTournamentAnnounceDays() => MCMSettings.Instance?.GrandTournamentAnnounceDays ?? ModConfiguration.GrandTournamentAnnounceDaysDefault;

    internal override int GrandTournamentDurationDays() => MCMSettings.Instance?.GrandTournamentDurationDays ?? ModConfiguration.GrandTournamentDurationDaysDefault;

    internal override bool GrandTournamentLegendaryPrize() => MCMSettings.Instance?.GrandTournamentLegendaryPrize ?? ModConfiguration.GrandTournamentLegendaryPrizeDefault;

    internal override int GrandTournamentGoldPrize() => MCMSettings.Instance?.GrandTournamentGoldPrize ?? ModConfiguration.GrandTournamentGoldPrizeDefault;

    internal override int GrandTournamentRenownReward() => MCMSettings.Instance?.GrandTournamentRenownReward ?? ModConfiguration.GrandTournamentRenownRewardDefault;

    internal override int GrandTournamentInfluenceReward() => MCMSettings.Instance?.GrandTournamentInfluenceReward ?? ModConfiguration.GrandTournamentInfluenceRewardDefault;

    internal override int GrandTournamentLeaderboardWeight() => MCMSettings.Instance?.GrandTournamentLeaderboardWeight ?? ModConfiguration.GrandTournamentLeaderboardWeightDefault;

    internal override int KingdomTournamentLeaderboardWeight() => MCMSettings.Instance?.KingdomTournamentLeaderboardWeight ?? ModConfiguration.KingdomTournamentLeaderboardWeightDefault;

    internal override int KingdomTournamentRewardPercent() => MCMSettings.Instance?.KingdomTournamentRewardPercent ?? ModConfiguration.KingdomTournamentRewardPercentDefault;

    internal override bool GrandTournamentAnnouncePopup() => MCMSettings.Instance?.GrandTournamentAnnouncePopup ?? ModConfiguration.GrandTournamentAnnouncePopupDefault;

    internal override bool GrandTournamentResultPopup() => MCMSettings.Instance?.GrandTournamentResultPopup ?? ModConfiguration.GrandTournamentResultPopupDefault;

    internal override int KingdomTournamentIntervalSeasons() => MCMSettings.Instance?.KingdomTournamentIntervalSeasons ?? ModConfiguration.KingdomTournamentIntervalSeasonsDefault;

    internal override bool TeamTournamentEnabled() => MCMSettings.Instance?.TeamTournamentEnabled ?? ModConfiguration.TeamTournamentEnabledDefault;

    internal override int TeamTournamentTeamSizeMin() => MCMSettings.Instance?.TeamTournamentTeamSizeMin ?? ModConfiguration.TeamTournamentTeamSizeMinDefault;

    internal override int TeamTournamentTeamSizeMax() => MCMSettings.Instance?.TeamTournamentTeamSizeMax ?? ModConfiguration.TeamTournamentTeamSizeMaxDefault;

    internal override int TeamTournamentTeamsCountMax() => MCMSettings.Instance?.TeamTournamentTeamsCountMax.SelectedValue ?? ModConfiguration.TeamTournamentTeamsCountMaxDefault;

    internal override bool TeamTournamentScoresForWinningTeam() => MCMSettings.Instance?.TeamTournamentScoresForWinningTeam ?? ModConfiguration.TeamTournamentScoresForWinningTeamDefault;

    internal override int TeamTournamentTeamOneColor() => MCMSettings.Instance?.TeamTournamentTeamOneColor ?? ModConfiguration.TeamTournamentTeamOneColorDefault;

    internal override int TeamTournamentTeamTwoColor() => MCMSettings.Instance?.TeamTournamentTeamTwoColor ?? ModConfiguration.TeamTournamentTeamTwoColorDefault;

    internal override int TeamTournamentTeamThreeColor() => MCMSettings.Instance?.TeamTournamentTeamThreeColor ?? ModConfiguration.TeamTournamentTeamThreeColorDefault;

    internal override int TeamTournamentTeamFourColor() => MCMSettings.Instance?.TeamTournamentTeamFourColor ?? ModConfiguration.TeamTournamentTeamFourColorDefault;

    internal override int PracticeLoadoutStages() => MCMSettings.Instance?.PracticeLoadoutStages ?? ModConfiguration.PracticeLoadoutStagesDefault;

    internal override bool LoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;
}
