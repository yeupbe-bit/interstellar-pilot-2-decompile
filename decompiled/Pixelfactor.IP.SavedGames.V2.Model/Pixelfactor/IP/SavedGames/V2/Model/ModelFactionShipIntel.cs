// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9887
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public struct ModelFactionShipIntel
    {
        // ---- Fields ----
        private ModelUnit <Unit>k__BackingField; // 0x0
        private ModelSector <LastKnownSector>k__BackingField; // 0x8
        private Vec3 <LastKnownPosition>k__BackingField; // 0x10
        private int <TimeOfDiscovery>k__BackingField; // 0x1C

        // ---- Methods ----

        // RVA: 0x1E5A9A4 Offset: 0x1E5A9A4
        public ModelUnit get_Unit()
        {
            return this.<Unit>k__BackingField;
        }

        // RVA: 0x1E5A9AC Offset: 0x1E5A9AC
        public void set_Unit(ModelUnit value)
        {
            this.<Unit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER(this, value); // tail call
            return;
        }

        // RVA: 0x1E5A9B4 Offset: 0x1E5A9B4
        public ModelSector get_LastKnownSector()
        {
            return this.<LastKnownSector>k__BackingField;
        }

        // RVA: 0x1E5A9BC Offset: 0x1E5A9BC
        public void set_LastKnownSector(ModelSector value)
        {
            this.<LastKnownSector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x8), value); // tail call
            return;
        }

        // RVA: 0x1E5A9C4 Offset: 0x1E5A9C4
        public Vec3 get_LastKnownPosition()
        {
            return this;
        }

        // RVA: 0x1E5A9D0 Offset: 0x1E5A9D0
        public void set_LastKnownPosition(Vec3 value)
        {
            this.<LastKnownPosition>k__BackingField = f0;
            MEM64(this + 0x18) = f1;
            MEM32(this + 0x18) = f2;
            return;
        }

        // RVA: 0x1E5A9DC Offset: 0x1E5A9DC
        public int get_TimeOfDiscovery()
        {
            return this.<TimeOfDiscovery>k__BackingField;
        }

        // RVA: 0x1E5A9E4 Offset: 0x1E5A9E4
        public void set_TimeOfDiscovery(int value)
        {
            this.<TimeOfDiscovery>k__BackingField = value;
            return;
        }
    }
}
