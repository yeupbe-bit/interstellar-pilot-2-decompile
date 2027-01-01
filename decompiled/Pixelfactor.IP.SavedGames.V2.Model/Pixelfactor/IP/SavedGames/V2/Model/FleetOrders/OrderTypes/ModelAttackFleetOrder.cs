// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 9985
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelAttackFleetOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private ModelFleet <Target>k__BackingField; // 0x40
        private float <AttackPriority>k__BackingField; // 0x48

        // ---- Methods ----

        // RVA: 0x1E5F410 Offset: 0x1E5F410
        public ModelFleet get_Target()
        {
            return this.<Target>k__BackingField;
        }

        // RVA: 0x1E5F418 Offset: 0x1E5F418
        public void set_Target(ModelFleet value)
        {
            this.<Target>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5F420 Offset: 0x1E5F420
        public float get_AttackPriority()
        {
            return this;
        }

        // RVA: 0x1E5F428 Offset: 0x1E5F428
        public void set_AttackPriority(float value)
        {
            this.<AttackPriority>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5F430 Offset: 0x1E5F430
        public override FleetOrderType get_OrderType()
        {
            return 9;
        }

        // RVA: 0x1E5F0AC Offset: 0x1E5F0AC
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
