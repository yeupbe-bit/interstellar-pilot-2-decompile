// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes
// TypeDefIndex: 9976
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes
{
    public class ModelCourierJob : ModelJob
    {
        // ---- Fields ----
        private ModelUnit <PickupUnit>k__BackingField; // 0x38
        private ModelUnit <DestinationUnit>k__BackingField; // 0x40
        private ModelComponentUnitCargoDataItem <Cargo>k__BackingField; // 0x48

        // ---- Methods ----

        // RVA: 0x1E5E1D0 Offset: 0x1E5E1D0
        public override JobType get_JobType()
        {
            return 1;
        }

        // RVA: 0x1E5E1D8 Offset: 0x1E5E1D8
        public ModelUnit get_PickupUnit()
        {
            return this.<PickupUnit>k__BackingField;
        }

        // RVA: 0x1E5E1E0 Offset: 0x1E5E1E0
        public void set_PickupUnit(ModelUnit value)
        {
            this.<PickupUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x38), value); // tail call
            return;
        }

        // RVA: 0x1E5E1E8 Offset: 0x1E5E1E8
        public ModelUnit get_DestinationUnit()
        {
            return this.<DestinationUnit>k__BackingField;
        }

        // RVA: 0x1E5E1F0 Offset: 0x1E5E1F0
        public void set_DestinationUnit(ModelUnit value)
        {
            this.<DestinationUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5E1F8 Offset: 0x1E5E1F8
        public ModelComponentUnitCargoDataItem get_Cargo()
        {
            return this.<Cargo>k__BackingField;
        }

        // RVA: 0x1E5E200 Offset: 0x1E5E200
        public void set_Cargo(ModelComponentUnitCargoDataItem value)
        {
            this.<Cargo>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x1E5E208 Offset: 0x1E5E208
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
