// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.HUDScannerDisplay
// TypeDefIndex: 899
// ============================================================================
namespace Pixelfactor.IP.UI.HUDScannerDisplay
{
    public class HUDScannerItem
    {
        // ---- Fields ----
        private Unit <Unit>k__BackingField; // 0x10
        private float <Distance>k__BackingField; // 0x18
        private bool <IsCustomWaypoint>k__BackingField; // 0x1C
        private bool <IsMissionWaypoint>k__BackingField; // 0x1D

        // ---- Methods ----

        // RVA: 0x1EB6950 Offset: 0x1EB6950
        public Unit get_Unit()
        {
            return this.<Unit>k__BackingField;
        }

        // RVA: 0x1EB6958 Offset: 0x1EB6958
        public void set_Unit(Unit value)
        {
            this.<Unit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1EB6960 Offset: 0x1EB6960
        public float get_Distance()
        {
            return this;
        }

        // RVA: 0x1EB6968 Offset: 0x1EB6968
        public void set_Distance(float value)
        {
            this.<Distance>k__BackingField = f0;
            return;
        }

        // RVA: 0x1EB6970 Offset: 0x1EB6970
        public bool get_IsCustomWaypoint()
        {
            return this.<IsCustomWaypoint>k__BackingField;
        }

        // RVA: 0x1EB6978 Offset: 0x1EB6978
        public void set_IsCustomWaypoint(bool value)
        {
            this.<IsCustomWaypoint>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1EB6984 Offset: 0x1EB6984
        public bool get_IsMissionWaypoint()
        {
            return this.<IsMissionWaypoint>k__BackingField;
        }

        // RVA: 0x1EB698C Offset: 0x1EB698C
        public void set_IsMissionWaypoint(bool value)
        {
            this.<IsMissionWaypoint>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1EB6284 Offset: 0x1EB6284
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
