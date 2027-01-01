// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1840
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class UndockOrder : FleetOrder
    {
        // ---- Methods ----

        // RVA: 0x208699C Offset: 0x208699C
        public override FleetOrderType get_OrderType()
        {
            return 0x1c;
        }

        // RVA: 0x20869A4 Offset: 0x20869A4
        public override string GetDescription()
        {
            if ((*(0x3B0B7EF) & 1) != 0) {
                x20 = &slot("Undock" /* string literal */);
                goto L_20869D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Undock" /* string literal */);
            *(0x3B0B7EF) = 1;
            x20 = &slot("Undock" /* string literal */);
            L_20869D4:
            return MEM64(x20);
        }

        // RVA: 0x20869E4 Offset: 0x20869E4
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7F0) & 1) != 0) {
                x19 = this;
                goto L_2086A10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveUndockOrder>()));
            *(0x3B0B7F0) = 1;
            L_2086A10:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2086A38;
            }
            return UnityEngine.GameObject.AddComponent<object>(t1); // tail call
            L_2086A38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2086A3C Offset: 0x2086A3C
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
