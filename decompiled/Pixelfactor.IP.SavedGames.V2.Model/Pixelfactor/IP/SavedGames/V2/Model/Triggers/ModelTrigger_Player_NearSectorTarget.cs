// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9952
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Player_NearSectorTarget : ModelTrigger
    {
        // ---- Fields ----
        private float <Distance>k__BackingField; // 0x14
        private ModelSectorTarget <Target>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E5D400 Offset: 0x1E5D400
        public override TriggerType get_Type()
        {
            return 0x2ee0;
        }

        // RVA: 0x1E5D408 Offset: 0x1E5D408
        public float get_Distance()
        {
            return this;
        }

        // RVA: 0x1E5D410 Offset: 0x1E5D410
        public void set_Distance(float value)
        {
            this.<Distance>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5D418 Offset: 0x1E5D418
        public ModelSectorTarget get_Target()
        {
            return this.<Target>k__BackingField;
        }

        // RVA: 0x1E5D420 Offset: 0x1E5D420
        public void set_Target(ModelSectorTarget value)
        {
            this.<Target>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5D428 Offset: 0x1E5D428
        public void .ctor()
        {
            this.<Distance>k__BackingField = 0x43480000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
