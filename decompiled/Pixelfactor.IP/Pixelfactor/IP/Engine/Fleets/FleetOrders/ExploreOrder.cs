// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1813
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class ExploreOrder : FleetOrder
    {
        // ---- Methods ----

        // RVA: 0x2082B28 Offset: 0x2082B28
        public override FleetOrderType get_OrderType()
        {
            return 0x17;
        }

        // RVA: 0x2082B30 Offset: 0x2082B30
        public override string GetDescription()
        {
            if ((*(0x3B0B7A9) & 1) != 0) {
                x20 = &slot("Explore" /* string literal */);
                goto L_2082B60;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Explore" /* string literal */);
            *(0x3B0B7A9) = 1;
            x20 = &slot("Explore" /* string literal */);
            L_2082B60:
            return MEM64(x20);
        }

        // RVA: 0x2082B70 Offset: 0x2082B70
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7AA) & 1) != 0) {
                x19 = this;
                goto L_2082B9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveExploreOrder>()));
            *(0x3B0B7AA) = 1;
            L_2082B9C:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2082BE0;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2082BE0;
            }
            MEM64(t2 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x50), this);
            return t2;
            L_2082BE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2082BE4 Offset: 0x2082BE4
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x2082BEC Offset: 0x2082BEC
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
