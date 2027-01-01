// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9960
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Unit_HasCargo : ModelTrigger
    {
        // ---- Fields ----
        private ModelCargoClass <CargoTypeId>k__BackingField; // 0x14
        public ComparisonOp Operator; // 0x18
        private int <Quantity>k__BackingField; // 0x1C
        private ModelUnit <TargetUnit>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1E5D5CC Offset: 0x1E5D5CC
        public override TriggerType get_Type()
        {
            return 0x88b8;
        }

        // RVA: 0x1E5D5D4 Offset: 0x1E5D5D4
        public ModelCargoClass get_CargoTypeId()
        {
            return this.<CargoTypeId>k__BackingField;
        }

        // RVA: 0x1E5D5DC Offset: 0x1E5D5DC
        public void set_CargoTypeId(ModelCargoClass value)
        {
            this.<CargoTypeId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5D5E4 Offset: 0x1E5D5E4
        public int get_Quantity()
        {
            return this.<Quantity>k__BackingField;
        }

        // RVA: 0x1E5D5EC Offset: 0x1E5D5EC
        public void set_Quantity(int value)
        {
            this.<Quantity>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5D5F4 Offset: 0x1E5D5F4
        public ModelUnit get_TargetUnit()
        {
            return this.<TargetUnit>k__BackingField;
        }

        // RVA: 0x1E5D5FC Offset: 0x1E5D5FC
        public void set_TargetUnit(ModelUnit value)
        {
            this.<TargetUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5D604 Offset: 0x1E5D604
        public void .ctor()
        {
            this.Operator = f0;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
