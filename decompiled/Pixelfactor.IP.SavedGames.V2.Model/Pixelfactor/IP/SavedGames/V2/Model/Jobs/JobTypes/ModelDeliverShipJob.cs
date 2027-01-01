// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes
// TypeDefIndex: 9977
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes
{
    public class ModelDeliverShipJob : ModelJob
    {
        // ---- Fields ----
        private ModelUnitClass <UnitClass>k__BackingField; // 0x38
        private ModelUnit <DestinationUnit>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5E210 Offset: 0x1E5E210
        public override JobType get_JobType()
        {
            return 2;
        }

        // RVA: 0x1E5E218 Offset: 0x1E5E218
        public ModelUnitClass get_UnitClass()
        {
            return this.<UnitClass>k__BackingField;
        }

        // RVA: 0x1E5E220 Offset: 0x1E5E220
        public void set_UnitClass(ModelUnitClass value)
        {
            this.<UnitClass>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5E228 Offset: 0x1E5E228
        public ModelUnit get_DestinationUnit()
        {
            return this.<DestinationUnit>k__BackingField;
        }

        // RVA: 0x1E5E230 Offset: 0x1E5E230
        public void set_DestinationUnit(ModelUnit value)
        {
            this.<DestinationUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5E238 Offset: 0x1E5E238
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
