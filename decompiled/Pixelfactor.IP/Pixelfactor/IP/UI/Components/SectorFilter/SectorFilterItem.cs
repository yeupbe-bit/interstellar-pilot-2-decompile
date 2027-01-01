// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Components.SectorFilter
// TypeDefIndex: 942
// ============================================================================
namespace Pixelfactor.IP.UI.Components.SectorFilter
{
    public class SectorFilterItem
    {
        // ---- Fields ----
        private Sector <Sector>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x1EBF1DC Offset: 0x1EBF1DC
        public Sector get_Sector()
        {
            return this.<Sector>k__BackingField;
        }

        // RVA: 0x1EBF1E4 Offset: 0x1EBF1E4
        public void set_Sector(Sector value)
        {
            this.<Sector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1EBF1EC Offset: 0x1EBF1EC
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
