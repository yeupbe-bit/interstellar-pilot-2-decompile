// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1801
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class AttackFleetOrder : FleetOrder
    {
        // ---- Fields ----
        public float AttackPriority; // 0x54
        public Fleet Target; // 0x58

        // ---- Methods ----

        // RVA: 0x2081580 Offset: 0x2081580
        public override FleetOrderType get_OrderType()
        {
            return 9;
        }

        // RVA: 0x2081588 Offset: 0x2081588
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B78F) & 1) != 0) {
                x19 = this;
                goto L_20815B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveAttackFleetOrder>()));
            *(0x3B0B78F) = 1;
            L_20815B4:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_20815F8;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_20815F8;
            }
            MEM64(t2 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x50), this);
            return t2;
            L_20815F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20815FC Offset: 0x20815FC
        public override string GetDescription()
        {
            if ((*(0x3B0B790) & 1) != 0) {
                x20 = &slot("Attack fleet" /* string literal */);
                goto L_208162C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Attack fleet" /* string literal */);
            *(0x3B0B790) = 1;
            x20 = &slot("Attack fleet" /* string literal */);
            L_208162C:
            return MEM64(x20);
        }

        // RVA: 0x208163C Offset: 0x208163C
        public override bool get_IsOffensive()
        {
            return 1;
        }

        // RVA: 0x2081644 Offset: 0x2081644
        public void .ctor()
        {
            MEM32(this + 0x24) = 0x3f000000;
            MEM8(this + 0x18) = 1;
            MEM8(this + 0x20) = 1;
            MEM8(this + 0x28) = 1;
            MEM8(this + 0x34) = 1;
            MEM32(this + 0x38) = 1;
            MEM32(this + 0x2C) = 0x43340000;
            MEM32(this + 0x48) = -1;
            MEM64(this + 0x50) = -0xffff0000bf00;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
