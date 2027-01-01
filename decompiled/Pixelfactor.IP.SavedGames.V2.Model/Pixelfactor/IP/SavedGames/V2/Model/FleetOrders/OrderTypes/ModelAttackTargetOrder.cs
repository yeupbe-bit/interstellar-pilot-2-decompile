// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 9986
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelAttackTargetOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private ModelUnit <TargetUnit>k__BackingField; // 0x40
        private float <AttackPriority>k__BackingField; // 0x48

        // ---- Methods ----

        // RVA: 0x1E5F438 Offset: 0x1E5F438
        public ModelUnit get_TargetUnit()
        {
            return this.<TargetUnit>k__BackingField;
        }

        // RVA: 0x1E5F440 Offset: 0x1E5F440
        public void set_TargetUnit(ModelUnit value)
        {
            this.<TargetUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5F448 Offset: 0x1E5F448
        public float get_AttackPriority()
        {
            return this;
        }

        // RVA: 0x1E5F450 Offset: 0x1E5F450
        public void set_AttackPriority(float value)
        {
            this.<AttackPriority>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5F458 Offset: 0x1E5F458
        public override FleetOrderType get_OrderType()
        {
            return 8;
        }

        // RVA: 0x1E5EDDC Offset: 0x1E5EDDC
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
