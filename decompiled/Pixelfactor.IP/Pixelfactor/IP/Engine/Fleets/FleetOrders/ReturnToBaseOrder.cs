// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1834
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class ReturnToBaseOrder : FleetOrder
    {
        // ---- Methods ----

        // RVA: 0x2085C74 Offset: 0x2085C74
        public override FleetOrderType get_OrderType()
        {
            return 5;
        }

        // RVA: 0x2085C7C Offset: 0x2085C7C
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7E1) & 1) != 0) {
                x19 = this;
                goto L_2085CA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveReturnToBaseOrder>()));
            *(0x3B0B7E1) = 1;
            L_2085CA8:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2085CEC;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2085CEC;
            }
            MEM64(t2 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x50), this);
            return t2;
            L_2085CEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2085CF0 Offset: 0x2085CF0
        public override string GetDescription()
        {
            if ((*(0x3B0B7E2) & 1) != 0) {
                x20 = &slot("Return to base" /* string literal */);
                goto L_2085D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Return to base" /* string literal */);
            *(0x3B0B7E2) = 1;
            x20 = &slot("Return to base" /* string literal */);
            L_2085D20:
            return MEM64(x20);
        }

        // RVA: 0x2085D30 Offset: 0x2085D30
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x2085D38 Offset: 0x2085D38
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
