// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Common.dll
// Namespace: Pixelfactor.IP.Common.Triggers
// TypeDefIndex: 11497
// ============================================================================
namespace Pixelfactor.IP.Common.Triggers
{
    public enum TriggerType
    {
        // ---- Fields ----
        public int value__; // 0x0
        public const TriggerType Unspecified = -1;
        public const TriggerType Always = 0;
        public const TriggerType Player_InSector = 10000;
        public const TriggerType Player_HasMissileLock = 11000;
        public const TriggerType Player_NearSectorTarget = 12000;
        public const TriggerType Player_NearUnit = 12100;
        public const TriggerType Player_IsPilotting = 13000;
        public const TriggerType Player_DockedAtUnit = 14000;
        public const TriggerType Player_TimePilotting = 15000;
        public const TriggerType Player_CurrentHudTarget = 16000;
        public const TriggerType Player_NoHostileFactions = 17000;
        public const TriggerType Player_HasOpenedMessage = 18000;
        public const TriggerType Fleet_InSector = 20000;
        public const TriggerType Fleet_InState = 21000;
        public const TriggerType Fleet_HostileTargets = 22000;
        public const TriggerType Fleet_DestroyedOrNoPilots = 23000;
        public const TriggerType Scenario_TimeElapsed = 100;
        public const TriggerType Scenario_TimeSinceDialogShown = 200;
        public const TriggerType Scenario_AllowDialog = 300;
        public const TriggerType Unit_ReceivedDamage = 30000;
        public const TriggerType Unit_TotalDamageReceived = 31000;
        public const TriggerType Unit_DockedAtUnit = 32000;
        public const TriggerType Unit_InSector = 33000;
        public const TriggerType Unit_NearSectorTarget = 34000;
        public const TriggerType Unit_HasCargo = 35000;
        public const TriggerType Units_Destroyed = 36000;
        public const TriggerType Dialog_MessageConfirmed = 50000;
        public const TriggerType Dialog_NumTimesStageShown = 51000;
        public const TriggerType Dialog_OptionConfirmed = 52000;
        public const TriggerType Dialog_StageFinished = 53000;

    }
}
