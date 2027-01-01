// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UniverseWorld
// TypeDefIndex: 1683
// ============================================================================
namespace Pixelfactor.IP.Engine.UniverseWorld
{
    public class WorldPlayerPermissions : MonoBehaviour
    {
        // ---- Fields ----
        public bool AllowCargoPricesButton; // 0x18
        public bool AllowContinueOnCompletion; // 0x19
        public bool AllowDockMissionSpecs; // 0x1A
        public bool AllowDockPassengerModule; // 0x1B
        public bool AllowDockUIDockedShips; // 0x1C
        public bool AllowDockUIEquipment; // 0x1D
        public bool AllowDockUIFactionInfo; // 0x1E
        public bool AllowDockUIMap; // 0x1F
        public bool AllowDockUIMessages; // 0x20
        public bool AllowDockUIMissions; // 0x21
        public bool AllowDockUIRepair; // 0x22
        public bool AllowDockUIShipCargo; // 0x23
        public bool AllowDockUIShipTrader; // 0x24
        public bool AllowBuySectorIntel; // 0x25
        public bool AllowDockUITrade; // 0x26
        public bool AllowSaving; // 0x27
        public bool AllowTruce; // 0x28
        public bool AllowPropertyScreen; // 0x29
        public bool AllowFactionSettings; // 0x2A
        public bool AllowOrders; // 0x2B
        public bool AllowHypersleep; // 0x2C
        public bool AutoHidePlayerShieldAndHull; // 0x2D
        public bool AutoHideCapacitor; // 0x2E
        public bool AllowGodMode; // 0x2F
        public bool AllowHudViewOptions; // 0x30

        // ---- Methods ----

        // RVA: 0x2026CD8 Offset: 0x2026CD8
        public void .ctor()
        {
            this.AllowDockUIMessages = 0x101010101010101;
            this.AllowTruce = 0x101010101010101;
            this.AllowCargoPricesButton = 0x101010101010101;
            this.AllowHudViewOptions = 0x101010101010101;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
