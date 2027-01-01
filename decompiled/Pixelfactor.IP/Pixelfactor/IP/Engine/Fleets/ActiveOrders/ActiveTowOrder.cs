// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1860
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public class ActiveTowOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public TowOrder TowOrder; // 0x50
        private Unit tractorerUnit; // 0x58
        public const float DistanceThreshold = 200;
        private Nullable<bool> hadEngagedTractorBeam; // 0x60

        // ---- Methods ----

        // RVA: 0x208AB3C Offset: 0x208AB3C
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B81F) & 1) != 0) {
                x19 = this;
                goto L_208AB68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B81F) = 1;
            L_208AB68:
            t1 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveTowOrder.get_HasEngagedTractorBeam(this);
            if (this.TowOrder == 0) {
                x0 = t1;
                goto L_208ACB8;
            }
            if ((t1 & 1) == 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                x8 = this.TowOrder;
                goto L_208AC08;
            }
            if (MEM64(this.TowOrder + 0x60) == 0) {
                x0 = MEM64(this.TowOrder + 0x60);
                goto L_208ACB8;
            }
            t2 = Pixelfactor.IP.Engine.SectorTarget.IsValid(MEM64(this.TowOrder + 0x60));
            if ((t2 & 1) == 0) goto L_208AC68;
            if (this.TowOrder == 0) {
                x0 = t2;
                goto L_208ACB8;
            }
            if (MEM64(this.TowOrder + 0x60) == 0) {
                x0 = t2;
                goto L_208ACB8;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.TowOrder + 0x60) + 0x40);
                goto L_208ABBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this.TowOrder + 0x60) + 0x40);
            L_208ABBC:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if (this.TowOrder == 0) {
                x0 = t3;
                goto L_208ACB8;
            }
            if (MEM64(this.TowOrder + 0x60) == 0) {
                x0 = MEM64(this.TowOrder + 0x60);
                goto L_208ACB8;
            }
            if ((t3 & 1) == 0) {
                x0 = MEM64(this.TowOrder + 0x60);
                x20 = MEM64(this + 0x38);
                goto L_208AC74;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this.TowOrder + 0x60);
                goto L_208ACB8;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToUnit(MEM64(this + 0x38), this, MEM64(MEM64(this.TowOrder + 0x60) + 0x40)); // tail call
            return;
            L_208AC08:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(x8 + 0x58);
                goto L_208AC1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(x8 + 0x58);
            L_208AC1C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_208AC68;
            if (this.TowOrder == 0) {
                x0 = t4;
                goto L_208ACB8;
            }
            if (MEM64(this.TowOrder + 0x58) == 0) {
                x0 = MEM64(this.TowOrder + 0x58);
                goto L_208ACB8;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.TowOrder + 0x58)) + 0x1B8))(MEM64(this.TowOrder + 0x58), MEM64(MEM64(MEM64(this.TowOrder + 0x58)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x38) == 0) {
                x0 = t5;
                goto L_208ACB8;
            }
            goto L_208ACA8;
            L_208AC68:
            return;
            L_208AC74:
            t6 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(x0);
            if (this.TowOrder == 0) {
                x0 = t6;
                goto L_208ACB8;
            }
            if (MEM64(this.TowOrder + 0x60) == 0) {
                x0 = MEM64(this.TowOrder + 0x60);
                goto L_208ACB8;
            }
            t7 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSectorPosition(MEM64(this.TowOrder + 0x60));
            if (x20 == 0) {
                x0 = t7;
                goto L_208ACB8;
            }
            L_208ACA8:
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorPosition(x20, this, t6, 0); // tail call
            return;
            L_208ACB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208ADA8 Offset: 0x208ADA8
        protected override void onFleetReachedTarget()
        {
            if ((*(0x3B0B820) & 1) != 0) {
                x19 = this;
                goto L_208ADD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B820) = 1;
            L_208ADD4:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.onFleetReachedTarget(this);
            t1 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveTowOrder.InvalidateIfTargetUnitInvalid(this);
            if ((t1 & 1) != 0) goto L_208AE28;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = (this + 0x58);
                x20 = this.tractorerUnit;
                goto L_208AE08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = (this + 0x58);
            x20 = this.tractorerUnit;
            L_208AE08:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_208AE28;
            t3 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveTowOrder.IsTractorerValid(MEM64(x19));
            if ((t3 & 1) == 0) goto L_208AE34;
            L_208AE28:
            return;
            L_208AE34:
            MEM64(x19) = 0;
            IL2CPP_WRITE_BARRIER(x19, 0); // tail call
            return;
        }

        // RVA: 0x208AE4C Offset: 0x208AE4C
        private bool InvalidateIfTargetUnitInvalid()
        {
            if ((*(0x3B0B821) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_208AE84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("The target is no longer valid" /* string literal */);
            *(0x3B0B821) = 1;
            L_208AE84:
            if (this.TowOrder == 0) goto L_208AF14;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.TowOrder + 0x58);
                goto L_208AEA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.TowOrder + 0x58);
            L_208AEA8:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_208AEE4;
            if (this.TowOrder == 0) {
                x0 = t1;
                goto L_208AF14;
            }
            if (MEM64(this.TowOrder + 0x58) == 0) {
                x0 = MEM64(this.TowOrder + 0x58);
                goto L_208AF14;
            }
            if (MEM8(MEM64(this.TowOrder + 0x58) + 0x30) == 0) goto L_208AEE4;
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.TowOrder + 0x58)) + 0x178))(MEM64(this.TowOrder + 0x58), MEM64(MEM64(MEM64(this.TowOrder + 0x58)) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_208AF0C;
            L_208AEE4:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, "The target is no longer valid" /* string literal */);
            x0 = 1;
            L_208AF00:
            return x0;
            L_208AF0C:
            x0 = 0;
            goto L_208AF00;
            L_208AF14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208AFEC Offset: 0x208AFEC
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B822) & 1) != 0) {
                f8 = f0;
                x19 = this;
                goto L_208B078;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("The destination is no longer valid" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Target unit cannot be towed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("No ship capable of using tractor beam" /* string literal */);
            *(0x3B0B822) = 1;
            f8 = f0;
            L_208B078:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.tick(this, 0);
            t1 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveTowOrder.InvalidateIfTargetUnitInvalid(this);
            if ((t1 & 1) != 0) goto L_208B3F0;
            t2 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveTowOrder.get_HasEngagedTractorBeam(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x21 = (this + 0x58);
                x22 = this.tractorerUnit;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_208B0C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x21 = (this + 0x58);
            x22 = this.tractorerUnit;
            x24 = &slot(typeof(UnityEngine.Object));
            L_208B0C4:
            t3 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t3 & 1) == 0) goto L_208B124;
            t4 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveTowOrder.FindTractorer(MEM64(this + 0x38));
            this.tractorerUnit = t4;
            IL2CPP_WRITE_BARRIER(x21, t4);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = this.tractorerUnit;
                goto L_208B104;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = this.tractorerUnit;
            L_208B104:
            t5 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t5 & 1) == 0) goto L_208B39C;
            x8 = &slot("No ship capable of using tractor beam" /* string literal */);
            goto L_208B38C;
            L_208B124:
            t6 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveTowOrder.get_HasEngagedTractorBeam(this);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_208B288;
            }
            if (this.TowOrder == 0) {
                x0 = t6;
                goto L_208B444;
            }
            if (MEM64(this.TowOrder + 0x60) == 0) {
                x0 = MEM64(this.TowOrder + 0x60);
                goto L_208B444;
            }
            t7 = Pixelfactor.IP.Engine.SectorTarget.IsValid(MEM64(this.TowOrder + 0x60));
            if ((t7 & 1) == 0) goto L_208B384;
            if (this.TowOrder == 0) {
                x0 = t7;
                goto L_208B444;
            }
            if (MEM64(this.TowOrder + 0x58) == 0) {
                x0 = t7;
                goto L_208B444;
            }
            if (MEM64(this.TowOrder + 0x60) == 0) {
                x0 = MEM64(this.TowOrder + 0x60);
                goto L_208B444;
            }
            t8 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(MEM64(this.TowOrder + 0x60));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this.TowOrder + 0x58) + 0x20);
                x22 = t8;
                goto L_208B188;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(this.TowOrder + 0x58) + 0x20);
            x22 = t8;
            L_208B188:
            t9 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t9 & 1) == 0) goto L_208B39C;
            if (this.TowOrder == 0) {
                x0 = t9;
                goto L_208B444;
            }
            if (MEM64(this.TowOrder + 0x58) == 0) {
                x0 = MEM64(this.TowOrder + 0x58);
                goto L_208B444;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.TowOrder + 0x58)) + 0x1B8))(MEM64(this.TowOrder + 0x58), MEM64(MEM64(MEM64(this.TowOrder + 0x58)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.TowOrder == 0) {
                x0 = t10;
                goto L_208B444;
            }
            if (MEM64(this.TowOrder + 0x60) == 0) {
                x0 = MEM64(this.TowOrder + 0x60);
                goto L_208B444;
            }
            Pixelfactor.IP.Engine.SectorTarget.GetTargetSectorPosition(MEM64(this.TowOrder + 0x60));
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_208B208;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_208B208:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                goto L_208B22C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_208B22C:
            if (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) >= 0) goto L_208B39C;
            goto MEM64(MEM64(this) + 0x258); // indirect jump / switch
            L_208B288:
            if (MEM64(this + 0x38) == 0) goto L_208B444;
            if (this.TowOrder == 0) goto L_208B444;
            if (MEM64(this.TowOrder + 0x58) == 0) goto L_208B444;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(MEM64(this + 0x38) + 0x20);
                x23 = MEM64(MEM64(this.TowOrder + 0x58) + 0x20);
                goto L_208B2B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(MEM64(this + 0x38) + 0x20);
            x23 = MEM64(MEM64(this.TowOrder + 0x58) + 0x20);
            L_208B2B8:
            t11 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t11 & 1) == 0) goto L_208B39C;
            if (this.TowOrder == 0) {
                x0 = t11;
                goto L_208B444;
            }
            t12 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveTowOrder.IsTargetUnitTractorable(t11, MEM64(this.TowOrder + 0x58));
            if ((t12 & 1) == 0) goto L_208B410;
            if (MEM64(x21) == 0) {
                x0 = t12;
                goto L_208B444;
            }
            if (MEM64(MEM64(x21) + 0x88) == 0) {
                x0 = t12;
                goto L_208B444;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(x21) + 0x88) + 0x160);
                goto L_208B304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(MEM64(MEM64(x21) + 0x88) + 0x160);
            L_208B304:
            t13 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t13 & 1) == 0) goto L_208B39C;
            if (MEM64(x21) == 0) {
                x0 = t13;
                goto L_208B444;
            }
            if (MEM64(MEM64(x21) + 0x88) == 0) {
                x0 = t13;
                goto L_208B444;
            }
            if (this.TowOrder == 0) {
                x0 = t13;
                goto L_208B444;
            }
            if (MEM64(MEM64(MEM64(x21) + 0x88) + 0x160) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0x88) + 0x160);
                goto L_208B444;
            }
            t14 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(MEM64(x21) + 0x88) + 0x160)) + 0x2F8))(MEM64(MEM64(MEM64(x21) + 0x88) + 0x160), MEM64(this.TowOrder + 0x58), 0, MEM64(MEM64(MEM64(MEM64(MEM64(x21) + 0x88) + 0x160)) + 0x300), x4, x5, x6, x7);
            if ((t14 & 1) == 0) goto L_208B39C;
            if (MEM64(x21) == 0) {
                x0 = t14;
                goto L_208B444;
            }
            if (MEM64(MEM64(x21) + 0x88) == 0) {
                x0 = t14;
                goto L_208B444;
            }
            if (this.TowOrder == 0) {
                x0 = t14;
                goto L_208B444;
            }
            if (MEM64(MEM64(MEM64(x21) + 0x88) + 0x160) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0x88) + 0x160);
                goto L_208B444;
            }
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.Fire(MEM64(MEM64(MEM64(x21) + 0x88) + 0x160), MEM64(this.TowOrder + 0x58));
            goto L_208B39C;
            L_208B384:
            x8 = &slot("The destination is no longer valid" /* string literal */);
            L_208B38C:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, MEM64(x8));
            L_208B39C:
            if ((this.hadEngagedTractorBeam & 0xff) == 0) {
                x21 = &slot(methodof(System.Nullable<bool>..ctor()));
                goto L_208B3C0;
            }
            if (((x20 ^ (this.hadEngagedTractorBeam < 0x100 ? 1 : 0)) & 1) != 0) {
                x21 = &slot(methodof(System.Nullable<bool>..ctor()));
                goto L_208B3CC;
            }
            x21 = &slot(methodof(System.Nullable<bool>..ctor()));
            L_208B3C0:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(this);
            L_208B3CC:
            t15 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveTowOrder.get_HasEngagedTractorBeam(this);
            local_3c = 0;
            System.Nullable<bool>.ctor((sp + 0x3c), (t15 & 1));
            this.hadEngagedTractorBeam = 0;
            L_208B3F0:
            return;
            L_208B410:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, "Target unit cannot be towed" /* string literal */); // tail call
            return;
            L_208B444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208B450 Offset: 0x208B450
        private bool IsTargetUnitTractorable(Unit targetUnit)
        {
            if (targetUnit == 0) {
                x0 = this;
                x1 = targetUnit;
                goto L_208B48C;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(targetUnit);
            if (t1 != 1) goto L_208B480;
            return Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass.IsUnitTractorableType(targetUnit); // tail call
            L_208B480:
            return 0;
            L_208B48C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208B490 Offset: 0x208B490
        protected override void onFinalizeObjective()
        {
            if ((*(0x3B0B823) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_208B4C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B823) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_208B4C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.tractorerUnit;
                goto L_208B4D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.tractorerUnit;
            L_208B4D8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_208B544;
            if (this.tractorerUnit == 0) {
                x0 = t1;
                goto L_208B558;
            }
            if (MEM64(this.tractorerUnit + 0x88) == 0) {
                x0 = t1;
                goto L_208B558;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.tractorerUnit + 0x88) + 0x160);
                goto L_208B510;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.tractorerUnit + 0x88) + 0x160);
            L_208B510:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_208B544;
            if (this.tractorerUnit == 0) {
                x0 = t2;
                goto L_208B558;
            }
            if (MEM64(this.tractorerUnit + 0x88) == 0) {
                x0 = t2;
                goto L_208B558;
            }
            if (MEM64(MEM64(this.tractorerUnit + 0x88) + 0x160) == 0) {
                x0 = MEM64(MEM64(this.tractorerUnit + 0x88) + 0x160);
                goto L_208B558;
            }
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.CancelFiring(MEM64(MEM64(this.tractorerUnit + 0x88) + 0x160));
            L_208B544:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.onFinalizeObjective(this); // tail call
            return;
            L_208B558:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208B55C Offset: 0x208B55C
        public override Vector3 GetLocalFormationPositionForPilot(NpcPilot pilot)
        {
            if ((*(0x3B0B824) & 1) != 0) {
                x1 = pilot;
                x19 = this;
                x20 = pilot;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_208B5A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B824) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_208B5A8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.tractorerUnit;
                goto L_208B5BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.tractorerUnit;
            L_208B5BC:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_208B940;
            if (pilot == 0) {
                x0 = t1;
                goto L_208B96C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(pilot + 0x18);
                x22 = this.tractorerUnit;
                goto L_208B5EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(pilot + 0x18);
            x22 = this.tractorerUnit;
            L_208B5EC:
            t2 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t2 & 1) == 0) goto L_208B940;
            if (this.TowOrder == 0) {
                x0 = t2;
                goto L_208B96C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(this.TowOrder + 0x58);
                goto L_208B61C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(this.TowOrder + 0x58);
            L_208B61C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_208B940;
            if (this.TowOrder == 0) {
                x0 = t3;
                goto L_208B96C;
            }
            if (MEM64(this.TowOrder + 0x58) == 0) {
                x0 = MEM64(this.TowOrder + 0x58);
                goto L_208B96C;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_TractorerUnit(MEM64(this.TowOrder + 0x58));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t4;
                goto L_208B660;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t4;
            L_208B660:
            t5 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                x24 = &slot(typeof(System.Math));
                x25 = 0x3b06000;
                goto L_208B7AC;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t5;
                goto L_208B96C;
            }
            if (this.TowOrder == 0) {
                x0 = t5;
                goto L_208B96C;
            }
            if (MEM64(this.TowOrder + 0x58) == 0) {
                x0 = t5;
                goto L_208B96C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0x38) + 0x20);
                x22 = MEM64(MEM64(this.TowOrder + 0x58) + 0x20);
                x24 = &slot(typeof(System.Math));
                x25 = 0x3b06000;
                goto L_208B6B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(this + 0x38) + 0x20);
            x22 = MEM64(MEM64(this.TowOrder + 0x58) + 0x20);
            x24 = &slot(typeof(System.Math));
            x25 = 0x3b06000;
            L_208B6B0:
            t6 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_208B7AC;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_208B96C;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x38)) + 0x1B8))(MEM64(this + 0x38), MEM64(MEM64(MEM64(this + 0x38)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.TowOrder == 0) {
                x0 = t7;
                goto L_208B96C;
            }
            if (MEM64(this.TowOrder + 0x58) == 0) {
                x0 = MEM64(this.TowOrder + 0x58);
                goto L_208B96C;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.TowOrder + 0x58)) + 0x1B8))(MEM64(this.TowOrder + 0x58), MEM64(MEM64(MEM64(this.TowOrder + 0x58)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM8(x25 + 0x710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_208B728;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x25 + 0x710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_208B728:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                x0 = MEM64(x24);
                goto L_208B744;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_208B744:
            if (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) >= 0) goto L_208B7AC;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_208B96C;
            }
            t9 = UnityEngine.Component.get_transform(MEM64(this + 0x38));
            if (this.TowOrder == 0) {
                x0 = t9;
                goto L_208B96C;
            }
            if (MEM64(this.TowOrder + 0x58) == 0) {
                x0 = MEM64(this.TowOrder + 0x58);
                goto L_208B96C;
            }
            t10 = UnityEngine.Component.get_transform(MEM64(this.TowOrder + 0x58));
            if (t10 == 0) {
                x0 = t10;
                goto L_208B96C;
            }
            t11 = UnityEngine.Transform.get_position(t10);
            if (t9 != 0) {
                x19 = t9;
                goto L_208B918;
            }
            x0 = t11;
            goto L_208B96C;
            L_208B7AC:
            if (MEM64(x19 + 0x50) == 0) goto L_208B96C;
            if (MEM64(MEM64(x19 + 0x50) + 0x58) == 0) {
                x0 = MEM64(MEM64(x19 + 0x50) + 0x58);
                goto L_208B96C;
            }
            t12 = Pixelfactor.IP.Engine.Unit.get_TractorerUnit(MEM64(MEM64(x19 + 0x50) + 0x58));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x19 + 0x58);
                x22 = t12;
                goto L_208B7E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x19 + 0x58);
            x22 = t12;
            L_208B7E0:
            t13 = UnityEngine.Object.op_Equality(x22, x21);
            if ((t13 & 1) == 0) goto L_208B940;
            if (MEM64(x19 + 0x38) == 0) {
                x0 = t13;
                goto L_208B96C;
            }
            if (MEM64(x19 + 0x50) == 0) {
                x0 = t13;
                goto L_208B96C;
            }
            if (MEM64(MEM64(x19 + 0x50) + 0x60) == 0) {
                x0 = MEM64(MEM64(x19 + 0x50) + 0x60);
                goto L_208B96C;
            }
            t14 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(MEM64(MEM64(x19 + 0x50) + 0x60));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x19 + 0x38) + 0x20);
                x22 = t14;
                goto L_208B830;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(x19 + 0x38) + 0x20);
            x22 = t14;
            L_208B830:
            t15 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t15 & 1) == 0) goto L_208B940;
            if (MEM64(x19 + 0x38) == 0) {
                x0 = MEM64(x19 + 0x38);
                goto L_208B96C;
            }
            t16 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x38)) + 0x1B8))(MEM64(x19 + 0x38), MEM64(MEM64(MEM64(x19 + 0x38)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM64(x19 + 0x50) == 0) {
                x0 = t16;
                goto L_208B96C;
            }
            if (MEM64(MEM64(x19 + 0x50) + 0x60) == 0) {
                x0 = MEM64(MEM64(x19 + 0x50) + 0x60);
                goto L_208B96C;
            }
            Pixelfactor.IP.Engine.SectorTarget.GetTargetSectorPosition(MEM64(MEM64(x19 + 0x50) + 0x60));
            if (MEM8(x25 + 0x710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_208B8A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x25 + 0x710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_208B8A4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                goto L_208B8C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_208B8C0:
            if (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) >= 0) goto L_208B940;
            if (MEM64(x19 + 0x38) == 0) {
                x0 = MEM64(x19 + 0x38);
                goto L_208B96C;
            }
            t17 = UnityEngine.Component.get_transform(MEM64(x19 + 0x38));
            if (MEM64(x19 + 0x50) == 0) {
                x0 = t17;
                goto L_208B96C;
            }
            if (MEM64(MEM64(x19 + 0x50) + 0x60) == 0) {
                x0 = MEM64(MEM64(x19 + 0x50) + 0x60);
                goto L_208B96C;
            }
            t18 = Pixelfactor.IP.Engine.SectorTarget.GetTargetWorldPosition(MEM64(MEM64(x19 + 0x50) + 0x60));
            if (t17 == 0) {
                x0 = t18;
                goto L_208B96C;
            }
            x19 = t17;
            L_208B918:
            return UnityEngine.Transform.InverseTransformPoint(x19, 0); // tail call
            L_208B940:
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetLocalFormationPositionForPilot(x19, pilot); // tail call
            L_208B96C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208AF18 Offset: 0x208AF18
        public static bool IsTractorerValid(Unit unit)
        {
            if ((*(0x3B0B825) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_208AF4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B825) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_208AF4C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_208AF5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_208AF5C:
            t1 = UnityEngine.Object.op_Equality(unit, 0);
            if ((t1 & 1) != 0) goto L_208AFD8;
            if (unit == 0) {
                x0 = t1;
                goto L_208AFE8;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_208AFE8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x160);
                goto L_208AF90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(unit + 0x88) + 0x160);
            L_208AF90:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_208AFD8;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t2;
                goto L_208AFE8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(unit + 0x88) + 0x100);
                goto L_208AFC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(unit + 0x88) + 0x100);
            L_208AFC0:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_208AFD8:
            return 0;
            L_208AFE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208B448 Offset: 0x208B448
        private Unit FindTractorer()
        {
            return Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveTowOrder.FindTractorer(MEM64(this + 0x38)); // tail call
        }

        // RVA: 0x208B970 Offset: 0x208B970
        public static Unit FindTractorer(Fleet fleet)
        {
            if ((*(0x3B0B826) & 1) != 0) {
                x0 = fleet;
                x19 = fleet;
                goto L_208B9D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B826) = 1;
            L_208B9D4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (fleet == 0) goto L_208BAF4;
            if (MEM64(fleet + 0x128) == 0) {
                x0 = MEM64(fleet + 0x128);
                goto L_208BAF4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x128));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = 0;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_208BA28:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_208BAB4;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_208BAD8;
            }
            t3 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveTowOrder.IsTractorerValid(MEM64(x23 + 0x188));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_208BA28;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_208BA5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_208BA5C:
            t4 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_208BAAC;
            }
            if (MEM64(x23 + 0x100) == 0) {
                x0 = t4;
                goto L_208BAE8;
            }
            if (MEM64(MEM64(x23 + 0x100) + 0x50) == 0) {
                x0 = t4;
                goto L_208BADC;
            }
            if (x19 == 0) {
                x0 = t4;
                goto L_208BAEC;
            }
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t4;
                goto L_208BAE0;
            }
            if (MEM64(MEM64(x19 + 0x88) + 0x100) == 0) {
                x0 = t4;
                goto L_208BAE4;
            }
            if (MEM64(MEM64(MEM64(x19 + 0x88) + 0x100) + 0x50) == 0) {
                x0 = t4;
                goto L_208BAF0;
            }
            if (MEM32(MEM64(MEM64(x23 + 0x100) + 0x50) + 0x88) <= MEM32(MEM64(MEM64(MEM64(x19 + 0x88) + 0x100) + 0x50) + 0x88)) {
                x0 = t4;
                goto L_208BA28;
            }
            x0 = t4;
            L_208BAAC:
            x19 = MEM64(x23 + 0x188);
            goto L_208BA28;
            L_208BAB4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_208BAC0:
            return x19;
            L_208BAD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208BADC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208BAE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208BAE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208BAE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208BAEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208BAF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208BAF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208BB20;
            L_208BB20:
            if (x1 != 1) {
                x20 = x0;
                goto L_208BB5C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_208BAC0;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_208BB5C:
            x21 = 0;
            goto L_208BB68;
            L_208BB68:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_208BB88;
            _Unwind_Resume(x20);
            L_208BB88:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x208ACBC Offset: 0x208ACBC
        public bool get_HasEngagedTractorBeam()
        {
            if ((*(0x3B0B827) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_208ACF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B827) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_208ACF0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.tractorerUnit;
                goto L_208AD04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.tractorerUnit;
            L_208AD04:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_208AD94;
            if (this.TowOrder == 0) {
                x0 = t1;
                goto L_208ADA4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.TowOrder + 0x58);
                goto L_208AD34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.TowOrder + 0x58);
            L_208AD34:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_208AD94;
            if (this.TowOrder == 0) {
                x0 = t2;
                goto L_208ADA4;
            }
            if (MEM64(this.TowOrder + 0x58) == 0) {
                x0 = MEM64(this.TowOrder + 0x58);
                goto L_208ADA4;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_TractorerUnit(MEM64(this.TowOrder + 0x58));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.tractorerUnit;
                x20 = t3;
                goto L_208AD7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.tractorerUnit;
            x20 = t3;
            L_208AD7C:
            return UnityEngine.Object.op_Equality(x20, x19); // tail call
            L_208AD94:
            return 0;
            L_208ADA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208BB94 Offset: 0x208BB94
        public Unit get_TractorerUnit()
        {
            return this.tractorerUnit;
        }

        // RVA: 0x208BB9C Offset: 0x208BB9C
        public void set_TractorerUnit(Unit value)
        {
            this.tractorerUnit = value;
            IL2CPP_WRITE_BARRIER((this + 0x58), value); // tail call
            return;
        }

        // RVA: 0x208BBA4 Offset: 0x208BBA4
        public void .ctor()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ctor(this); // tail call
            return;
        }
    }
}
