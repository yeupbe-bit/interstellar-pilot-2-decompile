// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2133
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class CloakComponent : TurretComponent
    {
        // ---- Fields ----
        public CloakComponentClass CloakComponentClass; // 0x80
        private float cloakProgress; // 0x88
        private CloakState state; // 0x8C

        // ---- Methods ----

        // RVA: 0x212074C Offset: 0x212074C
        public override ComponentClass get_ComponentClass()
        {
            return this.CloakComponentClass;
        }

        // RVA: 0x2120754 Offset: 0x2120754
        public CloakState get_State()
        {
            return this.state;
        }

        // RVA: 0x212075C Offset: 0x212075C
        public void set_State(CloakState value)
        {
            if ((*(0x3B0BD7C) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                goto L_21207A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot apply cloak state. No unit attached" /* string literal */);
            *(0x3B0BD7C) = 1;
            L_21207A4:
            if (this.state != value) goto L_21207BC;
            L_21207B0:
            return;
            L_21207BC:
            this.state = value;
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_21207E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_21207E8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_212080C;
            Pixelfactor.IP.Engine.UnitComponents.CloakComponent.ApplyState(this); // tail call
            return;
            L_212080C:
            if ((this.state - 1) > 1) goto L_21207B0;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Cannot apply cloak state. No unit attached" /* string literal */);
                goto L_212083C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Cannot apply cloak state. No unit attached" /* string literal */);
            L_212083C:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
        }

        // RVA: 0x21209A8 Offset: 0x21209A8
        public float get_CloakProgress()
        {
            return this;
        }

        // RVA: 0x21209B0 Offset: 0x21209B0
        public void set_CloakProgress(float value)
        {
            if (this.cloakProgress == f0) goto L_21209F4;
            if ((this.state | 2) == 2) {
                x1 = value;
                goto L_2120A20;
            }
            this.cloakProgress = f0;
            if (f0 <= 0) {
                x19 = this;
                goto L_21209FC;
            }
            if (f0 < ?) goto L_2120A08;
            x1 = 2;
            goto L_2120A00;
            L_21209F4:
            return;
            L_21209FC:
            x1 = 0;
            L_2120A00:
            Pixelfactor.IP.Engine.UnitComponents.CloakComponent.set_State(this, x1);
            L_2120A08:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2120A6C;
            }
            Pixelfactor.IP.Engine.Unit.UpdateDetectionRadius(t1); // tail call
            return;
            L_2120A20:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Cannot manually set cloak state when state is cloaked or decloaked" /* string literal */);
            System.ArgumentException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.UnitComponents.CloakComponent.set_CloakProgress()));
            il2cpp_helper_0xB0EA70(x0);
            L_2120A6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2120A70 Offset: 0x2120A70
        public bool get_CanCloak()
        {
            if (this.state == 0) {
                x0 = this;
                goto L_2120A84;
            }
            x0 = 0;
            goto L_2120AAC;
            L_2120A84:
            if (MEM64(x0 + 0x40) == 0) goto L_2120AB4;
            if (MEM64(MEM64(x0 + 0x40) + 0xC0) == 0) goto L_2120AB4;
            if (MEM64(x0 + 0x80) == 0) goto L_2120AB4;
            x0 = (MEM32(MEM64(MEM64(x0 + 0x40) + 0xC0) + 0x58) >= MEM32(MEM64(x0 + 0x80) + 0xB4) ? 1 : 0);
            L_2120AAC:
            return x0;
            L_2120AB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2120AB8 Offset: 0x2120AB8
        public override bool get_IsFiring()
        {
            return (this.state != 0 ? 1 : 0);
        }

        // RVA: 0x2120AC8 Offset: 0x2120AC8
        public override bool IsReadyToFire(Unit target, bool ignoreFiringArc = False)
        {
            if ((this.state | 2) != 2) goto L_2120AE0;
            return Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsReadyToFire(this, target, (ignoreFiringArc & 1)); // tail call
            L_2120AE0:
            return 0;
        }

        // RVA: 0x2120C58 Offset: 0x2120C58
        public override bool CanCancelFire()
        {
            return (this.state == 2 ? 1 : 0);
        }

        // RVA: 0x2120C68 Offset: 0x2120C68
        public void StartCloak()
        {
        }

        // RVA: 0x2120DC4 Offset: 0x2120DC4
        public void StartDecloak()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x2B8))(this, MEM64(MEM64(this) + 0x2C0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_2120DF8;
            goto MEM64(MEM64(this) + 0x348); // indirect jump / switch
            L_2120DF8:
            return;
        }

        // RVA: 0x2120E3C Offset: 0x2120E3C
        public void PlayCloakAudio()
        {
            if ((*(0x3B0BD7D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2120E70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD7D) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2120E70:
            t1 = Pixelfactor.IP.Engine.UnitComponents.CloakComponent.GetCloakAudio(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_2120E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_2120E90:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2120F70;
            if (MEM64(this + 0x40) == 0) {
                x0 = t2;
                goto L_2120F7C;
            }
            t3 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_2120F7C;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) {
                x0 = t4;
                goto L_2120F7C;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.PlayPooledAudioSource(MEM64(MEM64(this + 0x40) + 0xF8), x20, 0);
            if (t5 == 0) {
                x0 = t5;
                goto L_2120F7C;
            }
            t6 = UnityEngine.Component.get_transform(t5);
            t7 = UnityEngine.Component.get_transform(this);
            if (t6 == 0) {
                x0 = t7;
                goto L_2120F7C;
            }
            UnityEngine.Transform.SetParent(t6, t7);
            t8 = UnityEngine.Component.get_transform(t5);
            if (*(0x3B0666F) != 0) {
                x0 = t8;
                x19 = t8;
                goto L_2120F40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x19 = t8;
            L_2120F40:
            if (x19 == 0) goto L_2120F7C;
            UnityEngine.Transform.set_localPosition(x19, 0); // tail call
            return;
            L_2120F70:
            return;
            L_2120F7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2120FC0 Offset: 0x2120FC0
        public void PlayDecloakAudio()
        {
            if ((*(0x3B0BD7E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2120FF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD7E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2120FF4:
            t1 = Pixelfactor.IP.Engine.UnitComponents.CloakComponent.GetDecloakAudio(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_2121014;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_2121014:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21210F4;
            if (MEM64(this + 0x40) == 0) {
                x0 = t2;
                goto L_2121100;
            }
            t3 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_2121100;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) {
                x0 = t4;
                goto L_2121100;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.PlayPooledAudioSource(MEM64(MEM64(this + 0x40) + 0xF8), x20, 0);
            if (t5 == 0) {
                x0 = t5;
                goto L_2121100;
            }
            t6 = UnityEngine.Component.get_transform(t5);
            t7 = UnityEngine.Component.get_transform(this);
            if (t6 == 0) {
                x0 = t7;
                goto L_2121100;
            }
            UnityEngine.Transform.SetParent(t6, t7);
            t8 = UnityEngine.Component.get_transform(t5);
            if (*(0x3B0666F) != 0) {
                x0 = t8;
                x19 = t8;
                goto L_21210C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x19 = t8;
            L_21210C4:
            if (x19 == 0) goto L_2121100;
            UnityEngine.Transform.set_localPosition(x19, 0); // tail call
            return;
            L_21210F4:
            return;
            L_2121100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2121128 Offset: 0x2121128
        public void UpdateCloak(float elapsedTime)
        {
            if (this.state == 3) {
                x0 = this;
                x1 = elapsedTime;
                goto L_2121158;
            }
            if (this.state != 1) goto L_2121180;
            if (this.CloakComponentClass == 0) goto L_2121188;
            f1 = MEM32(this.CloakComponentClass + 0x108);
            f2 = this.cloakProgress;
            f3 = ?;
            goto L_212116C;
            L_2121158:
            if (this.CloakComponentClass == 0) goto L_2121188;
            f1 = MEM32(this.CloakComponentClass + 0x10C);
            f2 = this.cloakProgress;
            f3 = ?;
            L_212116C:
            Pixelfactor.IP.Engine.UnitComponents.CloakComponent.set_CloakProgress(this, elapsedTime); // tail call
            return;
            L_2121180:
            return;
            L_2121188:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x212118C Offset: 0x212118C
        public float GetDetectionRangeMultiplier()
        {
            if (this.state == 3) {
                x0 = this;
                goto L_21211AC;
            }
            if (this.state == 2) goto L_21211D0;
            if (this.state != 1) goto L_21211E0;
            L_21211AC:
            if (this.CloakComponentClass == 0) goto L_21211EC;
            goto L_21211E4;
            L_21211D0:
            if (this.CloakComponentClass == 0) goto L_21211EC;
            goto L_21211E4;
            L_21211E0:
            L_21211E4:
            return this;
            L_21211EC:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x21211F0 Offset: 0x21211F0
        protected override void onAttachedToUnit(UnitComponentHolder unit)
        {
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.onAttachedToUnit(this, unit);
            if (unit == 0) goto L_212123C;
            MEM64(unit + 0xD8) = this;
            IL2CPP_WRITE_BARRIER((unit + 0xD8), this);
            if (this.state == 0) goto L_2121230;
            Pixelfactor.IP.Engine.UnitComponents.CloakComponent.ApplyState(this); // tail call
            return;
            L_2121230:
            return;
            L_212123C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21213C8 Offset: 0x21213C8
        protected override void onDetachedFromUnit(UnitComponentHolder unit)
        {
            if (this.state == 0) {
                x19 = unit;
                x20 = this;
                goto L_21213EC;
            }
            Pixelfactor.IP.Engine.UnitComponents.CloakComponent.set_State(this, 0);
            L_21213EC:
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.onDetachedFromUnit(this, unit);
            if (unit == 0) goto L_2121414;
            MEM64(unit + 0xD8) = 0;
            IL2CPP_WRITE_BARRIER((unit + 0xD8), 0); // tail call
            return;
            L_2121414:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21214F0 Offset: 0x21214F0
        protected override void onFired(Unit target)
        {
            if (this.state == 0) goto L_21214FC;
            return;
            L_21214FC:
            Pixelfactor.IP.Engine.UnitComponents.CloakComponent.set_State(this, 1); // tail call
            return;
        }

        // RVA: 0x2121508 Offset: 0x2121508
        protected override void OnFiringCancelled()
        {
            if (this.state != 2) goto L_212151C;
            Pixelfactor.IP.Engine.UnitComponents.CloakComponent.set_State(this, 3); // tail call
            return;
            L_212151C:
            return;
        }

        // RVA: 0x21208D4 Offset: 0x21208D4
        private void ApplyState()
        {
            if (this.state > 3) {
                f8 = this.cloakProgress;
                x19 = this;
                goto L_2120980;
            }
            goto (0x212090c + MEM8(0x2b44e40[this.state])); // indirect jump / switch
            L_2120980:
            this.cloakProgress = f8;
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21209A4;
            }
            Pixelfactor.IP.Engine.Unit.UpdateDetectionRadius(t1); // tail call
            return;
            L_21209A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2120F80 Offset: 0x2120F80
        private AudioSource GetCloakAudio()
        {
            if (MEM64(this + 0x40) == 0) {
                x0 = this;
                goto L_2120FA0;
            }
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) goto L_2120FA0;
            return MEM64(MEM64(MEM64(this + 0x40) + 0xF8) + 0x3F8);
            L_2120FA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2121104 Offset: 0x2121104
        private AudioSource GetDecloakAudio()
        {
            if (MEM64(this + 0x40) == 0) {
                x0 = this;
                goto L_2121124;
            }
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) goto L_2121124;
            return MEM64(MEM64(MEM64(this + 0x40) + 0xF8) + 0x400);
            L_2121124:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2121520 Offset: 0x2121520
        private void AffectOtherComponents(bool enabled)
        {
            if ((*(0x3B0BD7F) & 1) != 0) {
                x0 = this;
                x1 = enabled;
                x19 = enabled;
                x20 = this;
                x21 = 0x3b0b000;
                goto L_212157C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            *(0x3B0BD7F) = 1;
            x21 = 0x3b0b000;
            L_212157C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM64(this + 0x40) == 0) goto L_2121628;
            if (MEM64(MEM64(this + 0x40) + 0x178) == 0) {
                x0 = MEM64(MEM64(this + 0x40) + 0x178);
                goto L_2121628;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this + 0x40) + 0x178));
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            L_21215B8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2121604;
            }
            if ((enabled & 1) != 0) {
                x0 = t2;
                goto L_21215B8;
            }
            if (this == 0) {
                x0 = t2;
                goto L_2121624;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this) + 0x2B8))(this, MEM64(MEM64(this) + 0x2C0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21215B8;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this) + 0x348))(this, MEM64(MEM64(this) + 0x350), x2, x3, x4, x5, x6, x7);
            x0 = t4;
            goto L_21215B8;
            L_2121604:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2121610:
            return;
            L_2121624:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2121628:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2121634;
            L_2121634:
            if (x1 != 1) {
                x19 = x0;
                goto L_2121668;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_2121610;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_2121668:
            x20 = 0;
            goto L_2121674;
            L_2121674:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_212168C;
            _Unwind_Resume(x19);
            L_212168C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2121720 Offset: 0x2121720
        public float GetCloakMinAlpha()
        {
            if ((*(0x3B0BD80) & 1) != 0) {
                x19 = this;
                goto L_212174C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BD80) = 1;
            L_212174C:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21217F0;
            }
            t2 = Pixelfactor.IP.Engine.Unit.IsPlayerOrAllied(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = t2;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2121780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = t2;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2121780:
            if (*(0x3B07B16) != 0) goto L_21217A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21217A0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21217B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21217B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21217F0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21217F0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) == 0) goto L_21217F0;
            return x0;
            L_21217F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21217F4 Offset: 0x21217F4
        public override bool CanChargeTurret()
        {
            return 1;
        }

        // RVA: 0x21217FC Offset: 0x21217FC
        public void .ctor()
        {
            MEM8(this + 0x20) = 1;
            MEM32(this + 0x30) = 0x3f800000;
            MEM32(this + 0x38) = 0x3f800000;
            MEM8(this + 0x48) = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
