// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1861
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public class ActiveWaitForAutoRepairOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public WaitForAutoRepairOrder WaitForAutoRepairOrder; // 0x50
        private float nextCheckConditionTime; // 0x58

        // ---- Methods ----

        // RVA: 0x208BBAC Offset: 0x208BBAC
        protected override void tick(float elapsedTime)
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.tick(this, 0);
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextCheckConditionTime) goto L_208BC08;
            t2 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveWaitForAutoRepairOrder.AnyFleetUnitRequiresRepair(this);
            if ((t2 & 1) != 0) {
                x19 = this;
                goto L_208BBF4;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this) + 0x258))(this, 0, MEM64(MEM64(this) + 0x260), x3, x4, x5, x6, x7);
            L_208BBF4:
            t4 = UnityEngine.Time.get_time();
            this.nextCheckConditionTime = (t4 + ?);
            L_208BC08:
            return;
        }

        // RVA: 0x208BC10 Offset: 0x208BC10
        private bool AnyFleetUnitRequiresRepair()
        {
            if ((*(0x3B0B828) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_208BC74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B828) = 1;
            L_208BC74:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM64(this + 0x38) == 0) goto L_208BD48;
            if (MEM64(MEM64(this + 0x38) + 0x128) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x128);
                goto L_208BD48;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this + 0x38) + 0x128));
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_208BCB8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_208BD10;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_208BCDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0b000;
            L_208BCDC:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_208BCB8;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_208BD44;
            }
            t4 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveWaitForAutoRepairOrder.DoesUnitNeedRepair(this, MEM64(x20 + 0x188));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_208BCB8;
            }
            x0 = t4;
            x19 = 1;
            x20 = 4;
            goto L_208BD18;
            L_208BD10:
            x19 = 0;
            x20 = 5;
            L_208BD18:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_208BD24:
            return ((x20 == 4 ? 1 : 0) & x19);
            L_208BD44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208BD48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208BD5C;
            L_208BD5C:
            if (x1 != 1) {
                x19 = x0;
                goto L_208BD90;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_208BD98;
            }
            x19 = 0;
            x20 = MEM64(t5);
            goto L_208BD24;
            L_208BD90:
            x20 = 0;
            goto L_208BDA4;
            L_208BD98:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_208BDA4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_208BDBC;
            _Unwind_Resume(x19);
            L_208BDBC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x208BDC8 Offset: 0x208BDC8
        public bool DoesUnitNeedRepair(Unit unit)
        {
            if (this.WaitForAutoRepairOrder == 0) {
                x0 = this;
                x1 = unit;
                goto L_208BDE8;
            }
            return Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveWaitForAutoRepairOrder.DoesUnitNeedRepair(unit, unit, x2, x3); // tail call
            L_208BDE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208BDEC Offset: 0x208BDEC
        public static bool DoesUnitNeedRepair(Unit unit, float hullConditionThreshold, float componentsConditionThreshold, float shieldConditionThreshold)
        {
            if ((*(0x3B0B829) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = unit;
                x1 = hullConditionThreshold;
                x19 = unit;
                x2 = componentsConditionThreshold;
                x3 = shieldConditionThreshold;
                goto L_208BE2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B829) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_208BE2C:
            if (unit == 0) goto L_208BED8;
            if (MEM64(unit + 0x90) == 0) {
                x0 = MEM64(unit + 0x90);
                goto L_208BED8;
            }
            t1 = Pixelfactor.IP.Engine.DestructableUnit.get_HealthNormalized(MEM64(unit + 0x90));
            if (t1 < 0) goto L_208BE60;
            t2 = Pixelfactor.IP.Engine.UnitComponentHolderExtensions.AnyComponentDamaged(MEM64(unit + 0x88), 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_208BE78;
            }
            L_208BE60:
            x0 = 1;
            L_208BE64:
            return x0;
            L_208BE78:
            if (MEM64(unit + 0x88) == 0) goto L_208BED8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_208BE9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(unit + 0x88) + 0x158);
            L_208BE9C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_208BED0;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t3;
                goto L_208BED8;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x158) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_208BED8;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetNormalizedShieldCharge(MEM64(MEM64(unit + 0x88) + 0x158));
            if (t4 < 0) goto L_208BE60;
            L_208BED0:
            x0 = 0;
            goto L_208BE64;
            L_208BED8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208BEDC Offset: 0x208BEDC
        public override void OnComplete(bool silent = False)
        {
            if ((*(0x3B0B82A) & 1) != 0) {
                x1 = silent;
                x19 = silent;
                x20 = this;
                goto L_208BF10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B82A) = 1;
            L_208BF10:
            if ((silent & 1) != 0) goto L_208BFC0;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_208BFDC;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.ShouldRaiseDialogEvent(MEM64(this + 0x38));
            if ((t1 & 1) == 0) goto L_208BFC0;
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_208BFDC;
            }
            if (MEM64(MEM64(this + 0x38) + 0x168) == 0) {
                x0 = t1;
                goto L_208BFDC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x58);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_208BF54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x58);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_208BF54:
            if (*(0x3B067FB) != 0) goto L_208BF74;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_208BF74:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_208BF88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_208BF88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_208BFDC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) == 0) goto L_208BFDC;
            if (x21 == 0) goto L_208BFDC;
            Pixelfactor.IP.Engine.Person.RaiseDialogEventRandomly(x21, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) + 0xE8), 0, 0, 0);
            L_208BFC0:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnComplete(this, (silent & 1)); // tail call
            return;
            L_208BFDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208BFE0 Offset: 0x208BFE0
        public void .ctor()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ctor(this); // tail call
            return;
        }
    }
}
