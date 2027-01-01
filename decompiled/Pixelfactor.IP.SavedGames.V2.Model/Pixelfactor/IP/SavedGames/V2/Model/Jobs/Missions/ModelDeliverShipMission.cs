// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions
// TypeDefIndex: 9973
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions
{
    public class ModelDeliverShipMission : ModelMission
    {
        // ---- Fields ----
        private ModelUnitClass <UnitClass>k__BackingField; // 0x68
        private ModelUnit <DestinationUnit>k__BackingField; // 0x70

        // ---- Methods ----

        // RVA: 0x1E5E07C Offset: 0x1E5E07C
        public override MissionType get_MissionType()
        {
            return 2;
        }

        // RVA: 0x1E5E084 Offset: 0x1E5E084
        public ModelUnitClass get_UnitClass()
        {
            return this.<UnitClass>k__BackingField;
        }

        // RVA: 0x1E5E08C Offset: 0x1E5E08C
        public void set_UnitClass(ModelUnitClass value)
        {
            this.<UnitClass>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5E094 Offset: 0x1E5E094
        public ModelUnit get_DestinationUnit()
        {
            return this.<DestinationUnit>k__BackingField;
        }

        // RVA: 0x1E5E09C Offset: 0x1E5E09C
        public void set_DestinationUnit(ModelUnit value)
        {
            this.<DestinationUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x70), value); // tail call
            return;
        }

        // RVA: 0x1E5E0A4 Offset: 0x1E5E0A4
        public void .ctor()
        {
            Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMission.ctor(this); // tail call
            return;
        }
    }
}
