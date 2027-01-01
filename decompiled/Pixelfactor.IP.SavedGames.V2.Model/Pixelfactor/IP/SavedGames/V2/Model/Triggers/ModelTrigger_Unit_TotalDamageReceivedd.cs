// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9963
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Unit_TotalDamageReceivedd : ModelTrigger
    {
        // ---- Fields ----
        private float <Damage>k__BackingField; // 0x14
        private ComparisonOp <Operator>k__BackingField; // 0x18
        private ModelUnit <TargetUnit>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1E5D67C Offset: 0x1E5D67C
        public override TriggerType get_Type()
        {
            return 0x7918;
        }

        // RVA: 0x1E5D684 Offset: 0x1E5D684
        public float get_Damage()
        {
            return this;
        }

        // RVA: 0x1E5D68C Offset: 0x1E5D68C
        public void set_Damage(float value)
        {
            this.<Damage>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5D694 Offset: 0x1E5D694
        public ComparisonOp get_Operator()
        {
            return this.<Operator>k__BackingField;
        }

        // RVA: 0x1E5D69C Offset: 0x1E5D69C
        public void set_Operator(ComparisonOp value)
        {
            this.<Operator>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5D6A4 Offset: 0x1E5D6A4
        public ModelUnit get_TargetUnit()
        {
            return this.<TargetUnit>k__BackingField;
        }

        // RVA: 0x1E5D6AC Offset: 0x1E5D6AC
        public void set_TargetUnit(ModelUnit value)
        {
            this.<TargetUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5D6B4 Offset: 0x1E5D6B4
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
