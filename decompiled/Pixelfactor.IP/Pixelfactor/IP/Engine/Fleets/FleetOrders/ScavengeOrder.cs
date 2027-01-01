// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1835
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class ScavengeOrder : FleetOrder
    {
        // ---- Fields ----
        public CollectCargoOwnerMode CollectOwnerMode; // 0x54
        public float FullCargoThreshold; // 0x58
        public Sector TargetSector; // 0x60

        // ---- Methods ----

        // RVA: 0x2085D74 Offset: 0x2085D74
        public override FleetOrderType get_OrderType()
        {
            return 6;
        }

        // RVA: 0x2085D7C Offset: 0x2085D7C
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7E3) & 1) != 0) {
                x19 = this;
                goto L_2085DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveScavengeOrder>()));
            *(0x3B0B7E3) = 1;
            L_2085DA8:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2085DEC;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2085DEC;
            }
            MEM64(t2 + 0x60) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x60), this);
            return t2;
            L_2085DEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2085DF0 Offset: 0x2085DF0
        public override string GetDescription()
        {
            if ((*(0x3B0B7E4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2085E3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Collect cargo in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Collect Cargo" /* string literal */);
            *(0x3B0B7E4) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2085E3C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetSector;
                goto L_2085E50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetSector;
            L_2085E50:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2085E8C;
            if (this.TargetSector == 0) {
                x0 = t1;
                goto L_2085EA4;
            }
            return System.String.Concat("Collect cargo in " /* string literal */, MEM64(this.TargetSector + 0xB0)); // tail call
            L_2085E8C:
            return "Collect Cargo" /* string literal */;
            L_2085EA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2085EA8 Offset: 0x2085EA8
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x2085EB0 Offset: 0x2085EB0
        public void .ctor()
        {
            this.FullCargoThreshold = 0x3f66;
            MEM32(this + 0x24) = 0x3f000000;
            MEM32(this + 0x2C) = 0x43340000;
            MEM8(this + 0x18) = 1;
            MEM8(this + 0x20) = 1;
            MEM8(this + 0x28) = 1;
            MEM8(this + 0x34) = 1;
            MEM32(this + 0x38) = 1;
            MEM32(this + 0x48) = -1;
            MEM64(this + 0x50) = *(0x2B421C0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
