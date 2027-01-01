// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1831
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class RearmOrder : FleetOrder
    {
        // ---- Fields ----
        public InsufficientCreditsMode InsufficientCreditsMode; // 0x54
        public float EquipmentUsage; // 0x58

        // ---- Methods ----

        // RVA: 0x2085A24 Offset: 0x2085A24
        public override string GetDescription()
        {
            if ((*(0x3B0B7DC) & 1) != 0) {
                x20 = &slot("Rearm" /* string literal */);
                goto L_2085A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Rearm" /* string literal */);
            *(0x3B0B7DC) = 1;
            x20 = &slot("Rearm" /* string literal */);
            L_2085A54:
            return MEM64(x20);
        }

        // RVA: 0x2085A64 Offset: 0x2085A64
        public override FleetOrderType get_OrderType()
        {
            return 0x1f;
        }

        // RVA: 0x2085A6C Offset: 0x2085A6C
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7DD) & 1) != 0) {
                x19 = this;
                goto L_2085A98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveRearmOrder>()));
            *(0x3B0B7DD) = 1;
            L_2085A98:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2085ADC;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2085ADC;
            }
            MEM64(t2 + 0x58) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x58), this);
            return t2;
            L_2085ADC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2085AE0 Offset: 0x2085AE0
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x2085AE8 Offset: 0x2085AE8
        public override bool get_CanSpendCredits()
        {
            return 1;
        }

        // RVA: 0x2083A78 Offset: 0x2083A78
        public void .ctor()
        {
            this.EquipmentUsage = 0x3f000000;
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
