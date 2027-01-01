// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1820
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class ManualTradeOrder : TradeOrder
    {
        // ---- Fields ----
        public AITradeRoute CustomTradeRoute; // 0x60

        // ---- Methods ----

        // RVA: 0x2083E74 Offset: 0x2083E74
        public override FleetOrderType get_OrderType()
        {
            return 11;
        }

        // RVA: 0x2083E7C Offset: 0x2083E7C
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7BF) & 1) != 0) {
                x19 = this;
                goto L_2083EA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveManualTradeOrder>()));
            *(0x3B0B7BF) = 1;
            L_2083EA8:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2083EFC;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2083EFC;
            }
            MEM64(t2 + 0x70) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x70), this);
            MEM64(t2 + 0x60) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x60), this);
            return t2;
            L_2083EFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2083F00 Offset: 0x2083F00
        public override string GetDescription()
        {
            if ((*(0x3B0B7C0) & 1) != 0) {
                x20 = &slot("Manual trade" /* string literal */);
                goto L_2083F30;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Manual trade" /* string literal */);
            *(0x3B0B7C0) = 1;
            x20 = &slot("Manual trade" /* string literal */);
            L_2083F30:
            return MEM64(x20);
        }

        // RVA: 0x2083F40 Offset: 0x2083F40
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x2083F48 Offset: 0x2083F48
        public void .ctor()
        {
            MEM32(this + 0x24) = 0x3f000000;
            MEM32(this + 0x2C) = 0x43340000;
            MEM32(this + 0x58) = 1;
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
