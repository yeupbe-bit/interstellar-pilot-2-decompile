// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud
// TypeDefIndex: 709
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud
{
    public struct TargetScanResult
    {
        // ---- Fields ----
        public int TractorableCargoCount; // 0x0
        public int HostileShipAndStationCount; // 0x4
        public int NonCargoCount; // 0x8
        public UnitType UnitTypeMask; // 0xC
        public bool GateTargets; // 0x10
        public bool StationTargets; // 0x11
        public bool ShipTargets; // 0x12
        public bool CargoTargets; // 0x13
        public bool HostileTargets; // 0x14
        public bool OwnedTargets; // 0x15
        public bool HostileTargetsInCombat; // 0x16
        public bool HostileTargetsInCombatTargettingPlayerFaction; // 0x17

    }
}
