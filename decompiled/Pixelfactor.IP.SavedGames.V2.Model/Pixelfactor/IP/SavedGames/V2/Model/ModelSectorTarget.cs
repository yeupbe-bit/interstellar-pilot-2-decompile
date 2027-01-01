// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9915
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelSectorTarget
    {
        // ---- Fields ----
        private Vec3 <Position>k__BackingField; // 0x10
        private ModelSector <Sector>k__BackingField; // 0x20
        private ModelUnit <TargetUnit>k__BackingField; // 0x28
        private ModelFleet <TargetFleet>k__BackingField; // 0x30
        private bool <HadValidTarget>k__BackingField; // 0x38

        // ---- Methods ----

        // RVA: 0x1E5C1C0 Offset: 0x1E5C1C0
        public Vec3 get_Position()
        {
            return this;
        }

        // RVA: 0x1E5C1CC Offset: 0x1E5C1CC
        public void set_Position(Vec3 value)
        {
            this.<Position>k__BackingField = f0;
            MEM64(this + 0x18) = f1;
            MEM32(this + 0x18) = f2;
            return;
        }

        // RVA: 0x1E5C1D8 Offset: 0x1E5C1D8
        public ModelSector get_Sector()
        {
            return this.<Sector>k__BackingField;
        }

        // RVA: 0x1E5C1E0 Offset: 0x1E5C1E0
        public void set_Sector(ModelSector value)
        {
            this.<Sector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5C1E8 Offset: 0x1E5C1E8
        public ModelUnit get_TargetUnit()
        {
            return this.<TargetUnit>k__BackingField;
        }

        // RVA: 0x1E5C1F0 Offset: 0x1E5C1F0
        public void set_TargetUnit(ModelUnit value)
        {
            this.<TargetUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5C1F8 Offset: 0x1E5C1F8
        public ModelFleet get_TargetFleet()
        {
            return this.<TargetFleet>k__BackingField;
        }

        // RVA: 0x1E5C200 Offset: 0x1E5C200
        public void set_TargetFleet(ModelFleet value)
        {
            this.<TargetFleet>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1E5C208 Offset: 0x1E5C208
        public bool get_HadValidTarget()
        {
            return this.<HadValidTarget>k__BackingField;
        }

        // RVA: 0x1E5C210 Offset: 0x1E5C210
        public void set_HadValidTarget(bool value)
        {
            this.<HadValidTarget>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5C21C Offset: 0x1E5C21C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
