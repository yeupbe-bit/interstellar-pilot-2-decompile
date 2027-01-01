// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1836
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class SellCargoOrder : FleetOrder
    {
        // ---- Fields ----
        public bool CompleteWhenNoBuyerFound; // 0x54
        public bool CompleteWhenNoCargoToSell; // 0x55
        public float CustomSellCargoTime; // 0x58
        public int FreeUnitsCompleteThreshold; // 0x5C
        public CargoTrader ManualBuyer; // 0x60
        public float MinBuyPriceMultiplier; // 0x68
        private List<CargoClass> sellCargoClasses; // 0x70
        public bool SellEquipment; // 0x78
        public bool SellOnlyListedCargos; // 0x79

        // ---- Methods ----

        // RVA: 0x2085F00 Offset: 0x2085F00
        public List<CargoClass> get_SellCargoClasses()
        {
            return this.sellCargoClasses;
        }

        // RVA: 0x2085F08 Offset: 0x2085F08
        public override FleetOrderType get_OrderType()
        {
            return 14;
        }

        // RVA: 0x2085F10 Offset: 0x2085F10
        public override string GetDescription()
        {
            if ((*(0x3B0B7E5) & 1) != 0) {
                x19 = this;
                goto L_2085F60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT("Sell cargo" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Sell {0}" /* string literal */);
            *(0x3B0B7E5) = 1;
            L_2085F60:
            if (this.sellCargoClasses == 0) {
                x0 = this.sellCargoClasses;
                goto L_2085FC4;
            }
            if (MEM32(this.sellCargoClasses + 0x18) != 1) goto L_2085FAC;
            t1 = System.Collections.Generic.List<object>.get_Item(this.sellCargoClasses, 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_2085FC4;
            }
            return System.String.Format("Sell {0}" /* string literal */, MEM64(t1 + 0x30)); // tail call
            L_2085FAC:
            return "Sell cargo" /* string literal */;
            L_2085FC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2085FC8 Offset: 0x2085FC8
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7E6) & 1) != 0) {
                x19 = this;
                goto L_2085FF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveSellCargoOrder>()));
            *(0x3B0B7E6) = 1;
            L_2085FF4:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2086038;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2086038;
            }
            MEM64(t2 + 0x68) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x68), this);
            return t2;
            L_2086038:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208603C Offset: 0x208603C
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x2086044 Offset: 0x2086044
        public void .ctor()
        {
            if ((*(0x3B0B7E7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
                goto L_2086088;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoClass>));
            *(0x3B0B7E7) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
            L_2086088:
            this.CompleteWhenNoCargoToSell = 1;
            this.FreeUnitsCompleteThreshold = -1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_208610C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.sellCargoClasses = x0;
            IL2CPP_WRITE_BARRIER((this + 0x70), x0);
            MEM8(this + 0x18) = 1;
            MEM8(this + 0x20) = 1;
            MEM8(this + 0x28) = 1;
            MEM8(this + 0x34) = 1;
            MEM32(this + 0x38) = 1;
            MEM32(this + 0x48) = -1;
            MEM32(this + 0x24) = 0x3f000000;
            MEM32(this + 0x2C) = 0x43340000;
            MEM32(this + 0x50) = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_208610C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
