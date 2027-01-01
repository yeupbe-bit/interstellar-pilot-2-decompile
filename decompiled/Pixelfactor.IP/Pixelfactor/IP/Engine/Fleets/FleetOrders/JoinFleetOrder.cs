// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1816
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class JoinFleetOrder : FleetOrder
    {
        // ---- Fields ----
        public float ArrivalThreshold; // 0x54
        public Fleet TargetFleet; // 0x58

        // ---- Methods ----

        // RVA: 0x20834D0 Offset: 0x20834D0
        public override FleetOrderType get_OrderType()
        {
            return 0x10;
        }

        // RVA: 0x20834D8 Offset: 0x20834D8
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7B5) & 1) != 0) {
                x19 = this;
                goto L_2083504;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveJoinFleetOrder>()));
            *(0x3B0B7B5) = 1;
            L_2083504:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2083548;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2083548;
            }
            MEM64(t2 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x50), this);
            return t2;
            L_2083548:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208354C Offset: 0x208354C
        public override string GetDescription()
        {
            if ((*(0x3B0B7B6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20835A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Merge with " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Merge with fleet" /* string literal */);
            *(0x3B0B7B6) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20835A4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.TargetFleet;
                goto L_20835B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.TargetFleet;
            L_20835B8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2083658;
            if (this.TargetFleet == 0) {
                x0 = t1;
                goto L_2083684;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.TargetFleet + 0x20);
                goto L_20835E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.TargetFleet + 0x20);
            L_20835E8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if (this.TargetFleet == 0) {
                x0 = t2;
                goto L_2083684;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.GetFriendlyName(this.TargetFleet, 1);
            if ((t2 & 1) == 0) {
                x21 = &slot("Merge with " /* string literal */);
                goto L_2083670;
            }
            if (this.TargetFleet == 0) {
                x0 = t3;
                x1 = t3;
                goto L_2083684;
            }
            if (MEM64(this.TargetFleet + 0x20) == 0) {
                x0 = t3;
                x1 = t3;
                goto L_2083684;
            }
            return System.String.Concat("Merge with " /* string literal */, t3, " in " /* string literal */, MEM64(MEM64(this.TargetFleet + 0x20) + 0xB0)); // tail call
            L_2083658:
            return "Merge with fleet" /* string literal */;
            L_2083670:
            return System.String.Concat(MEM64(x21), t3); // tail call
            L_2083684:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2083688 Offset: 0x2083688
        protected override bool CanBeStackedOnInternal()
        {
            return 0;
        }

        // RVA: 0x2083690 Offset: 0x2083690
        public override string Validate(Fleet fleet)
        {
            if ((*(0x3B0B7B7) & 1) != 0) {
                x1 = fleet;
                x19 = this;
                x20 = fleet;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20836E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Target fleet belongs to a different faction {0} than this faction" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Target fleet is the same as this fleet" /* string literal */);
            *(0x3B0B7B7) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20836E4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.TargetFleet;
                goto L_20836F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.TargetFleet;
            L_20836F8:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2083744;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.TargetFleet;
                goto L_2083720;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.TargetFleet;
            L_2083720:
            t2 = UnityEngine.Object.op_Equality(x21, fleet);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2083744;
            }
            x0 = "Target fleet is the same as this fleet" /* string literal */;
            goto L_20837B0;
            L_2083744:
            if (this.TargetFleet == 0) goto L_20837C0;
            if (fleet == 0) goto L_20837C0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(fleet + 0x148);
                x21 = MEM64(this.TargetFleet + 0x148);
                goto L_2083768;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(fleet + 0x148);
            x21 = MEM64(this.TargetFleet + 0x148);
            L_2083768:
            t3 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t3 & 1) == 0) {
                x0 = 0;
                goto L_20837B0;
            }
            if (this.TargetFleet == 0) {
                x0 = 0;
                goto L_20837C0;
            }
            return System.String.Format("Target fleet belongs to a different faction {0} than this faction" /* string literal */, MEM64(this.TargetFleet + 0x148)); // tail call
            L_20837B0:
            return x0;
            L_20837C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20837C4 Offset: 0x20837C4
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
            MEM64(this + 0x50) = -0xffff0000bc6a;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
