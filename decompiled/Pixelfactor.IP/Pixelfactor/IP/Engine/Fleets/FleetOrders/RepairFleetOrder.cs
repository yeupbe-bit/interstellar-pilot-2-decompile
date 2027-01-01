// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1833
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class RepairFleetOrder : FleetOrder
    {
        // ---- Fields ----
        public InsufficientCreditsMode InsufficientCreditsMode; // 0x54

        // ---- Methods ----

        // RVA: 0x2085BA8 Offset: 0x2085BA8
        public override string GetDescription()
        {
            if ((*(0x3B0B7DF) & 1) != 0) {
                x20 = &slot("Repair" /* string literal */);
                goto L_2085BD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Repair" /* string literal */);
            *(0x3B0B7DF) = 1;
            x20 = &slot("Repair" /* string literal */);
            L_2085BD8:
            return MEM64(x20);
        }

        // RVA: 0x2085BE8 Offset: 0x2085BE8
        public override FleetOrderType get_OrderType()
        {
            return 0x18;
        }

        // RVA: 0x2085BF0 Offset: 0x2085BF0
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7E0) & 1) != 0) {
                x19 = this;
                goto L_2085C1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveRepairFleetOrder>()));
            *(0x3B0B7E0) = 1;
            L_2085C1C:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2085C60;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2085C60;
            }
            MEM64(t2 + 0x58) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x58), this);
            return t2;
            L_2085C60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2085C64 Offset: 0x2085C64
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x2085C6C Offset: 0x2085C6C
        public override bool get_CanSpendCredits()
        {
            return 1;
        }

        // RVA: 0x2083BC8 Offset: 0x2083BC8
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
