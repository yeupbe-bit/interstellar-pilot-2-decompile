// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1268
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class EngineDebugInfo : MonoBehaviour
    {
        // ---- Fields ----
        public int SafePositionFinderCalls; // 0x18
        public int NumDistressCallsSent; // 0x1C
        public int NumTimesEmpireRespondedToDistressCall; // 0x20
        public int NumTimesScavengerOrderedToDistressCall; // 0x24
        public int NumTimesScavengerFactionOrderedToCargo; // 0x28
        public int NumTimesNonScavengerFactionOrderedToCargo; // 0x2C
        public int NumTimesScavengerOrderedToDestroyedShip; // 0x30
        public int NumTimesEmpireLaunchedAttacks; // 0x34
        public int NumTimesBanditsLaunchedAttacks; // 0x38
        public int NumTimesOtherFactionLaunchedAttacks; // 0x3C
        public int NumTimesOutlawLaunchedRaid; // 0x40
        public int NumTimesOutlawStartedSearchForTrader; // 0x44
        public int NumTimesOutlawOrderToMoveToTraderTarget; // 0x48
        public int NumTimesOutlawFailedToFindTraderTarget; // 0x4C
        public int NumTimesSectorControlChangedFaction; // 0x50
        public int NumTimesSectorControlLostDueToDestruction; // 0x54
        public int NumTimesSectorControlGainedDueToConstruction; // 0x58
        public int NumTimesSectorControlGainedDueToConstructionByNonEmpire; // 0x5C
        public int NumTimesConstructedStationBroadcastedToNpc; // 0x60
        public int NumTimesConstructedStationBroadcastedToPlayer; // 0x64
        public int NumTimesBountyHunterPissedOffByStolenKill; // 0x68
        public int NumTimesBountyHunterFleetEngagedTargetWithBounty; // 0x6C
        public int NumTimesFleetsOrderedToFlee; // 0x70
        public int NumTimesFleetsOrderedToFightBack; // 0x74
        public int NumTimesFleetsOrderedToEscortFleet; // 0x78
        public int NumTimesFleetOrderedToDefensivePatrol; // 0x7C
        public int NumTimesFleetsRegrouped; // 0x80
        public long NpcBountyHunterReward; // 0x88
        public int NumTimesFleetSendForRepairs; // 0x90
        public int NumTimesFleetSendForWaitForRepair; // 0x94
        public int NumTimesFleetSendForRepairsTimeoutAndReissued; // 0x98
        public int NumTimesFleetSendForRearming; // 0x9C
        public int NumFleetRearmedOrdersCompletedWithSpend; // 0xA0
        public int NumFleetRearmedOrdersCompletedWithNoSpend; // 0xA4
        public float InactiveUnitUpdateAverageUpdateTime; // 0xA8
        public int NumTimesTraderTargetBlacklistedDueToBeingClogged; // 0xAC
        public int NumShipsCaptured; // 0xB0
        public int NumStationsCaptured; // 0xB4
        public int NumAsteroidsDepleted; // 0xB8
        public int NumTimesFleetOrderedToDefendAttackedUnit; // 0xBC
        public int NumAsteroidsRespawned; // 0xC0
        public int CargoTradersTrimmed; // 0xC4
        public int NumCargoExpired; // 0xC8
        public int NumUnstableWormholesChangedTarget; // 0xCC
        public int PassengerGroups_NumDestinationSearchesStarted; // 0xD0
        public int PassengerGroups_NumGroupsCreated; // 0xD4
        public int PassengerGroups_NumPassengersCreated; // 0xD8
        public int PassengerGroups_NumGroupsSeeded; // 0xDC
        public int PassengerGroups_NumPassengersSeeded; // 0xE0
        public int PassengerGroups_NumGroupsExpired; // 0xE4
        public int NumTimesTradableCargoDumped; // 0xE8
        public int NumTimesFleetDumpedIncompatibleAmmo; // 0xEC
        public int NumTimesFleetRearmFailedDueToInsufficientCredits; // 0xF0
        public int NumTimesFleetRearmFailedDueToTimeout; // 0xF4
        public long CargoValueCollectedByNonScavengerFaction_CompatibleEquipment; // 0xF8
        public long CargoValueCollectedByNonScavengerFaction_IncompatibleEquipment; // 0x100
        public long CargoValueCollectedByNonScavengerFaction_TradableCargo; // 0x108
        public long CargoValueCollectedByScavengerFaction_CompatibleEquipment; // 0x110
        public long CargoValueCollectedByScavengerFaction_IncompatibleEquipment; // 0x118
        public long CargoValueCollectedByScavengerFaction_TradableCargo; // 0x120
        public int NumTimesNpcPilotSuccessfullyUsesPointDefenceInInactiveSector; // 0x128
        public int NumTimesNpcPilotFailsToUsePointDefenceInInactiveSector; // 0x12C
        public int NumTimesNpcPilotEvadesMissilesInInactiveSector; // 0x130
        public int NumTimesNpcPilotFailsToEvadeMissilesInInactiveSector; // 0x134
        public int Seeding_NumOutlawPilotsSeededWithBounty; // 0x138
        public int Seeding_NumFactionsSeededDiscoveryOfOtherFaction; // 0x13C
        public int NumTimesFailedToGiveFactionUniqueName; // 0x140
        public int NumNpcPeoplePromoted; // 0x144
        public int NumNpcPeopleDemoted; // 0x148
        public int NumFactionAIRequestsToBuildStations; // 0x14C
        public int NumFactionAIRequestsToBuildStationsApproved; // 0x150
        public int NumFactionAIOrdersToBuildStation; // 0x154
        public int NumFactionAIRequestsToBuildStationsInvalidated; // 0x158
        public int NumFactionAIRequestsToBuildStationsTimedOut; // 0x15C
        public int NumFactionAIBuildStationRequestsDeclined; // 0x160
        public int NumFactionAIRequestsToJoinWar; // 0x164
        public int NumFactionAIRequestsToJoinWarAgreed; // 0x168
        public int NumFactionAIMajorStationsStartedConstruction; // 0x16C
        public int NumBountyHunterFleetsSeedWithRandomPosition; // 0x170
        public int NumTimesPilotDitchedShipAndKilled; // 0x174
        public int NumTimesPilotDitchedShipAndLived; // 0x178
        public int NumTimesDitchedShipCleanedUp; // 0x17C
        public int NumFactionAISurplusShipsStartedDismantling; // 0x180
        public int NumTimesShipClaimedByAIFaction; // 0x184
        public int NumTimesStationClaimedByAIFaction; // 0x188
        public int NumTimesFleetOrderedToClaimShip; // 0x18C
        public int NumTimesFleetOrderedToClaimStation; // 0x190
        public int NumTimesNpcPilotJumpedIntoClaimedShip; // 0x194
        public int AsteroidDepleterSeeder_NumAsteroidsDestroyed; // 0x198
        public int AsteroidDepleterSeeder_NumAsteroidsDepleted; // 0x19C
        public int AsteroidSprinklerSeeder_NumAsteroidsCreated; // 0x1A0
        public int AsteroidSprinklerSeeder_NumAsteroidClustersCreated; // 0x1A4
        public int AsteroidSprinklerSeeder_NumSectorsSprinkled; // 0x1A8
        public int NumFactionAIFleetsDisbanded; // 0x1AC
        public int NumTimesFactionAIPeaceTreatiesSigned; // 0x1B0
        public int AdvPathfinder_HighestNavpointCountEnteredIntoMethod; // 0x1B4
        public int AdvPathfinder_HighestNavpointReturnedFromMethod; // 0x1B8
        public int NumTimesMercenaryTriedToAvoidOtherMercenaries; // 0x1BC
        public int NumTimesMercenaryStartedWorkForOtherFaction; // 0x1C0
        public int NumTimesFactionAIUpgradedStations; // 0x1C4
        public int NumTimesFactionRequestedHelpFromSectorController; // 0x1C8
        public int NumTimesFactionRespondedToHelpFromControlledFaction; // 0x1CC
        public int NumTimesFactionReceivedDistressCall; // 0x1D0
        public double FactionRecentDamageFromRequestsForHelp; // 0x1D8
        public int NumTimesPlayerHasTargetThatIsOutOfDetectionRange; // 0x1E0
        public int NumTimesNpcForcedToLoseTargetOutOfDetectionRange; // 0x1E4
        public int NumTimesPlayerForcedToLoseTargetOutOfDetectionRange; // 0x1E8
        public int NumTimesNpcForcedToLoseTargetNotInIntel; // 0x1EC
        public int NumTimesStationDiscoveredByBroadcast; // 0x1F0
        public int NumTimesSectorStatsCompiled; // 0x1F4
        public int NumTimesFactionReceivedBroadcast; // 0x1F8
        public int NumTimesBroadcastsSent; // 0x1FC
        public int NumTimesLaunchedAttackBroadcastedToPlayer; // 0x200
        public int NumTimesAbandonedShipBroadcastedToPlayer; // 0x204

        // ---- Methods ----

        // RVA: 0x1F70940 Offset: 0x1F70940
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
