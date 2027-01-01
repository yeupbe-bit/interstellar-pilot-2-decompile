// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1808
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class ClaimUnitOrder : FleetOrder
    {
        // ---- Fields ----
        public Unit TargetUnit; // 0x58

        // ---- Methods ----

        // RVA: 0x2081FF4 Offset: 0x2081FF4
        public override string GetDescription()
        {
            if ((*(0x3B0B79D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_208204C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Claim unit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Claim " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            *(0x3B0B79D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_208204C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.TargetUnit;
                goto L_2082060;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.TargetUnit;
            L_2082060:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2082100;
            if (this.TargetUnit == 0) {
                x0 = t1;
                goto L_208212C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.TargetUnit + 0x20);
                goto L_2082090;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.TargetUnit + 0x20);
            L_2082090:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if (this.TargetUnit == 0) {
                x0 = t2;
                goto L_208212C;
            }
            t3 = Pixelfactor.IP.Engine.Unit.GetClassAndSeriesName(this.TargetUnit, 0);
            if ((t2 & 1) == 0) {
                x21 = &slot("Claim " /* string literal */);
                goto L_2082118;
            }
            if (this.TargetUnit == 0) {
                x0 = t3;
                x1 = t3;
                goto L_208212C;
            }
            if (MEM64(this.TargetUnit + 0x20) == 0) {
                x0 = t3;
                x1 = t3;
                goto L_208212C;
            }
            return System.String.Concat("Claim " /* string literal */, t3, " in " /* string literal */, MEM64(MEM64(this.TargetUnit + 0x20) + 0xB0)); // tail call
            L_2082100:
            return "Claim unit" /* string literal */;
            L_2082118:
            return System.String.Concat(MEM64(x21), t3); // tail call
            L_208212C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2082130 Offset: 0x2082130
        public override FleetOrderType get_OrderType()
        {
            return 0x23;
        }

        // RVA: 0x2082138 Offset: 0x2082138
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B79E) & 1) != 0) {
                x19 = this;
                goto L_2082164;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveClaimUnitOrder>()));
            *(0x3B0B79E) = 1;
            L_2082164:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_20821A8;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_20821A8;
            }
            MEM64(t2 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x50), this);
            return t2;
            L_20821A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20821AC Offset: 0x20821AC
        public override bool IsRepeatable()
        {
            return 0;
        }

        // RVA: 0x20821B4 Offset: 0x20821B4
        public override bool get_CanSpendCredits()
        {
            return 0;
        }

        // RVA: 0x20821BC Offset: 0x20821BC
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
