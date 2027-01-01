// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1841
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class WaitForAutoRepairOrder : FleetOrder
    {
        // ---- Fields ----
        public float HullConditionThreshold; // 0x54
        public float ShieldConditionThreshold; // 0x58
        public float ComponentsConditionThreshold; // 0x5C

        // ---- Methods ----

        // RVA: 0x2086A78 Offset: 0x2086A78
        public override FleetOrderType get_OrderType()
        {
            return 0x1e;
        }

        // RVA: 0x2086A80 Offset: 0x2086A80
        public override string GetDescription()
        {
            if ((*(0x3B0B7F1) & 1) != 0) {
                x20 = &slot("Wait until repaired" /* string literal */);
                goto L_2086AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Wait until repaired" /* string literal */);
            *(0x3B0B7F1) = 1;
            x20 = &slot("Wait until repaired" /* string literal */);
            L_2086AB0:
            return MEM64(x20);
        }

        // RVA: 0x2086AC0 Offset: 0x2086AC0
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7F2) & 1) != 0) {
                x19 = this;
                goto L_2086AEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveWaitForAutoRepairOrder>()));
            *(0x3B0B7F2) = 1;
            L_2086AEC:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2086B30;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2086B30;
            }
            MEM64(t2 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x50), this);
            return t2;
            L_2086B30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2086B34 Offset: 0x2086B34
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x2086B3C Offset: 0x2086B3C
        public void .ctor()
        {
            this.ComponentsConditionThreshold = 0x3f73;
            MEM32(this + 0x24) = 0x3f000000;
            MEM32(this + 0x2C) = 0x43340000;
            MEM8(this + 0x18) = 1;
            MEM8(this + 0x20) = 1;
            MEM8(this + 0x28) = 1;
            MEM8(this + 0x34) = 1;
            MEM32(this + 0x38) = 1;
            MEM32(this + 0x48) = -1;
            this.HullConditionThreshold = f0;
            MEM32(this + 0x50) = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
