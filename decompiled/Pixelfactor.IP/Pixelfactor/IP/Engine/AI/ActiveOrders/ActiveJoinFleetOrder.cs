// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1889
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveJoinFleetOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public JoinFleetOrder JoinFleetOrder; // 0x50

        // ---- Methods ----

        // RVA: 0x2097414 Offset: 0x2097414
        public override bool get_IsValid()
        {
            if ((*(0x3B0B897) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2097440;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B897) = 1;
            L_2097440:
            if (this.JoinFleetOrder == 0) goto L_20974F0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.JoinFleetOrder + 0x58);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2097464;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.JoinFleetOrder + 0x58);
            x21 = &slot(typeof(UnityEngine.Object));
            L_2097464:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20974E0;
            if (this.JoinFleetOrder == 0) {
                x0 = t1;
                goto L_20974F0;
            }
            if (MEM64(this.JoinFleetOrder + 0x58) == 0) {
                x0 = MEM64(this.JoinFleetOrder + 0x58);
                goto L_20974F0;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.JoinFleetOrder + 0x58)) + 0x1C8))(MEM64(this.JoinFleetOrder + 0x58), MEM64(MEM64(MEM64(this.JoinFleetOrder + 0x58)) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_20974E0;
            if (this.JoinFleetOrder == 0) {
                x0 = t2;
                goto L_20974F0;
            }
            if (MEM64(this.JoinFleetOrder + 0x58) == 0) {
                x0 = t2;
                goto L_20974F0;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                goto L_20974F0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(this.JoinFleetOrder + 0x58) + 0x148);
                x20 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_20974C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(this.JoinFleetOrder + 0x58) + 0x148);
            x20 = MEM64(MEM64(this + 0x38) + 0x148);
            L_20974C8:
            return UnityEngine.Object.op_Equality(x19, x20); // tail call
            L_20974E0:
            return 0;
            L_20974F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20974F4 Offset: 0x20974F4
        protected override void onFleetReachedTarget()
        {
            if ((*(0x3B0B898) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2097564;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveProtectOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Fleet has been merged into ours" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" has joined our fleet" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Protected unit " /* string literal */);
            *(0x3B0B898) = 1;
            L_2097564:
            if (this.JoinFleetOrder == 0) goto L_20977D8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.JoinFleetOrder + 0x58);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2097588;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.JoinFleetOrder + 0x58);
            x23 = &slot(typeof(UnityEngine.Object));
            L_2097588:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2097764;
            if (this.JoinFleetOrder == 0) {
                x0 = t1;
                goto L_20977D8;
            }
            if (MEM64(this.JoinFleetOrder + 0x58) == 0) {
                x0 = t1;
                goto L_20977D8;
            }
            if (MEM64(MEM64(this.JoinFleetOrder + 0x58) + 0x110) == 0) goto L_2097764;
            if (MEM8(MEM64(MEM64(MEM64(this.JoinFleetOrder + 0x58) + 0x110)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveProtectOrder) + 0x12C)) goto L_2097764;
            if (MEM64((MEM64(MEM64(MEM64(MEM64(this.JoinFleetOrder + 0x58) + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveProtectOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveProtectOrder)) goto L_2097764;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.JoinFleetOrder + 0x58) + 0x110);
                x21 = MEM64(MEM64(MEM64(this.JoinFleetOrder + 0x58) + 0x110) + 0x58);
                goto L_20975FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(this.JoinFleetOrder + 0x58) + 0x110);
            x21 = MEM64(MEM64(MEM64(this.JoinFleetOrder + 0x58) + 0x110) + 0x58);
            L_20975FC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2097764;
            if (MEM64(x20 + 0x58) == 0) {
                x0 = t2;
                goto L_20977D8;
            }
            if (MEM64(MEM64(x20 + 0x58) + 0x70) == 0) goto L_2097764;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x20 + 0x58) + 0x70) + 0x38);
                x22 = MEM64(this + 0x38);
                goto L_2097638;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(MEM64(x20 + 0x58) + 0x70) + 0x38);
            x22 = MEM64(this + 0x38);
            L_2097638:
            t3 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_209765C;
            }
            x1 = "Fleet has been merged into ours" /* string literal */;
            goto L_209775C;
            L_209765C:
            if (MEM64(x20 + 0x58) == 0) goto L_20977D8;
            if (MEM64(MEM64(x20 + 0x58) + 0x70) == 0) goto L_20977D8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x20 + 0x58) + 0x70) + 0x40);
                goto L_2097680;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(MEM64(x20 + 0x58) + 0x70) + 0x40);
            L_2097680:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_2097764;
            if (MEM64(x20 + 0x58) == 0) {
                x0 = t4;
                goto L_20977D8;
            }
            if (MEM64(MEM64(x20 + 0x58) + 0x70) == 0) {
                x0 = t4;
                goto L_20977D8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x20 + 0x58) + 0x70) + 0x40);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20976C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = MEM64(MEM64(MEM64(x20 + 0x58) + 0x70) + 0x40);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20976C0:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(this + 0x38);
                x22 = t5;
                goto L_20976E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(this + 0x38);
            x22 = t5;
            L_20976E8:
            t6 = UnityEngine.Object.op_Equality(x22, x21);
            if ((t6 & 1) == 0) goto L_2097764;
            if (MEM64(x20 + 0x58) == 0) {
                x0 = t6;
                goto L_20977D8;
            }
            if (MEM64(MEM64(x20 + 0x58) + 0x70) == 0) {
                x0 = t6;
                goto L_20977D8;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x20 + 0x58) + 0x70) + 0x40);
                x22 = &slot(" has joined our fleet" /* string literal */);
                x23 = &slot("Protected unit " /* string literal */);
                goto L_2097730;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(MEM64(x20 + 0x58) + 0x70) + 0x40);
            x22 = &slot(" has joined our fleet" /* string literal */);
            x23 = &slot("Protected unit " /* string literal */);
            L_2097730:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x21, 0);
            t8 = System.String.Concat(MEM64(x23), t7, MEM64(x22));
            x1 = t8;
            L_209775C:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(x20, x1);
            L_2097764:
            t9 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, MEM64(MEM64(this) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t9 & 1) == 0) goto L_20977BC;
            if (this.JoinFleetOrder == 0) {
                x0 = t9;
                goto L_20977D8;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_20977D8;
            }
            Pixelfactor.IP.Engine.Fleet.SetPilotsFleet(MEM64(this + 0x38), MEM64(this.JoinFleetOrder + 0x58));
            goto MEM64(MEM64(this) + 0x258); // indirect jump / switch
            L_20977BC:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, 0); // tail call
            return;
            L_20977D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20977DC Offset: 0x20977DC
        protected override void resetTargetPosition()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, MEM64(MEM64(this) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_209783C;
            if (this.JoinFleetOrder == 0) {
                x0 = t1;
                goto L_2097844;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2097844;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToFleet(MEM64(this + 0x38), this, MEM64(this.JoinFleetOrder + 0x58));
            if (this.JoinFleetOrder == 0) goto L_2097844;
            if (MEM32(this.JoinFleetOrder + 0x54) <= 0) goto L_209783C;
            if (MEM64(this + 0x38) == 0) goto L_2097844;
            if (MEM64(MEM64(this + 0x38) + 0x190) == 0) goto L_2097844;
            MEM32(MEM64(MEM64(this + 0x38) + 0x190) + 0x18) = MEM32(this.JoinFleetOrder + 0x54);
            L_209783C:
            return;
            L_2097844:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2097848 Offset: 0x2097848
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
