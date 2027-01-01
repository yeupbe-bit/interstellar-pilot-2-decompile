// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9897
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelMoon
    {
        // ---- Fields ----
        private ModelUnit <Unit>k__BackingField; // 0x10
        private ModelUnit <OrbitUnit>k__BackingField; // 0x18
        private Vec3 <OffsetFromPlanet>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1E5B5F8 Offset: 0x1E5B5F8
        public ModelUnit get_Unit()
        {
            return this.<Unit>k__BackingField;
        }

        // RVA: 0x1E5B600 Offset: 0x1E5B600
        public void set_Unit(ModelUnit value)
        {
            this.<Unit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5B608 Offset: 0x1E5B608
        public ModelUnit get_OrbitUnit()
        {
            return this.<OrbitUnit>k__BackingField;
        }

        // RVA: 0x1E5B610 Offset: 0x1E5B610
        public void set_OrbitUnit(ModelUnit value)
        {
            this.<OrbitUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5B618 Offset: 0x1E5B618
        public Vec3 get_OffsetFromPlanet()
        {
            return this;
        }

        // RVA: 0x1E5B624 Offset: 0x1E5B624
        public void set_OffsetFromPlanet(Vec3 value)
        {
            this.<OffsetFromPlanet>k__BackingField = f0;
            MEM64(this + 0x28) = f1;
            MEM32(this + 0x28) = f2;
            return;
        }

        // RVA: 0x1E5B630 Offset: 0x1E5B630
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
