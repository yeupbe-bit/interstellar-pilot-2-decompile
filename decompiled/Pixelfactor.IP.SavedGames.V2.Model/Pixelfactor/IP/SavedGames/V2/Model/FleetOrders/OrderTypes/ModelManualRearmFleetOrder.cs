// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 9996
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelManualRearmFleetOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private InsufficientCreditsMode <InsufficientCreditsMode>k__BackingField; // 0x3C
        private ModelUnit <RearmLocationUnit>k__BackingField; // 0x40
        private float <EquipmentCargoUsage>k__BackingField; // 0x48

        // ---- Methods ----

        // RVA: 0x1E5F560 Offset: 0x1E5F560
        public InsufficientCreditsMode get_InsufficientCreditsMode()
        {
            return this.<InsufficientCreditsMode>k__BackingField;
        }

        // RVA: 0x1E5F568 Offset: 0x1E5F568
        public void set_InsufficientCreditsMode(InsufficientCreditsMode value)
        {
            this.<InsufficientCreditsMode>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F570 Offset: 0x1E5F570
        public ModelUnit get_RearmLocationUnit()
        {
            return this.<RearmLocationUnit>k__BackingField;
        }

        // RVA: 0x1E5F578 Offset: 0x1E5F578
        public void set_RearmLocationUnit(ModelUnit value)
        {
            this.<RearmLocationUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5F580 Offset: 0x1E5F580
        public float get_EquipmentCargoUsage()
        {
            return this;
        }

        // RVA: 0x1E5F588 Offset: 0x1E5F588
        public void set_EquipmentCargoUsage(float value)
        {
            this.<EquipmentCargoUsage>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5F590 Offset: 0x1E5F590
        public override FleetOrderType get_OrderType()
        {
            return 0x20;
        }

        // RVA: 0x1E5F16C Offset: 0x1E5F16C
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
