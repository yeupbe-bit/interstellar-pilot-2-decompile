// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1806
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class AutonomousTransportPassengersOrder : FleetOrder
    {
        // ---- Methods ----

        // RVA: 0x2081C84 Offset: 0x2081C84
        public override FleetOrderType get_OrderType()
        {
            return 0x13;
        }

        // RVA: 0x2081C8C Offset: 0x2081C8C
        public override string GetDescription()
        {
            if ((*(0x3B0B799) & 1) != 0) {
                x20 = &slot("Transport Passengers" /* string literal */);
                goto L_2081CBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Transport Passengers" /* string literal */);
            *(0x3B0B799) = 1;
            x20 = &slot("Transport Passengers" /* string literal */);
            L_2081CBC:
            return MEM64(x20);
        }

        // RVA: 0x2081CCC Offset: 0x2081CCC
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B79A) & 1) != 0) {
                x19 = this;
                goto L_2081CF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveTransportPassengersOrder>()));
            *(0x3B0B79A) = 1;
            L_2081CF8:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2081D3C;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2081D3C;
            }
            MEM64(t2 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x50), this);
            return t2;
            L_2081D3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2081D40 Offset: 0x2081D40
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x2081D48 Offset: 0x2081D48
        public override float get_AIDefaultMaxDuration()
        {
            return this;
        }

        // RVA: 0x2081D50 Offset: 0x2081D50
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
