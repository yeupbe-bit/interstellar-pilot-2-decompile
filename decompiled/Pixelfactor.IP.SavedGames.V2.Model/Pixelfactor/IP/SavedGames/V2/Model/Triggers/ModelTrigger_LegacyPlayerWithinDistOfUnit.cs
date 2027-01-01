// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9945
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_LegacyPlayerWithinDistOfUnit : ModelTrigger
    {
        // ---- Fields ----
        private float <Distance>k__BackingField; // 0x14
        private ModelUnit <TargetUnit>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E5D30C Offset: 0x1E5D30C
        public override TriggerType get_Type()
        {
            return 0x2f44;
        }

        // RVA: 0x1E5D314 Offset: 0x1E5D314
        public float get_Distance()
        {
            return this;
        }

        // RVA: 0x1E5D31C Offset: 0x1E5D31C
        public void set_Distance(float value)
        {
            this.<Distance>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5D324 Offset: 0x1E5D324
        public ModelUnit get_TargetUnit()
        {
            return this.<TargetUnit>k__BackingField;
        }

        // RVA: 0x1E5D32C Offset: 0x1E5D32C
        public void set_TargetUnit(ModelUnit value)
        {
            this.<TargetUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5D334 Offset: 0x1E5D334
        public void .ctor()
        {
            this.<Distance>k__BackingField = 0x43480000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
