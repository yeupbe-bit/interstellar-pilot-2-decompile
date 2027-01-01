// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 10011
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelSellCargoOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private int <FreeUnitsCompleteThreshold>k__BackingField; // 0x3C
        private float <MinBuyPriceMultiplier>k__BackingField; // 0x40
        private bool <SellOnlyListedCargos>k__BackingField; // 0x44
        private bool <CompleteWhenNoBuyerFound>k__BackingField; // 0x45
        private bool <CompleteWhenNoCargoToSell>k__BackingField; // 0x46
        private ModelUnit <ManualBuyerUnit>k__BackingField; // 0x48
        private float <CustomSellCargoTime>k__BackingField; // 0x50
        private List<ModelCargoClass> <SellCargoClasses>k__BackingField; // 0x58
        private bool <SellEquipment>k__BackingField; // 0x60

        // ---- Methods ----

        // RVA: 0x1E5F7E4 Offset: 0x1E5F7E4
        public int get_FreeUnitsCompleteThreshold()
        {
            return this.<FreeUnitsCompleteThreshold>k__BackingField;
        }

        // RVA: 0x1E5F7EC Offset: 0x1E5F7EC
        public void set_FreeUnitsCompleteThreshold(int value)
        {
            this.<FreeUnitsCompleteThreshold>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F7F4 Offset: 0x1E5F7F4
        public float get_MinBuyPriceMultiplier()
        {
            return this;
        }

        // RVA: 0x1E5F7FC Offset: 0x1E5F7FC
        public void set_MinBuyPriceMultiplier(float value)
        {
            this.<MinBuyPriceMultiplier>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5F804 Offset: 0x1E5F804
        public bool get_SellOnlyListedCargos()
        {
            return this.<SellOnlyListedCargos>k__BackingField;
        }

        // RVA: 0x1E5F80C Offset: 0x1E5F80C
        public void set_SellOnlyListedCargos(bool value)
        {
            this.<SellOnlyListedCargos>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5F818 Offset: 0x1E5F818
        public bool get_CompleteWhenNoBuyerFound()
        {
            return this.<CompleteWhenNoBuyerFound>k__BackingField;
        }

        // RVA: 0x1E5F820 Offset: 0x1E5F820
        public void set_CompleteWhenNoBuyerFound(bool value)
        {
            this.<CompleteWhenNoBuyerFound>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5F82C Offset: 0x1E5F82C
        public bool get_CompleteWhenNoCargoToSell()
        {
            return this.<CompleteWhenNoCargoToSell>k__BackingField;
        }

        // RVA: 0x1E5F834 Offset: 0x1E5F834
        public void set_CompleteWhenNoCargoToSell(bool value)
        {
            this.<CompleteWhenNoCargoToSell>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5F840 Offset: 0x1E5F840
        public ModelUnit get_ManualBuyerUnit()
        {
            return this.<ManualBuyerUnit>k__BackingField;
        }

        // RVA: 0x1E5F848 Offset: 0x1E5F848
        public void set_ManualBuyerUnit(ModelUnit value)
        {
            this.<ManualBuyerUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x1E5F850 Offset: 0x1E5F850
        public float get_CustomSellCargoTime()
        {
            return this;
        }

        // RVA: 0x1E5F858 Offset: 0x1E5F858
        public void set_CustomSellCargoTime(float value)
        {
            this.<CustomSellCargoTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5F860 Offset: 0x1E5F860
        public List<ModelCargoClass> get_SellCargoClasses()
        {
            return this.<SellCargoClasses>k__BackingField;
        }

        // RVA: 0x1E5F868 Offset: 0x1E5F868
        public void set_SellCargoClasses(List<ModelCargoClass> value)
        {
            this.<SellCargoClasses>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x58), value); // tail call
            return;
        }

        // RVA: 0x1E5F870 Offset: 0x1E5F870
        public bool get_SellEquipment()
        {
            return this.<SellEquipment>k__BackingField;
        }

        // RVA: 0x1E5F878 Offset: 0x1E5F878
        public void set_SellEquipment(bool value)
        {
            this.<SellEquipment>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5F884 Offset: 0x1E5F884
        public override FleetOrderType get_OrderType()
        {
            return 14;
        }

        // RVA: 0x1E5EFE4 Offset: 0x1E5EFE4
        public void .ctor()
        {
            if ((*(0x3B0A3CC) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelCargoClass>));
                goto L_1E5F024;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCargoClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelCargoClass>));
            *(0x3B0A3CC) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelCargoClass>));
            L_1E5F024:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5F078;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.<SellCargoClasses>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
            L_1E5F078:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
