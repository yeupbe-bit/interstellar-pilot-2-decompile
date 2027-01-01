// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Common.dll
// Namespace: Pixelfactor.IP.Common.Triggers
// TypeDefIndex: 11494
// ============================================================================
namespace Pixelfactor.IP.Common.Triggers
{
    public enum ActionType
    {
        // ---- Fields ----
        public int value__; // 0x0
        public const ActionType Unspecified = -1;
        public const ActionType Player_ChangeCredits = 10000;
        public const ActionType Player_ChangeCargo = 10100;
        public const ActionType Player_DiscoverStaticUnitsInSectors = 10200;
        public const ActionType Player_DiscoverFactionUnits = 10300;
        public const ActionType Player_NewMessage = 10400;
        public const ActionType Player_NewMessageSimple = 10401;
        public const ActionType Faction_Credits = 40000;
        public const ActionType Faction_SetNeutralityWith = 40100;
        public const ActionType Faction_SetOpinionWith = 40200;
        public const ActionType Faction_SetRpMultiplier = 40300;
        public const ActionType Faction_DiscoverFactionUnits = 41000;
        public const ActionType Faction_DiscoverUnits = 42000;
        public const ActionType Unit_ChangeFleet = 30000;
        public const ActionType Unit_ChangeCargo = 30100;
        public const ActionType Unit_ChangeCargos = 30200;
        public const ActionType Unit_Dock = 30201;
        public const ActionType Unit_LegacyInstallComponent = 30300;
        public const ActionType Unit_LegacyUninstallComponent = 30301;
        public const ActionType Unit_Activate = 30400;
        public const ActionType Unit_AllowDestruction = 30500;
        public const ActionType Unit_PerformScan = 30600;
        public const ActionType Unit_PositionRelativeToUnit = 30700;
        public const ActionType Fleet_EnqueueOrder = 20000;
        public const ActionType Fleet_Activate = 20100;
        public const ActionType Fleet_SetOrder = 20200;
        public const ActionType Fleet_ActivateOrder = 20300;
        public const ActionType Dialog_ChangeStage = 50000;
        public const ActionType Dialog_SetAllowed = 50100;
        public const ActionType Dialog_SetInitialStage = 50300;
        public const ActionType Spawn_BanditHorde = 60000;
        public const ActionType Spawn_Unit = 60100;
        public const ActionType Mission_Activate = 70000;
        public const ActionType Mission_ChangeStage = 70100;
        public const ActionType Mission_ActivateObjective = 70010;
        public const ActionType Mission_CompleteObjective = 70005;
        public const ActionType Hud_ActivateComponents = 80000;
        public const ActionType Hud_ActivateComponent = 80001;
        public const ActionType Hud_FlashAndEnableComponent = 80002;
        public const ActionType Hud_AllowSteering = 80100;
        public const ActionType Hud_AllowThrottle = 80200;
        public const ActionType Hud_AllowTargetting = 80300;
        public const ActionType Hud_ClearSpeech = 80400;
        public const ActionType Hud_ShowSpeech = 80500;
        public const ActionType Hud_SetTarget = 80600;
        public const ActionType Misc_ActivateGameObject = 90000;
        public const ActionType TriggerGroup_Activate = 95000;

    }
}
