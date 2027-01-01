// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9943
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Fleet_InSector : ModelTrigger
    {
        // ---- Fields ----
        private ModelFleet <Fleet>k__BackingField; // 0x18
        private ModelSector <Sector>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1E5D2BC Offset: 0x1E5D2BC
        public override TriggerType get_Type()
        {
            return 0x4e20;
        }

        // RVA: 0x1E5D2C4 Offset: 0x1E5D2C4
        public ModelFleet get_Fleet()
        {
            return this.<Fleet>k__BackingField;
        }

        // RVA: 0x1E5D2CC Offset: 0x1E5D2CC
        public void set_Fleet(ModelFleet value)
        {
            this.<Fleet>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5D2D4 Offset: 0x1E5D2D4
        public ModelSector get_Sector()
        {
            return this.<Sector>k__BackingField;
        }

        // RVA: 0x1E5D2DC Offset: 0x1E5D2DC
        public void set_Sector(ModelSector value)
        {
            this.<Sector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5D2E4 Offset: 0x1E5D2E4
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
