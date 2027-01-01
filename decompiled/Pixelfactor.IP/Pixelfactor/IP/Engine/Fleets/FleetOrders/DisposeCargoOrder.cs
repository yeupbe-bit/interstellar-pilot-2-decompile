// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1810
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class DisposeCargoOrder : FleetOrder
    {
        // ---- Methods ----

        // RVA: 0x2082508 Offset: 0x2082508
        public override FleetOrderType get_OrderType()
        {
            return 0x11;
        }

        // RVA: 0x2082510 Offset: 0x2082510
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7A2) & 1) != 0) {
                x19 = this;
                goto L_208253C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveDisposeCargoOrder>()));
            *(0x3B0B7A2) = 1;
            L_208253C:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2082580;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2082580;
            }
            MEM64(t2 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x50), this);
            return t2;
            L_2082580:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2082584 Offset: 0x2082584
        public override string GetDescription()
        {
            if ((*(0x3B0B7A3) & 1) != 0) {
                x20 = &slot("Dispose cargo" /* string literal */);
                goto L_20825B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Dispose cargo" /* string literal */);
            *(0x3B0B7A3) = 1;
            x20 = &slot("Dispose cargo" /* string literal */);
            L_20825B4:
            return MEM64(x20);
        }

        // RVA: 0x20825C4 Offset: 0x20825C4
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x20825CC Offset: 0x20825CC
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
