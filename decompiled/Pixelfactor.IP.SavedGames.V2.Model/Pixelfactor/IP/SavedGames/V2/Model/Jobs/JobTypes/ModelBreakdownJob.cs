// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes
// TypeDefIndex: 9975
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes
{
    public class ModelBreakdownJob : ModelJob
    {
        // ---- Fields ----
        private ModelSector <BreakdownDestinationSector>k__BackingField; // 0x38
        private Vec3 <BreakdownDestinationPosition>k__BackingField; // 0x40
        private ModelUnitClass <BreakdownUnitClass>k__BackingField; // 0x4C

        // ---- Methods ----

        // RVA: 0x1E5E188 Offset: 0x1E5E188
        public override JobType get_JobType()
        {
            return 4;
        }

        // RVA: 0x1E5E190 Offset: 0x1E5E190
        public ModelSector get_BreakdownDestinationSector()
        {
            return this.<BreakdownDestinationSector>k__BackingField;
        }

        // RVA: 0x1E5E198 Offset: 0x1E5E198
        public void set_BreakdownDestinationSector(ModelSector value)
        {
            this.<BreakdownDestinationSector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x38), value); // tail call
            return;
        }

        // RVA: 0x1E5E1A0 Offset: 0x1E5E1A0
        public Vec3 get_BreakdownDestinationPosition()
        {
            return this;
        }

        // RVA: 0x1E5E1AC Offset: 0x1E5E1AC
        public void set_BreakdownDestinationPosition(Vec3 value)
        {
            this.<BreakdownDestinationPosition>k__BackingField = f0;
            MEM64(this + 0x48) = f1;
            MEM32(this + 0x48) = f2;
            return;
        }

        // RVA: 0x1E5E1B8 Offset: 0x1E5E1B8
        public ModelUnitClass get_BreakdownUnitClass()
        {
            return this.<BreakdownUnitClass>k__BackingField;
        }

        // RVA: 0x1E5E1C0 Offset: 0x1E5E1C0
        public void set_BreakdownUnitClass(ModelUnitClass value)
        {
            this.<BreakdownUnitClass>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5E1C8 Offset: 0x1E5E1C8
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
