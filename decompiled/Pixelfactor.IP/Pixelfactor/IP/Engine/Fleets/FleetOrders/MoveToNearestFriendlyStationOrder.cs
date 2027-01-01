// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1822
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class MoveToNearestFriendlyStationOrder : FleetOrder
    {
        // ---- Fields ----
        public bool CompleteOnReachTarget; // 0x54

        // ---- Methods ----

        // RVA: 0x20842EC Offset: 0x20842EC
        public override FleetOrderType get_OrderType()
        {
            return 0x19;
        }

        // RVA: 0x20842F4 Offset: 0x20842F4
        public override string GetDescription()
        {
            if ((*(0x3B0B7C5) & 1) != 0) {
                x20 = &slot("Move" /* string literal */);
                goto L_2084324;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Move" /* string literal */);
            *(0x3B0B7C5) = 1;
            x20 = &slot("Move" /* string literal */);
            L_2084324:
            return MEM64(x20);
        }

        // RVA: 0x2084334 Offset: 0x2084334
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7C6) & 1) != 0) {
                x19 = this;
                goto L_2084360;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveMoveToNearestFriendlyStationOrder>()));
            *(0x3B0B7C6) = 1;
            L_2084360:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_20843A4;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_20843A4;
            }
            MEM64(t2 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x50), this);
            return t2;
            L_20843A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20843A8 Offset: 0x20843A8
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x20843B0 Offset: 0x20843B0
        public void .ctor()
        {
            MEM32(this + 0x24) = 0x3f000000;
            MEM32(this + 0x2C) = 0x43340000;
            this.CompleteOnReachTarget = 1;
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
