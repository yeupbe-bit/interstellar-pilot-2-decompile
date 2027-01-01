// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 10019
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelUniverseTradeOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private int <MinBuyQuantity>k__BackingField; // 0x3C
        private float <MinBuyCargoPercentage>k__BackingField; // 0x40
        private bool <TradeOnlySpecificCargoClasses>k__BackingField; // 0x44
        private List<ModelCargoClass> <TradeSpecificCargoClasses>k__BackingField; // 0x48

        // ---- Methods ----

        // RVA: 0x1E5F91C Offset: 0x1E5F91C
        public int get_MinBuyQuantity()
        {
            return this.<MinBuyQuantity>k__BackingField;
        }

        // RVA: 0x1E5F924 Offset: 0x1E5F924
        public void set_MinBuyQuantity(int value)
        {
            this.<MinBuyQuantity>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F92C Offset: 0x1E5F92C
        public float get_MinBuyCargoPercentage()
        {
            return this;
        }

        // RVA: 0x1E5F934 Offset: 0x1E5F934
        public void set_MinBuyCargoPercentage(float value)
        {
            this.<MinBuyCargoPercentage>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5F93C Offset: 0x1E5F93C
        public bool get_TradeOnlySpecificCargoClasses()
        {
            return this.<TradeOnlySpecificCargoClasses>k__BackingField;
        }

        // RVA: 0x1E5F944 Offset: 0x1E5F944
        public void set_TradeOnlySpecificCargoClasses(bool value)
        {
            this.<TradeOnlySpecificCargoClasses>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5F950 Offset: 0x1E5F950
        public List<ModelCargoClass> get_TradeSpecificCargoClasses()
        {
            return this.<TradeSpecificCargoClasses>k__BackingField;
        }

        // RVA: 0x1E5F958 Offset: 0x1E5F958
        public void set_TradeSpecificCargoClasses(List<ModelCargoClass> value)
        {
            this.<TradeSpecificCargoClasses>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x1E5F960 Offset: 0x1E5F960
        public override FleetOrderType get_OrderType()
        {
            return 10;
        }

        // RVA: 0x1E5EDF4 Offset: 0x1E5EDF4
        public void .ctor()
        {
            if ((*(0x3B0A3CD) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelCargoClass>));
                goto L_1E5EE34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCargoClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelCargoClass>));
            *(0x3B0A3CD) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelCargoClass>));
            L_1E5EE34:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5EE88;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.<TradeSpecificCargoClasses>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
            L_1E5EE88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
