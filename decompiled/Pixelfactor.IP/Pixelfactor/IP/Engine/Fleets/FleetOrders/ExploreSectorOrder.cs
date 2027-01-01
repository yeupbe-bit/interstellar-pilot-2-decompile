// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1814
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class ExploreSectorOrder : FleetOrder
    {
        // ---- Fields ----
        public Sector Sector; // 0x58
        public float ExploreDepth; // 0x60

        // ---- Methods ----

        // RVA: 0x2082C28 Offset: 0x2082C28
        public override FleetOrderType get_OrderType()
        {
            return 0x1b;
        }

        // RVA: 0x2082C30 Offset: 0x2082C30
        public override string GetDescription()
        {
            if ((*(0x3B0B7AB) & 1) != 0) {
                x19 = this;
                goto L_2082C68;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Explore " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Explore" /* string literal */);
            *(0x3B0B7AB) = 1;
            L_2082C68:
            if (this.Sector == 0) goto L_2082C94;
            if (MEM64(this.Sector + 0xB0) == 0) goto L_2082C94;
            return System.String.Concat("Explore " /* string literal */, MEM64(this.Sector + 0xB0)); // tail call
            L_2082C94:
            return "Explore" /* string literal */;
        }

        // RVA: 0x2082CAC Offset: 0x2082CAC
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7AC) & 1) != 0) {
                x19 = this;
                goto L_2082CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveExploreSectorOrder>()));
            *(0x3B0B7AC) = 1;
            L_2082CD8:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2082D1C;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2082D1C;
            }
            MEM64(t2 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x50), this);
            return t2;
            L_2082D1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2082D20 Offset: 0x2082D20
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x2082D28 Offset: 0x2082D28
        public void .ctor()
        {
            this.ExploreDepth = 0x3e000000;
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
