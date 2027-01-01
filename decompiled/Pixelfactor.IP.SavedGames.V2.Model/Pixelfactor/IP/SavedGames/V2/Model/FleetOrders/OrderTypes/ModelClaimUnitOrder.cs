// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 9988
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelClaimUnitOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private ModelUnit <Unit>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5F4C0 Offset: 0x1E5F4C0
        public ModelUnit get_Unit()
        {
            return this.<Unit>k__BackingField;
        }

        // RVA: 0x1E5F4C8 Offset: 0x1E5F4C8
        public void set_Unit(ModelUnit value)
        {
            this.<Unit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5F4D0 Offset: 0x1E5F4D0
        public override FleetOrderType get_OrderType()
        {
            return 0x23;
        }

        // RVA: 0x1E5F284 Offset: 0x1E5F284
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
