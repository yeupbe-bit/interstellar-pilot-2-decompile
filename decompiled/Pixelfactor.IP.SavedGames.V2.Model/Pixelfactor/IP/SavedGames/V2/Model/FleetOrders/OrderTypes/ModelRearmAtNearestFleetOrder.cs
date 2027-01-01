// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 10007
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelRearmAtNearestFleetOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private InsufficientCreditsMode <InsufficientCreditsMode>k__BackingField; // 0x3C
        private float <EquipmentCargoUsage>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5F774 Offset: 0x1E5F774
        public InsufficientCreditsMode get_InsufficientCreditsMode()
        {
            return this.<InsufficientCreditsMode>k__BackingField;
        }

        // RVA: 0x1E5F77C Offset: 0x1E5F77C
        public void set_InsufficientCreditsMode(InsufficientCreditsMode value)
        {
            this.<InsufficientCreditsMode>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F784 Offset: 0x1E5F784
        public float get_EquipmentCargoUsage()
        {
            return this;
        }

        // RVA: 0x1E5F78C Offset: 0x1E5F78C
        public void set_EquipmentCargoUsage(float value)
        {
            this.<EquipmentCargoUsage>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5F794 Offset: 0x1E5F794
        public override FleetOrderType get_OrderType()
        {
            return 0x21;
        }

        // RVA: 0x1E5F18C Offset: 0x1E5F18C
        public void .ctor()
        {
            this.<EquipmentCargoUsage>k__BackingField = 0x3e800000;
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
