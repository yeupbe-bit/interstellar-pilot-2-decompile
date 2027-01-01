// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1803
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class AutonomousBountyHunterOrder : FleetOrder
    {
        // ---- Methods ----

        // RVA: 0x208190C Offset: 0x208190C
        public override FleetOrderType get_OrderType()
        {
            return 0x15;
        }

        // RVA: 0x2081914 Offset: 0x2081914
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B794) & 1) != 0) {
                x19 = this;
                goto L_2081940;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveBountyHunterOrder>()));
            *(0x3B0B794) = 1;
            L_2081940:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2081984;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2081984;
            }
            MEM64(t2 + 0x68) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x68), this);
            return t2;
            L_2081984:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2081988 Offset: 0x2081988
        protected override bool CanBeStackedOnInternal()
        {
            return 0;
        }

        // RVA: 0x2081990 Offset: 0x2081990
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x2081998 Offset: 0x2081998
        public override float get_AIDefaultMaxDuration()
        {
            return this;
        }

        // RVA: 0x20819A4 Offset: 0x20819A4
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
