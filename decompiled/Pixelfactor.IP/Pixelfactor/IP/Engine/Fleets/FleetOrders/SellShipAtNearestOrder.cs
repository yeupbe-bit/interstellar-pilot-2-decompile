// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1837
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class SellShipAtNearestOrder : FleetOrder
    {
        // ---- Methods ----

        // RVA: 0x2086110 Offset: 0x2086110
        public override FleetOrderType get_OrderType()
        {
            return 0x24;
        }

        // RVA: 0x2086118 Offset: 0x2086118
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7E8) & 1) != 0) {
                x19 = this;
                goto L_2086144;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveSellShipAtNearestOrder>()));
            *(0x3B0B7E8) = 1;
            L_2086144:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2086188;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2086188;
            }
            MEM64(t2 + 0x60) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x60), this);
            return t2;
            L_2086188:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208618C Offset: 0x208618C
        protected override bool CanBeStackedOnInternal()
        {
            return 0;
        }

        // RVA: 0x2086194 Offset: 0x2086194
        public override bool get_CanSpendCredits()
        {
            return 0;
        }

        // RVA: 0x208619C Offset: 0x208619C
        public override string GetDescription()
        {
            if ((*(0x3B0B7E9) & 1) != 0) {
                x20 = &slot("Sell ship" /* string literal */);
                goto L_20861CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Sell ship" /* string literal */);
            *(0x3B0B7E9) = 1;
            x20 = &slot("Sell ship" /* string literal */);
            L_20861CC:
            return MEM64(x20);
        }

        // RVA: 0x20861DC Offset: 0x20861DC
        public override bool IsRepeatable()
        {
            return 0;
        }

        // RVA: 0x20861E4 Offset: 0x20861E4
        public void .ctor()
        {
            MEM32(this + 0x24) = 0x3f000000;
            MEM32(this + 0x2C) = 0x43340000;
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
