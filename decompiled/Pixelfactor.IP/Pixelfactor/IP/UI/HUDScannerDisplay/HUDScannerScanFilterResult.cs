// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.HUDScannerDisplay
// TypeDefIndex: 900
// ============================================================================
namespace Pixelfactor.IP.UI.HUDScannerDisplay
{
    public struct HUDScannerScanFilterResult
    {
        // ---- Fields ----
        private bool <Stations>k__BackingField; // 0x0
        private bool <Ships>k__BackingField; // 0x1
        private bool <Cargo>k__BackingField; // 0x2
        private bool <Hostiles>k__BackingField; // 0x3
        private bool <Asteroids>k__BackingField; // 0x4
        private bool <Wormholes>k__BackingField; // 0x5

        // ---- Methods ----

        // RVA: 0x1EB6998 Offset: 0x1EB6998
        public bool get_Stations()
        {
            return this.<Stations>k__BackingField;
        }

        // RVA: 0x1EB69A0 Offset: 0x1EB69A0
        public void set_Stations(bool value)
        {
            this.<Stations>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1EB69AC Offset: 0x1EB69AC
        public bool get_Ships()
        {
            return this.<Ships>k__BackingField;
        }

        // RVA: 0x1EB69B4 Offset: 0x1EB69B4
        public void set_Ships(bool value)
        {
            this.<Ships>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1EB69C0 Offset: 0x1EB69C0
        public bool get_Cargo()
        {
            return this.<Cargo>k__BackingField;
        }

        // RVA: 0x1EB69C8 Offset: 0x1EB69C8
        public void set_Cargo(bool value)
        {
            this.<Cargo>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1EB69D4 Offset: 0x1EB69D4
        public bool get_Hostiles()
        {
            return this.<Hostiles>k__BackingField;
        }

        // RVA: 0x1EB69DC Offset: 0x1EB69DC
        public void set_Hostiles(bool value)
        {
            this.<Hostiles>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1EB69E8 Offset: 0x1EB69E8
        public bool get_Asteroids()
        {
            return this.<Asteroids>k__BackingField;
        }

        // RVA: 0x1EB69F0 Offset: 0x1EB69F0
        public void set_Asteroids(bool value)
        {
            this.<Asteroids>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1EB69FC Offset: 0x1EB69FC
        public bool get_Wormholes()
        {
            return this.<Wormholes>k__BackingField;
        }

        // RVA: 0x1EB6A04 Offset: 0x1EB6A04
        public void set_Wormholes(bool value)
        {
            this.<Wormholes>k__BackingField = (value & 1);
            return;
        }
    }
}
