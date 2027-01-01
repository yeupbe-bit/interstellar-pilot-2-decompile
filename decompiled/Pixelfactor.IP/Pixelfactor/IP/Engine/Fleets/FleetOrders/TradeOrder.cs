// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1839
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class TradeOrder : FleetOrder
    {
        // ---- Fields ----
        public float MinBuyCargoPercentage; // 0x54
        public int MinBuyQuantity; // 0x58

        // ---- Methods ----

        // RVA: 0x20868D8 Offset: 0x20868D8
        public override FleetOrderType get_OrderType()
        {
            return 15;
        }

        // RVA: 0x20868E0 Offset: 0x20868E0
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7ED) & 1) != 0) {
                x19 = this;
                goto L_208690C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveTradeOrder>()));
            *(0x3B0B7ED) = 1;
            L_208690C:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2086950;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2086950;
            }
            MEM64(t2 + 0x60) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x60), this);
            return t2;
            L_2086950:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2086954 Offset: 0x2086954
        public override string GetDescription()
        {
            if ((*(0x3B0B7EE) & 1) != 0) {
                x20 = &slot("Trade" /* string literal */);
                goto L_2086984;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Trade" /* string literal */);
            *(0x3B0B7EE) = 1;
            x20 = &slot("Trade" /* string literal */);
            L_2086984:
            return MEM64(x20);
        }

        // RVA: 0x2086994 Offset: 0x2086994
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x2081C44 Offset: 0x2081C44
        public void .ctor()
        {
            MEM32(this + 0x24) = 0x3f000000;
            MEM32(this + 0x2C) = 0x43340000;
            this.MinBuyQuantity = 1;
            MEM8(this + 0x18) = 1;
            MEM8(this + 0x20) = 1;
            MEM8(this + 0x28) = 1;
            MEM8(this + 0x34) = 1;
            MEM32(this + 0x38) = 1;
            MEM32(this + 0x48) = -1;
            MEM32(this + 0x50) = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
