// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions
// TypeDefIndex: 9972
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions
{
    public class ModelCourierMission : ModelMission
    {
        // ---- Fields ----
        private ModelUnit <PickupUnit>k__BackingField; // 0x68
        private ModelUnit <DestinationUnit>k__BackingField; // 0x70
        private ModelComponentUnitCargoDataItem <CargoItem>k__BackingField; // 0x78
        private bool <HasPlayerPickedUpCargo>k__BackingField; // 0x80

        // ---- Methods ----

        // RVA: 0x1E5E02C Offset: 0x1E5E02C
        public override MissionType get_MissionType()
        {
            return 1;
        }

        // RVA: 0x1E5E034 Offset: 0x1E5E034
        public ModelUnit get_PickupUnit()
        {
            return this.<PickupUnit>k__BackingField;
        }

        // RVA: 0x1E5E03C Offset: 0x1E5E03C
        public void set_PickupUnit(ModelUnit value)
        {
            this.<PickupUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x68), value); // tail call
            return;
        }

        // RVA: 0x1E5E044 Offset: 0x1E5E044
        public ModelUnit get_DestinationUnit()
        {
            return this.<DestinationUnit>k__BackingField;
        }

        // RVA: 0x1E5E04C Offset: 0x1E5E04C
        public void set_DestinationUnit(ModelUnit value)
        {
            this.<DestinationUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x70), value); // tail call
            return;
        }

        // RVA: 0x1E5E054 Offset: 0x1E5E054
        public ModelComponentUnitCargoDataItem get_CargoItem()
        {
            return this.<CargoItem>k__BackingField;
        }

        // RVA: 0x1E5E05C Offset: 0x1E5E05C
        public void set_CargoItem(ModelComponentUnitCargoDataItem value)
        {
            this.<CargoItem>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x78), value); // tail call
            return;
        }

        // RVA: 0x1E5E064 Offset: 0x1E5E064
        public bool get_HasPlayerPickedUpCargo()
        {
            return this.<HasPlayerPickedUpCargo>k__BackingField;
        }

        // RVA: 0x1E5E06C Offset: 0x1E5E06C
        public void set_HasPlayerPickedUpCargo(bool value)
        {
            this.<HasPlayerPickedUpCargo>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5E078 Offset: 0x1E5E078
        public void .ctor()
        {
            Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMission.ctor(this); // tail call
            return;
        }
    }
}
