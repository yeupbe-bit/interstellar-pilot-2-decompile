// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1403
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class ActiveTractorTurret : ActiveLaserTurret
    {
        // ---- Fields ----
        private Vector3 targetVector; // 0xF8
        private Cargo tractorCargo; // 0x108
        public TractorTurretComponent TractorTurret; // 0x110
        public TractorTurretClass TractorTurretClass; // 0x118

        // ---- Methods ----

        // RVA: 0x1FDFD04 Offset: 0x1FDFD04
        public bool get_IsRetracting()
        {
            if ((*(0x3B0B328) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FDFD38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B328) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FDFD38:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.tractorCargo;
                goto L_1FDFD4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.tractorCargo;
            L_1FDFD4C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FDFD70;
            x0 = (MEM32(this + 0x98) == 2 ? 1 : 0);
            goto L_1FDFD74;
            L_1FDFD70:
            x0 = 0;
            L_1FDFD74:
            return x0;
        }

        // RVA: 0x1FDFD80 Offset: 0x1FDFD80
        public bool get_IsPullingUnit()
        {
            if (this.TractorTurret == 0) {
                x0 = this.TractorTurret;
                goto L_1FDFD98;
            }
            return Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.get_IsPullingUnit(this.TractorTurret); // tail call
            L_1FDFD98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDFD9C Offset: 0x1FDFD9C
        public void NotifyJointBroken(float breakForce)
        {
            if ((*(0x3B0B329) & 1) != 0) {
                f8 = f0;
                x1 = breakForce;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FDFDF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Spring joint broken. Force: {1}" /* string literal */);
            *(0x3B0B329) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FDFDF0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FDFE00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FDFE00:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_1FDFE70;
            local_c = f8;
            il2cpp_helper_0xB0EA88(typeof(float));
            t2 = System.String.Format("{0}: Spring joint broken. Force: {1}" /* string literal */, this, x0);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t2;
                goto L_1FDFE5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t2;
            L_1FDFE5C:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 1);
            L_1FDFE70:
            if (MEM32(this + 0x98) != 2) goto L_1FDFE88;
            Pixelfactor.IP.Engine.ActiveLaserTurret.set_LaserState(this, 3);
            L_1FDFE88:
            return;
        }

        // RVA: 0x1FDFE98 Offset: 0x1FDFE98
        protected override void onInit()
        {
            if ((*(0x3B0B32A) & 1) != 0) {
                x19 = this;
                goto L_1FDFEC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass));
            *(0x3B0B32A) = 1;
            L_1FDFEC4:
            Pixelfactor.IP.Engine.ActiveLaserTurret.onInit(this);
            if (MEM64(this + 0x70) == 0) goto L_1FDFF64;
            if (MEM64(MEM64(this + 0x70) + 0x78) == 0) {
                x1 = MEM64(MEM64(this + 0x70) + 0x78);
                goto L_1FDFF3C;
            }
            if (MEM8(MEM64(MEM64(MEM64(this + 0x70) + 0x78)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass) + 0x12C)) {
                x1 = MEM64(MEM64(this + 0x70) + 0x78);
                x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass);
                goto L_1FDFF58;
            }
            if (MEM64(MEM64(MEM64(MEM64(MEM64(this + 0x70) + 0x78)) + 0xC8)[(MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass) + 0x12C) - 1)]) != typeof(Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass)) {
                x1 = MEM64(MEM64(this + 0x70) + 0x78);
                x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass);
                goto L_1FDFF58;
            }
            this.TractorTurretClass = MEM64(MEM64(this + 0x70) + 0x78);
            if (MEM8(MEM64(MEM64(MEM64(this + 0x70) + 0x78)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass) + 0x12C)) {
                x1 = MEM64(MEM64(this + 0x70) + 0x78);
                x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass);
                goto L_1FDFF58;
            }
            if (MEM64(MEM64(MEM64(MEM64(MEM64(this + 0x70) + 0x78)) + 0xC8)[(MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass) + 0x12C) - 1)]) != typeof(Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass)) {
                x1 = MEM64(MEM64(this + 0x70) + 0x78);
                x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass);
                goto L_1FDFF58;
            }
            x0 = (this + 0x118);
            x1 = MEM64(MEM64(this + 0x70) + 0x78);
            goto L_1FDFF44;
            L_1FDFF3C:
            this.TractorTurretClass = 0;
            x0 = (this + 0x118);
            L_1FDFF44:
            IL2CPP_WRITE_BARRIER(x0, x1);
            Pixelfactor.IP.Engine.ActiveTractorTurret.RestoreTractorBeam(this); // tail call
            return;
            L_1FDFF58:
            il2cpp_helper_0xB0EE7C(x1);
            L_1FDFF64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDFF68 Offset: 0x1FDFF68
        public void RestoreTractorBeam()
        {
            if ((*(0x3B0B32B) & 1) != 0) {
                x20 = this;
                goto L_1FDFFC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            *(0x3B0B32B) = 1;
            L_1FDFFC0:
            if (this.TractorTurret == 0) {
                x0 = this.TractorTurret;
                goto L_1FE0254;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.get_IsPullingUnit(this.TractorTurret);
            if ((t1 & 1) == 0) goto L_1FE0234;
            if (this.TractorTurret == 0) {
                x0 = t1;
                goto L_1FE0254;
            }
            MEM64(this + 0x60) = MEM64(this.TractorTurret + 0x90);
            IL2CPP_WRITE_BARRIER((this + 0x60), MEM64(this.TractorTurret + 0x90));
            Pixelfactor.IP.Engine.ActiveTurret.set_FireState(this, 2);
            Pixelfactor.IP.Engine.ActiveLaserTurret.set_LaserState(this, 2);
            MEM8(this + 0x90) = 1;
            if (*(0x3B0666F) != 0) {
                x19 = (this + 0x60);
                x21 = 0x3b06000;
                goto L_1FE002C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x19 = (this + 0x60);
            x21 = 0x3b06000;
            L_1FE002C:
            MEM64(this + 0xCC) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0xD4) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (MEM64(this + 0x60) == 0) {
                x0 = MEM64(this + 0x60);
                goto L_1FE0254;
            }
            t2 = UnityEngine.Component.get_transform(MEM64(this + 0x60));
            if (t2 == 0) {
                x0 = t2;
                goto L_1FE0254;
            }
            UnityEngine.Transform.get_position(t2);
            t3 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FE0254;
            }
            UnityEngine.Transform.get_position(t3);
            if (*(0x3B067B8) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                x22 = &slot(typeof(UnityEngine.Vector3));
                goto L_1FE00B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            x22 = &slot(typeof(UnityEngine.Vector3));
            L_1FE00B8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f12 = (f10 - f13);
                f8 = (f9 - f12);
                x0 = typeof(System.Math);
                x23 = &slot(typeof(System.Math));
                x24 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_1FE00E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f12 = (f10 - f13);
            f8 = (f9 - f12);
            x23 = &slot(typeof(System.Math));
            x24 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1FE00E4:
            local_38 = 0;
            System.Nullable<float>.ctor((sp + 0x38), MEM64(x24));
            MEM64(this + 0xB0) = 0;
            if (MEM64(this + 0xA8) == 0) goto L_1FE0254;
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_1FE0254;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(this + 0x28));
            if (t4 == 0) {
                x0 = t4;
                goto L_1FE0254;
            }
            if (MEM64(t4 + 0x148) == 0) {
                x0 = t4;
                goto L_1FE0254;
            }
            if (MEM8(this + 0xB0) == 0) goto L_1FE0234;
            if (MEM32(this + 0xB4) <= ((MEM32(MEM64(this + 0xA8) + 0xE0) > MEM32(MEM64(t4 + 0x148) + 0x20) ? MEM32(MEM64(this + 0xA8) + 0xE0) : MEM32(MEM64(t4 + 0x148) + 0x20)) * *(0x2B42320))) goto L_1FE0234;
            t5 = UnityEngine.Component.get_transform(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FE0254;
            }
            UnityEngine.Transform.get_position(t5);
            if (*(0x3B0670F) != 0) {
                f10 = f2;
                f13 = ((MEM32(MEM64(this + 0xA8) + 0xE0) > MEM32(MEM64(t4 + 0x148) + 0x20) ? MEM32(MEM64(this + 0xA8) + 0xE0) : MEM32(MEM64(t4 + 0x148) + 0x20)) * *(0x2B42320));
                f8 = sqrt(((f12 * f12) + ((f11 * f11) + (f8 * f8))));
                f9 = f0;
                goto L_1FE01AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = f2;
            f13 = ((MEM32(MEM64(this + 0xA8) + 0xE0) > MEM32(MEM64(t4 + 0x148) + 0x20) ? MEM32(MEM64(this + 0xA8) + 0xE0) : MEM32(MEM64(t4 + 0x148) + 0x20)) * *(0x2B42320));
            f8 = sqrt(((f12 * f12) + ((f11 * f11) + (f8 * f8))));
            f9 = f0;
            L_1FE01AC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FE01BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FE01BC:
            if (f8 <= *(0x2ADDC54)) goto L_1FE01D8;
            f11 = (f11 / f8);
            f8 = (f12 / f8);
            goto L_1FE0204;
            L_1FE01D8:
            if (MEM8(x21 + 0x66F) != 0) goto L_1FE01F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x21 + 0x66F) = 1;
            L_1FE01F4:
            f11 = MEM32(MEM64(MEM64(x22) + 0xB8));
            f8 = MEM32(MEM64(MEM64(x22) + 0xB8) + 0x8);
            L_1FE0204:
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_1FE0254;
            }
            t6 = UnityEngine.Component.get_transform(MEM64(x19));
            if (t6 == 0) {
                x0 = t6;
                goto L_1FE0254;
            }
            UnityEngine.Transform.set_position(t6, 0);
            L_1FE0234:
            return;
            L_1FE0254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE0258 Offset: 0x1FE0258
        protected override void OnLaserHitTarget()
        {
            if ((*(0x3B0B32C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FE02A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Rigidbody>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Cargo>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B32C) = 1;
            L_1FE02A0:
            if (MEM64(this + 0x60) == 0) goto L_1FE0418;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x60) + 0xD0);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FE02C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x60) + 0xD0);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FE02C4:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FE0400;
            if (MEM64(this + 0x78) == 0) {
                x0 = MEM64(this + 0x78);
                goto L_1FE0418;
            }
            t2 = UnityEngine.Component.GetComponent<object>(MEM64(this + 0x78));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<Rigidbody>()));
                goto L_1FE0308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<Rigidbody>()));
            L_1FE0308:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FE03E4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x60);
                goto L_1FE0330;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x60);
            L_1FE0330:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1FE03E4;
            if (MEM64(this + 0x60) == 0) {
                x0 = MEM64(this + 0x60);
                goto L_1FE0418;
            }
            t5 = UnityEngine.Component.GetComponent<object>(MEM64(this + 0x60));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t5;
                goto L_1FE036C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t5;
            L_1FE036C:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1FE03E4;
            if (MEM64(this + 0x60) == 0) {
                x0 = MEM64(this + 0x60);
                goto L_1FE0418;
            }
            t7 = UnityEngine.Component.get_gameObject(MEM64(this + 0x60));
            if (t7 == 0) {
                x0 = t7;
                goto L_1FE0418;
            }
            t8 = UnityEngine.GameObject.GetComponent<object>(t7);
            this.tractorCargo = t8;
            IL2CPP_WRITE_BARRIER((this + 0x108), t8);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.tractorCargo;
                goto L_1FE03C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.tractorCargo;
            L_1FE03C8:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_1FE03E4;
            Pixelfactor.IP.Engine.ActiveTractorTurret.SetTargetVector(this);
            L_1FE03E4:
            if (this.TractorTurret == 0) {
                x0 = this.TractorTurret;
                goto L_1FE0418;
            }
            Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.set_TractorTarget(this.TractorTurret, MEM64(this + 0x60));
            goto L_1FE0404;
            L_1FE0400:
            L_1FE0404:
            Pixelfactor.IP.Engine.ActiveLaserTurret.set_LaserState(this, 0); // tail call
            return;
            L_1FE0418:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE04A0 Offset: 0x1FE04A0
        protected override void update()
        {
            if ((*(0x3B0B32D) & 1) != 0) {
                x19 = this;
                goto L_1FE04E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B32D) = 1;
            L_1FE04E8:
            Pixelfactor.IP.Engine.ActiveLaserTurret.update(this);
            if (MEM32(this + 0x98) == 0) goto L_1FE05A4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this + 0x60);
                goto L_1FE0514;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this + 0x60);
            L_1FE0514:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FE058C;
            if (MEM64(this + 0x60) == 0) {
                x0 = MEM64(this + 0x60);
                goto L_1FE05B4;
            }
            t2 = Pixelfactor.IP.Engine.Unit.IsTargettable(MEM64(this + 0x60), 0);
            if ((t2 & 1) == 0) goto L_1FE058C;
            if (MEM64(this + 0xA8) == 0) {
                x0 = t2;
                goto L_1FE05B4;
            }
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_1FE05B4;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(this + 0x28));
            if (t3 == 0) {
                x0 = t3;
                goto L_1FE05B4;
            }
            if (MEM64(t3 + 0x148) == 0) {
                x0 = t3;
                goto L_1FE05B4;
            }
            if ((MEM32(this + 0xB0) & 0xff) == 0) goto L_1FE05A4;
            if (MEM32(this + 0xB4) <= (MEM32(MEM64(this + 0xA8) + 0xE0) > MEM32(MEM64(t3 + 0x148) + 0x20) ? MEM32(MEM64(this + 0xA8) + 0xE0) : MEM32(MEM64(t3 + 0x148) + 0x20))) goto L_1FE05A4;
            L_1FE058C:
            Pixelfactor.IP.Engine.ActiveTurret.set_FireState(this, 0); // tail call
            return;
            L_1FE05A4:
            return;
            L_1FE05B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE05B8 Offset: 0x1FE05B8
        protected override void OnFireStateChanged(TurretFireState oldFireState)
        {
            if (oldFireState != 2) {
                x19 = this;
                goto L_1FE05D8;
            }
            if (MEM64(this + 0x78) == 0) {
                x0 = MEM64(this + 0x78);
                x1 = oldFireState;
                goto L_1FE05FC;
            }
            Pixelfactor.IP.Engine.Unit.ResetMass(MEM64(this + 0x78));
            L_1FE05D8:
            if (MEM32(this + 0x44) != 2) goto L_1FE05EC;
            return;
            L_1FE05EC:
            Pixelfactor.IP.Engine.ActiveLaserTurret.set_LaserState(this, 0); // tail call
            return;
            L_1FE05FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE0600 Offset: 0x1FE0600
        protected override void OnNotEnoughEnergy()
        {
            return;
        }

        // RVA: 0x1FE0604 Offset: 0x1FE0604
        protected override void onTargetChanged(Unit oldTarget, Unit newTarget)
        {
            if (MEM32(this + 0x98) != 2) goto L_1FE0618;
            Pixelfactor.IP.Engine.ActiveLaserTurret.set_LaserState(this, 3); // tail call
            return;
            L_1FE0618:
            return;
        }

        // RVA: 0x1FE061C Offset: 0x1FE061C
        protected override void OnLaserStateChanged(ActiveLaserState oldState)
        {
            Pixelfactor.IP.Engine.ActiveLaserTurret.OnLaserStateChanged(this, oldState);
            if (MEM32(this + 0x98) != 3) goto L_1FE0644;
            Pixelfactor.IP.Engine.ActiveLaserTurret.set_LaserState(this, 0); // tail call
            return;
            L_1FE0644:
            return;
        }

        // RVA: 0x1FE064C Offset: 0x1FE064C
        protected override void ApplyEnergyCostPerSecond(float elapsedTime)
        {
            if ((*(0x3B0B32E) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FE0688;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B32E) = 1;
            f8 = f0;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FE0688:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x60);
                goto L_1FE069C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x60);
            L_1FE069C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FE06C8;
            if (MEM64(this + 0x60) == 0) {
                x0 = MEM64(this + 0x60);
                goto L_1FE06F0;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(MEM64(this + 0x60));
            if (t2 != 4) goto L_1FE06D8;
            L_1FE06C8:
            return;
            L_1FE06D8:
            Pixelfactor.IP.Engine.ActiveTurret.ApplyEnergyCostPerSecond(this, x1); // tail call
            return;
            L_1FE06F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE0774 Offset: 0x1FE0774
        private void FixedUpdate()
        {
            if ((*(0x3B0B32F) & 1) != 0) {
                x19 = this;
                goto L_1FE07C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B32F) = 1;
            L_1FE07C4:
            if (MEM32(this + 0x44) == 0) goto L_1FE0D7C;
            if (MEM32(this + 0x98) != 2) goto L_1FE0D7C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.tractorCargo;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1FE07F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.tractorCargo;
            x25 = &slot(typeof(UnityEngine.Object));
            L_1FE07F4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(System.Math));
                x23 = &slot(typeof(UnityEngine.Vector3));
                x24 = 0x3b06000;
                x26 = 0x2add000;
                x27 = 0x3b06000;
                x28 = 0x3b06000;
                goto L_1FE0914;
            }
            Pixelfactor.IP.Engine.ActiveTractorTurret.SetTargetVector(this);
            if (*(0x3B067B8) != 0) {
                x22 = &slot(typeof(System.Math));
                x23 = &slot(typeof(UnityEngine.Vector3));
                x24 = 0x3b06000;
                x26 = 0x2add000;
                x28 = 0x3b06000;
                goto L_1FE084C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            x22 = &slot(typeof(System.Math));
            x23 = &slot(typeof(UnityEngine.Vector3));
            x24 = 0x3b06000;
            x26 = 0x2add000;
            x28 = 0x3b06000;
            L_1FE084C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f10 = this.targetVector;
                f8 = MEM32(this + 0x100);
                f9 = MEM32(this + 0xFC);
                goto L_1FE0864;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f10 = this.targetVector;
            f8 = MEM32(this + 0x100);
            f9 = MEM32(this + 0xFC);
            L_1FE0864:
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_1FE0DAC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(this + 0x28));
            if (t2 == 0) {
                x0 = t2;
                goto L_1FE0DAC;
            }
            if (MEM64(t2 + 0x148) == 0) {
                x0 = t2;
                goto L_1FE0DAC;
            }
            t3 = UnityEngine.Time.get_deltaTime();
            if (MEM8(x28 + 0x70F) != 0) {
                f10 = MEM32(this + 0x100);
                f11 = MEM32(MEM64(t2 + 0x148) + 0x1C);
                f12 = (((f10 * f10) + (f9 * f9)) + (f8 * f8));
                f8 = t3;
                f9 = this.targetVector;
                goto L_1FE08C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x28 + 0x70F) = 1;
            f10 = MEM32(this + 0x100);
            f11 = MEM32(MEM64(t2 + 0x148) + 0x1C);
            f12 = (((f10 * f10) + (f9 * f9)) + (f8 * f8));
            f8 = t3;
            f9 = this.targetVector;
            L_1FE08C8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f12 = sqrt(f12);
                f8 = (f11 * f8);
                x0 = MEM64(x22);
                goto L_1FE08E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f12 = sqrt(f12);
            f8 = (f11 * f8);
            L_1FE08E0:
            if (sqrt(((f10 * f10) + (f9 * f9))) <= MEM32(x26 + 0xC54)) {
                f3 = (f12 - f8);
                goto L_1FE0AA0;
            }
            f0 = (f9 / ((f10 * f10) + (f9 * f9)));
            f1 = (f10 / sqrt(((f10 * f10) + (f9 * f9))));
            f3 = (f12 - f8);
            goto L_1FE0AD4;
            L_1FE0914:
            if (this.TractorTurret == 0) {
                x0 = this.TractorTurret;
                goto L_1FE0DAC;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.get_IsPullingUnit(this.TractorTurret);
            if ((t4 & 1) == 0) goto L_1FE0D7C;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM64(this + 0x60);
                goto L_1FE093C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM64(this + 0x60);
            L_1FE093C:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1FE0D7C;
            if (MEM64(this + 0x60) == 0) {
                x0 = t5;
                goto L_1FE0DAC;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x60) + 0x70);
                goto L_1FE096C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM64(MEM64(this + 0x60) + 0x70);
            L_1FE096C:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1FE0D7C;
            if (MEM64(this + 0x60) == 0) {
                x0 = t6;
                goto L_1FE0DAC;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0x60) + 0xC0);
                goto L_1FE099C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(MEM64(this + 0x60) + 0xC0);
            L_1FE099C:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_1FE0D7C;
            t8 = Pixelfactor.IP.Engine.ActiveTurret.get_UnitComponents(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_1FE0DAC;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(t8 + 0x100);
                goto L_1FE09D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(t8 + 0x100);
            L_1FE09D4:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) goto L_1FE0D7C;
            if (MEM64(this + 0x60) == 0) {
                x0 = MEM64(this + 0x60);
                goto L_1FE0DAC;
            }
            t10 = UnityEngine.Component.get_transform(MEM64(this + 0x60));
            if (t10 == 0) {
                x0 = t10;
                goto L_1FE0DAC;
            }
            UnityEngine.Transform.get_position(t10);
            t11 = UnityEngine.Component.get_transform(this);
            if (t11 == 0) {
                x0 = t11;
                goto L_1FE0DAC;
            }
            UnityEngine.Transform.get_position(t11);
            if (MEM8(x28 + 0x70F) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1FE0A50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x28 + 0x70F) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_1FE0A50:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f11 = (f10 - f13);
                f12 = (f9 - f12);
                f14 = (f8 - f11);
                goto L_1FE0A6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f11 = (f10 - f13);
            f12 = (f9 - f12);
            f14 = (f8 - f11);
            L_1FE0A6C:
            if (sqrt(((f11 * f11) + ((f14 * f14) + (f12 * f12)))) <= MEM32(x26 + 0xC54)) {
                f8 = sqrt(((f11 * f11) + ((f14 * f14) + (f12 * f12))));
                goto L_1FE0C0C;
            }
            f10 = (f12 / sqrt(((f11 * f11) + ((f14 * f14) + (f12 * f12)))));
            f11 = (f11 / sqrt(((f11 * f11) + ((f14 * f14) + (f12 * f12)))));
            f8 = sqrt(((f11 * f11) + ((f14 * f14) + (f12 * f12))));
            f9 = (f14 / sqrt(((f11 * f11) + ((f14 * f14) + (f12 * f12)))));
            goto L_1FE0C38;
            L_1FE0AA0:
            if (MEM8(x24 + 0x66F) != 0) goto L_1FE0AC4;
            local_0 = f3;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x24 + 0x66F) = 1;
            L_1FE0AC4:
            f0 = MEM64(MEM64(MEM64(x23) + 0xB8));
            f1 = MEM32(MEM64(MEM64(x23) + 0xB8) + 0x8);
            L_1FE0AD4:
            this.targetVector = (f0 * f3);
            MEM32(this + 0x100) = (f3 * f1);
            if (f3 >= 0) goto L_1FE0B24;
            Pixelfactor.IP.Engine.ActiveTractorTurret.OnCargoTractored(this); // tail call
            return;
            L_1FE0B24:
            if (this.tractorCargo == 0) goto L_1FE0DAC;
            if (MEM64(this.tractorCargo + 0x40) == 0) goto L_1FE0DAC;
            t12 = UnityEngine.Component.get_transform(this);
            if (t12 == 0) {
                x0 = t12;
                goto L_1FE0DAC;
            }
            t13 = UnityEngine.Transform.get_position(t12);
            if (MEM64(MEM64(this.tractorCargo + 0x40) + 0xC0) == 0) {
                x0 = t13;
                goto L_1FE0DAC;
            }
            UnityEngine.Rigidbody.MovePosition(MEM64(MEM64(this.tractorCargo + 0x40) + 0xC0), 0);
            if (MEM64(this + 0x78) == 0) goto L_1FE0DAC;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x78) + 0xC0);
                goto L_1FE0B90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM64(MEM64(this + 0x78) + 0xC0);
            L_1FE0B90:
            t14 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t14 & 1) == 0) goto L_1FE0D7C;
            if (this.tractorCargo == 0) {
                x0 = t14;
                goto L_1FE0DAC;
            }
            if (MEM64(this.tractorCargo + 0x40) == 0) {
                x0 = t14;
                goto L_1FE0DAC;
            }
            if (MEM64(this + 0x78) == 0) {
                x0 = t14;
                goto L_1FE0DAC;
            }
            if (MEM64(MEM64(this + 0x78) + 0xC0) == 0) {
                x0 = MEM64(MEM64(this + 0x78) + 0xC0);
                goto L_1FE0DAC;
            }
            t15 = UnityEngine.Rigidbody.get_velocity(MEM64(MEM64(this + 0x78) + 0xC0));
            if (MEM64(MEM64(this.tractorCargo + 0x40) + 0xC0) == 0) {
                x0 = t15;
                goto L_1FE0DAC;
            }
            UnityEngine.Rigidbody.set_velocity(MEM64(MEM64(this.tractorCargo + 0x40) + 0xC0), 0); // tail call
            return;
            L_1FE0C0C:
            if (MEM8(x24 + 0x66F) != 0) goto L_1FE0C28;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x24 + 0x66F) = 1;
            L_1FE0C28:
            f10 = MEM32(MEM64(MEM64(x23) + 0xB8) + 0x4);
            f11 = MEM32(MEM64(MEM64(x23) + 0xB8) + 0x8);
            f9 = MEM32(MEM64(MEM64(x23) + 0xB8));
            L_1FE0C38:
            if (MEM8(x27 + 0x7B8) != 0) goto L_1FE0C54;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x27 + 0x7B8) = 1;
            L_1FE0C54:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FE0C64;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FE0C64:
            if (MEM64(x19 + 0x28) == 0) {
                x0 = MEM64(x19 + 0x28);
                goto L_1FE0DAC;
            }
            t16 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(x19 + 0x28));
            if (t16 == 0) {
                x0 = t16;
                goto L_1FE0DAC;
            }
            if (MEM64(t16 + 0x148) == 0) {
                x0 = t16;
                goto L_1FE0DAC;
            }
            if (MEM64(x19 + 0x28) == 0) {
                x0 = MEM64(x19 + 0x28);
                goto L_1FE0DAC;
            }
            t17 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(x19 + 0x28));
            if (t17 == 0) {
                x0 = t17;
                goto L_1FE0DAC;
            }
            if (MEM64(t17 + 0x148) == 0) {
                x0 = t17;
                goto L_1FE0DAC;
            }
            if (f8 <= MEM32(MEM64(t16 + 0x148) + 0x28)) goto L_1FE0D7C;
            if (MEM64(x19 + 0x78) == 0) {
                x0 = t17;
                goto L_1FE0DAC;
            }
            if (MEM64(x19 + 0x60) == 0) {
                x0 = t17;
                goto L_1FE0DAC;
            }
            if (MEM64(MEM64(x19 + 0x78) + 0xC0) == 0) {
                x0 = MEM64(MEM64(x19 + 0x78) + 0xC0);
                goto L_1FE0DAC;
            }
            UnityEngine.Rigidbody.set_mass(MEM64(MEM64(x19 + 0x78) + 0xC0), 0);
            UnityEngine.Time.get_deltaTime();
            if (x21 == 0) goto L_1FE0DAC;
            t18 = Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.CalculateRelativeForceAndReduceCapacitor(x21, 0, 1, 0);
            if (x20 == 0) goto L_1FE0DAC;
            t19 = Pixelfactor.IP.Engine.ActiveUnit.get_UnitRigidBody(x20);
            if (t19 == 0) {
                x0 = t19;
                goto L_1FE0DAC;
            }
            UnityEngine.Rigidbody.AddForce(t19, 1, 0); // tail call
            return;
            L_1FE0D7C:
            return;
            L_1FE0DAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE0DB0 Offset: 0x1FE0DB0
        private void OnCargoTractored()
        {
            if (this.TractorTurret == 0) {
                x0 = this.TractorTurret;
                goto L_1FE0DDC;
            }
            Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.TractorInCargo(this.TractorTurret, this.tractorCargo);
            Pixelfactor.IP.Engine.ActiveTurret.set_FireState(this, 0); // tail call
            return;
            L_1FE0DDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE041C Offset: 0x1FE041C
        private void SetTargetVector()
        {
            if (this.tractorCargo == 0) {
                x0 = this.tractorCargo;
                goto L_1FE049C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.tractorCargo);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FE049C;
            }
            t2 = UnityEngine.GameObject.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FE049C;
            }
            UnityEngine.Transform.get_position(t2);
            t3 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FE049C;
            }
            UnityEngine.Transform.get_position(t3);
            this.targetVector = (f0 - f0);
            MEM64(this + 0x100) = (f1 - f1);
            MEM32(this + 0x100) = (f2 - f2);
            return;
            L_1FE049C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE0E60 Offset: 0x1FE0E60
        protected override Quaternion GenerateInaccuracy()
        {
            if (*(0x3B06670) != 0) {
                x0 = this;
                goto L_1FE0E84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            L_1FE0E84:
            return x0;
        }

        // RVA: 0x1FE0EA4 Offset: 0x1FE0EA4
        protected override bool DetectTargetUnitCollision(Unit unit, ref Vector3 vectorToTarget, out float distance, out Vector3 intersectPoint)
        {
            if (*(0x3B067B8) != 0) {
                x1 = unit;
                x19 = intersectPoint;
                x2 = vectorToTarget;
                x20 = distance;
                x21 = vectorToTarget;
                x22 = this;
                x23 = unit;
                x3 = distance;
                x4 = intersectPoint;
                goto L_1FE0EF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            L_1FE0EF4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = MEM32(vectorToTarget);
                f8 = MEM32(vectorToTarget + 0x8);
                f9 = MEM32(vectorToTarget + 0x4);
                x0 = typeof(System.Math);
                x24 = &slot(typeof(System.Math));
                goto L_1FE0F14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = MEM32(vectorToTarget);
            f8 = MEM32(vectorToTarget + 0x8);
            f9 = MEM32(vectorToTarget + 0x4);
            x24 = &slot(typeof(System.Math));
            L_1FE0F14:
            MEM32(distance) = sqrt((((f10 * f10) + (f9 * f9)) + (f8 * f8)));
            if (unit == 0) goto L_1FE10AC;
            if (*(0x3B0666F) != 0) {
                f9 = (MEM32(unit + 0x60) * *(0x2ADDBE0));
                x23 = 0x3b06000;
                goto L_1FE0F64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            f9 = (MEM32(unit + 0x60) * *(0x2ADDBE0));
            x23 = 0x3b06000;
            L_1FE0F64:
            MEM64(intersectPoint) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(intersectPoint + 0x8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (MEM32(this + 0x94) <= (MEM32(distance) - f9)) goto L_1FE102C;
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FE10AC;
            }
            UnityEngine.Transform.get_position(t1);
            local_0 = f1;
            local_8 = f0;
            if (*(0x3B0670F) != 0) {
                f10 = MEM64(vectorToTarget);
                f11 = MEM32(vectorToTarget + 0x8);
                f8 = f2;
                x25 = &slot(typeof(UnityEngine.Vector3));
                goto L_1FE0FE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = MEM64(vectorToTarget);
            f11 = MEM32(vectorToTarget + 0x8);
            f8 = f2;
            x25 = &slot(typeof(UnityEngine.Vector3));
            L_1FE0FE4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FE0FF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FE0FF8:
            if (sqrt(((f11 * f11) + f3)) <= *(0x2ADDC54)) goto L_1FE1034;
            f3 = (f10 / *(0x2ADDC54));
            f4 = (f11 / sqrt(((f11 * f11) + f3)));
            goto L_1FE1064;
            L_1FE102C:
            x0 = 0;
            goto L_1FE108C;
            L_1FE1034:
            if (MEM8(x23 + 0x66F) != 0) goto L_1FE1054;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x23 + 0x66F) = 1;
            L_1FE1054:
            f3 = MEM64(MEM64(MEM64(x25) + 0xB8));
            f4 = MEM32(MEM64(MEM64(x25) + 0xB8) + 0x8);
            L_1FE1064:
            MEM64(intersectPoint) = (f1 + (f3 * (MEM32(distance) - f9)));
            MEM32(intersectPoint + 0x8) = (f8 + (f4 * (MEM32(distance) - f9)));
            x0 = 1;
            L_1FE108C:
            return x0;
            L_1FE10AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE10B0 Offset: 0x1FE10B0
        public void .ctor()
        {
            if ((*(0x3B0B330) & 1) != 0) {
                x19 = this;
                goto L_1FE10DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ActiveLaserTurret));
            *(0x3B0B330) = 1;
            L_1FE10DC:
            if (*(0x3B0666F) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.ActiveLaserTurret));
                goto L_1FE1104;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.ActiveLaserTurret));
            L_1FE1104:
            this.targetVector = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x100) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FE1134;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FE1134:
            Pixelfactor.IP.Engine.ActiveLaserTurret.ctor(this); // tail call
            return;
        }
    }
}
