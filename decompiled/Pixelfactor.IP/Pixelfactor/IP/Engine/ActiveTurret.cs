// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1407
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public abstract class ActiveTurret : MonoBehaviour
    {
        // ---- Fields ----
        private ActiveUnitComponents activeUnitComponents; // 0x18
        private int burstRoundsRemaining; // 0x20
        private EngineASX engine; // 0x28
        private AudioSource fireAudioSource; // 0x30
        private AudioSource fireLoopAudioSource; // 0x38
        private float firePrewarmStartTime; // 0x40
        private TurretFireState fireState; // 0x44
        public Quaternion LastFireInaccuracy; // 0x48
        protected float lastFireInitTime; // 0x58
        protected Unit lastFireTarget; // 0x60
        private float lastFireTime; // 0x68
        public TurretComponent TurretComponent; // 0x70
        protected Unit unit; // 0x78
        private ActiveTurret.FireStateChangedHandler FireStateChanged; // 0x80
        private ActiveTurret.FiredHandler Fired; // 0x88

        // ---- Methods ----

        // RVA: 0x1FE1144 Offset: 0x1FE1144
        public void add_FireStateChanged(ActiveTurret.FireStateChangedHandler value)
        {
            if ((*(0x3B0B331) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1FE1178;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ActiveTurret.FireStateChangedHandler));
            *(0x3B0B331) = 1;
            L_1FE1178:
            x20 = (this + 0x80);
            x21 = this.FireStateChanged;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.ActiveTurret.FireStateChangedHandler));
            L_1FE1184:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1FE11AC;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1FE11D8;
            }
            x8 = t1;
            L_1FE11AC:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1FE1184;
            }
            return;
            L_1FE11D8:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1FE11E0 Offset: 0x1FE11E0
        public void remove_FireStateChanged(ActiveTurret.FireStateChangedHandler value)
        {
            if ((*(0x3B0B332) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1FE1214;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ActiveTurret.FireStateChangedHandler));
            *(0x3B0B332) = 1;
            L_1FE1214:
            x20 = (this + 0x80);
            x21 = this.FireStateChanged;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.ActiveTurret.FireStateChangedHandler));
            L_1FE1220:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1FE1248;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1FE1274;
            }
            x8 = t1;
            L_1FE1248:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1FE1220;
            }
            return;
            L_1FE1274:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1FE127C Offset: 0x1FE127C
        public void add_Fired(ActiveTurret.FiredHandler value)
        {
            if ((*(0x3B0B333) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1FE12B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ActiveTurret.FiredHandler));
            *(0x3B0B333) = 1;
            L_1FE12B0:
            x20 = (this + 0x88);
            x21 = this.Fired;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.ActiveTurret.FiredHandler));
            L_1FE12BC:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1FE12E4;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1FE1310;
            }
            x8 = t1;
            L_1FE12E4:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1FE12BC;
            }
            return;
            L_1FE1310:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1FE1318 Offset: 0x1FE1318
        public void remove_Fired(ActiveTurret.FiredHandler value)
        {
            if ((*(0x3B0B334) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1FE134C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ActiveTurret.FiredHandler));
            *(0x3B0B334) = 1;
            L_1FE134C:
            x20 = (this + 0x88);
            x21 = this.Fired;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.ActiveTurret.FiredHandler));
            L_1FE1358:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1FE1380;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1FE13AC;
            }
            x8 = t1;
            L_1FE1380:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1FE1358;
            }
            return;
            L_1FE13AC:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1FE13B4 Offset: 0x1FE13B4
        public float get_MaxTargettingRange()
        {
            t1 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FE13D8;
            }
            return t1;
            L_1FE13D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE1458 Offset: 0x1FE1458
        public float get_LastFireTime()
        {
            return this;
        }

        // RVA: 0x1FE1460 Offset: 0x1FE1460
        public void set_LastFireTime(float value)
        {
            this.lastFireTime = f0;
            return;
        }

        // RVA: 0x1FE13DC Offset: 0x1FE13DC
        public TurretClass get_TurretClass()
        {
            if ((*(0x3B0B335) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FE1410;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B335) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FE1410:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TurretComponent;
                goto L_1FE1424;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TurretComponent;
            L_1FE1424:
            t1 = UnityEngine.Object.op_Implicit(x20);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1FE1448;
            }
            if (this.TurretComponent == 0) {
                x0 = 0;
                goto L_1FE1454;
            }
            x0 = MEM64(this.TurretComponent + 0x78);
            L_1FE1448:
            return x0;
            L_1FE1454:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDD7FC Offset: 0x1FDD7FC
        public bool get_IsFiring()
        {
            return (this.fireState != 0 ? 1 : 0);
        }

        // RVA: 0x1FE1468 Offset: 0x1FE1468
        public bool get_ParentUnitIsAlive()
        {
            if ((*(0x3B0B336) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FE149C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B336) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FE149C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1FE14B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.unit;
            L_1FE14B0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FE14DC;
            }
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1FE14F0;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(this.unit);
            x0 = t2;
            x8 = (t2 ^ 1);
            goto L_1FE14E0;
            L_1FE14DC:
            x8 = 0;
            L_1FE14E0:
            return (x8 & 1);
            L_1FE14F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE14F4 Offset: 0x1FE14F4
        public AudioSource get_LastFireAudioGameObject()
        {
            return this.fireAudioSource;
        }

        // RVA: 0x1FE14FC Offset: 0x1FE14FC
        public TurretFireState get_FireState()
        {
            return this.fireState;
        }

        // RVA: 0x1FDF884 Offset: 0x1FDF884
        protected void set_FireState(TurretFireState value)
        {
            L_1FDF884:
            if ((*(0x3B0B337) & 1) != 0) {
                x19 = x0;
                x21 = x1;
                goto L_1FDF8B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B337) = 1;
            x19 = x0;
            x21 = x1;
            L_1FDF8B8:
            if (MEM32(x19 + 0x44) == x21) goto L_1FDFB28;
            MEM32(x19 + 0x44) = x21;
            if (x21 == 0) {
                x20 = MEM32(x19 + 0x44);
                goto L_1FDFAD0;
            }
            if (x21 == 2) {
                x20 = MEM32(x19 + 0x44);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FDF96C;
            }
            if (x21 != 1) {
                x20 = MEM32(x19 + 0x44);
                goto L_1FDFAE4;
            }
            t1 = UnityEngine.Time.get_time();
            MEM32(x19 + 0x40) = t1;
            t2 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(x19);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FDFB38;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM32(x19 + 0x44);
                x21 = MEM64(t2 + 0xC8);
                goto L_1FDF914;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM32(x19 + 0x44);
            x21 = MEM64(t2 + 0xC8);
            L_1FDF914:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1FDFAE4;
            t4 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(x19);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FDFB38;
            }
            t5 = UnityEngine.Component.get_transform(x19);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FDFB38;
            }
            t6 = UnityEngine.Transform.get_position(t5);
            if (MEM64(x19 + 0x28) == 0) {
                x0 = t6;
                goto L_1FDFB38;
            }
            Pixelfactor.IP.Engine.EngineASX.PlayPooledAudioSource(MEM64(x19 + 0x28), MEM64(t4 + 0xC8), 0);
            goto L_1FDFAE4;
            L_1FDF96C:
            if (MEM64(x19 + 0x70) == 0) {
                x0 = MEM64(x19 + 0x70);
                goto L_1FDFB38;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.RemoveCharge(MEM64(x19 + 0x70));
            t7 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(x19);
            if (t7 == 0) {
                x0 = t7;
                goto L_1FDFB38;
            }
            if (MEM8(t7 + 0xF0) == 0) goto L_1FDF9F4;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x19 + 0x60);
                goto L_1FDF9A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x19 + 0x60);
            L_1FDF9A4:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) goto L_1FDFAD8;
            if (MEM64(x19 + 0x60) == 0) {
                x0 = t8;
                goto L_1FDFB38;
            }
            if (MEM64(x19 + 0x78) == 0) {
                x0 = t8;
                goto L_1FDFB38;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x19 + 0x60) + 0x20);
                x22 = MEM64(MEM64(x19 + 0x78) + 0x20);
                goto L_1FDF9E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(x19 + 0x60) + 0x20);
            x22 = MEM64(MEM64(x19 + 0x78) + 0x20);
            L_1FDF9E0:
            t9 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t9 & 1) == 0) goto L_1FDFAD8;
            L_1FDF9F4:
            t10 = UnityEngine.Time.get_time();
            MEM32(x19 + 0x68) = t10;
            if (MEM64(x19 + 0x78) == 0) goto L_1FDFB38;
            if (MEM8(MEM64(x19 + 0x78) + 0xB1) == 0) goto L_1FDFA40;
            t11 = Pixelfactor.IP.Engine.ActiveTurret.PlayFireSound(x19);
            MEM64(x19 + 0x30) = t11;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), t11);
            t12 = Pixelfactor.IP.Engine.ActiveTurret.PlayFireLoopSound(x19);
            MEM64(x19 + 0x38) = t12;
            IL2CPP_WRITE_BARRIER((x19 + 0x38), t12);
            L_1FDFA40:
            t13 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x228))(x19, MEM64(MEM64(x19) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM64(x19 + 0x48) = f0;
            MEM64(x19 + 0x50) = f1;
            MEM64(x19 + 0x50) = f2;
            MEM64(x19 + 0x58) = f3;
            MEM32(x19 + 0x20) = (MEM32(x19 + 0x20) - 1);
            if (MEM64(x19 + 0x70) == 0) {
                x0 = MEM64(x19 + 0x70);
                goto L_1FDFB38;
            }
            t14 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x70)) + 0x288))(MEM64(x19 + 0x70), MEM64(MEM64(MEM64(x19 + 0x70)) + 0x290), x2, x3, x4, x5, x6, x7);
            if ((t14 & 1) == 0) goto L_1FDFA9C;
            if (MEM64(x19 + 0x70) == 0) {
                x0 = MEM64(x19 + 0x70);
                goto L_1FDFB38;
            }
            t15 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x70)) + 0x2D8))(MEM64(x19 + 0x70), MEM64(MEM64(MEM64(x19 + 0x70)) + 0x2E0), x2, x3, x4, x5, x6, x7);
            L_1FDFA9C:
            t16 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x1F8))(x19, MEM64(x19 + 0x60), MEM64(MEM64(x19) + 0x200), x3, x4, x5, x6, x7);
            if (MEM64(x19 + 0x88) == 0) goto L_1FDFAE4;
            t17 = INDIRECT_CALL(MEM64(MEM64(x19 + 0x88) + 0x18))(MEM64(MEM64(x19 + 0x88) + 0x40), x19, MEM64(MEM64(x19 + 0x88) + 0x28), x3, x4, x5, x6, x7);
            goto L_1FDFAE4;
            L_1FDFAD0:
            MEM32(x19 + 0x20) = 0;
            goto L_1FDFAE4;
            L_1FDFAD8:
            Pixelfactor.IP.Engine.ActiveTurret.set_FireState(x19, 0);
            L_1FDFAE4:
            t18 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x218))(x19, x20, MEM64(MEM64(x19) + 0x220), x3, x4, x5, x6, x7);
            if (MEM64(x19 + 0x80) == 0) goto L_1FDFB28;
            goto MEM64(MEM64(x19 + 0x80) + 0x18); // indirect jump / switch
            L_1FDFB28:
            return;
            L_1FDFB38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE170C Offset: 0x1FE170C
        public float get_ChargedEnergyNormalized()
        {
            if (this.TurretComponent == 0) {
                x0 = this.TurretComponent;
                goto L_1FE1724;
            }
            return Pixelfactor.IP.Engine.UnitComponents.TurretComponent.get_ChargedEnergyNormalized(this.TurretComponent); // tail call
            L_1FE1724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE1728 Offset: 0x1FE1728
        public bool get_AutoFire()
        {
            if (this.TurretComponent == 0) {
                x0 = this;
                goto L_1FE1740;
            }
            return MEM8(this.TurretComponent + 0x58);
            L_1FE1740:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE1744 Offset: 0x1FE1744
        public void set_AutoFire(bool value)
        {
            if (this.TurretComponent == 0) {
                x0 = this.TurretComponent;
                x1 = value;
                goto L_1FE1760;
            }
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.set_AutoFire(this.TurretComponent, (value & 1)); // tail call
            return;
            L_1FE1760:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE1764 Offset: 0x1FE1764
        public ActiveUnitComponents get_ActiveUnitComponents()
        {
            return this.activeUnitComponents;
        }

        // RVA: 0x1FE176C Offset: 0x1FE176C
        public void set_ActiveUnitComponents(ActiveUnitComponents value)
        {
            if ((*(0x3B0B338) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FE17CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<NpcPilot>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveTurret>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveTurret>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B338) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FE17CC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x22 = this.activeUnitComponents;
                goto L_1FE17E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x18);
            x22 = this.activeUnitComponents;
            L_1FE17E4:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1FE1A14;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x20);
                goto L_1FE181C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x20);
            L_1FE181C:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1FE18A4;
            if (x22 == 0) {
                x0 = t2;
                goto L_1FE1A24;
            }
            if (MEM64(x22 + 0x18) == 0) {
                x0 = MEM64(x22 + 0x18);
                goto L_1FE1A24;
            }
            System.Collections.Generic.List<object>.Remove(MEM64(x22 + 0x18), this);
            t3 = UnityEngine.Component.GetComponent<object>(x22);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t3;
                goto L_1FE187C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t3;
            L_1FE187C:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1FE18A4;
            if (x21 == 0) {
                x0 = t4;
                goto L_1FE1A24;
            }
            Pixelfactor.IP.Engine.NpcPilot.NotifyTurretRemoved(x21, this);
            L_1FE18A4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1FE18B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1FE18B8:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1FE197C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1FE18E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1FE18E0:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x1 = 0;
                goto L_1FE190C;
            }
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                x1 = 0;
                goto L_1FE1A24;
            }
            t7 = Pixelfactor.IP.Engine.ActiveUnitComponents.get_Unit(MEM64(x20));
            x1 = t7;
            L_1FE190C:
            this.unit = x1;
            IL2CPP_WRITE_BARRIER((this + 0x78), x1);
            if (MEM64((this + 0x78) - 0x60) == 0) goto L_1FE1A24;
            if (MEM64(MEM64((this + 0x78) - 0x60) + 0x18) == 0) {
                x0 = MEM64(MEM64((this + 0x78) - 0x60) + 0x18);
                goto L_1FE1A24;
            }
            MEM32(MEM64(MEM64((this + 0x78) - 0x60) + 0x18) + 0x1C) = (MEM32(MEM64(MEM64((this + 0x78) - 0x60) + 0x18) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64((this + 0x78) - 0x60) + 0x18) + 0x10) == 0) {
                x0 = MEM64(MEM64((this + 0x78) - 0x60) + 0x18);
                goto L_1FE1A24;
            }
            if (MEM64(MEM64(MEM64((this + 0x78) - 0x60) + 0x18) + 0x18) >= MEM32(MEM64(MEM64(MEM64((this + 0x78) - 0x60) + 0x18) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64((this + 0x78) - 0x60) + 0x18);
                x20 = (this + 0x78);
                x9 = methodof(System.Collections.Generic.List<ActiveTurret>.Add());
                goto L_1FE1998;
            }
            MEM32(MEM64(MEM64((this + 0x78) - 0x60) + 0x18) + 0x18) = (MEM64(MEM64(MEM64((this + 0x78) - 0x60) + 0x18) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64((this + 0x78) - 0x60) + 0x18) + 0x10) + MEM64(MEM64(MEM64((this + 0x78) - 0x60) + 0x18) + 0x18)) + 0x20) = this;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64((this + 0x78) - 0x60) + 0x18) + 0x10) + MEM64(MEM64(MEM64((this + 0x78) - 0x60) + 0x18) + 0x18)) + 0x20), this);
            x20 = (this + 0x78);
            goto L_1FE19AC;
            L_1FE197C:
            this.unit = 0;
            IL2CPP_WRITE_BARRIER((this + 0x78), 0); // tail call
            return;
            L_1FE1998:
            System.Collections.Generic.List<object>.AddWithResize(x0, x19);
            L_1FE19AC:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1FE1A24;
            }
            t8 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(MEM64(x20));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t8;
                goto L_1FE19D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t8;
            L_1FE19D4:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) goto L_1FE1A14;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1FE1A24;
            }
            t10 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(MEM64(x20));
            if (t10 == 0) {
                x0 = t10;
                goto L_1FE1A24;
            }
            Pixelfactor.IP.Engine.NpcPilot.NotifyTurretAdded(t10, x19); // tail call
            return;
            L_1FE1A14:
            return;
            L_1FE1A24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE0DE0 Offset: 0x1FE0DE0
        public UnitComponentHolder get_UnitComponents()
        {
            if ((*(0x3B0B339) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FE0E14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B339) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FE0E14:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.activeUnitComponents;
                goto L_1FE0E28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.activeUnitComponents;
            L_1FE0E28:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1FE0E50;
            }
            if (this.activeUnitComponents == 0) {
                x0 = 0;
                goto L_1FE0E5C;
            }
            x0 = MEM64(this.activeUnitComponents + 0x20);
            L_1FE0E50:
            return x0;
            L_1FE0E5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE1A28 Offset: 0x1FE1A28
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x1FE1A30 Offset: 0x1FE1A30
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x1FDEA74 Offset: 0x1FDEA74
        public Sector get_Sector()
        {
            if (this.unit == 0) {
                x0 = this;
                goto L_1FDEA8C;
            }
            return MEM64(this.unit + 0x20);
            L_1FDEA8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDE9F4 Offset: 0x1FDE9F4
        public Faction get_Faction()
        {
            if ((*(0x3B0B33A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FDEA28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B33A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FDEA28:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1FDEA3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.unit;
            L_1FDEA3C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1FDEA64;
            }
            if (this.unit == 0) {
                x0 = 0;
                goto L_1FDEA70;
            }
            x0 = MEM64(this.unit + 0xA8);
            L_1FDEA64:
            return x0;
            L_1FDEA70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE1A38 Offset: 0x1FE1A38
        public override string ToString()
        {
            if ((*(0x3B0B33B) & 1) != 0) {
                x19 = this;
                x20 = &slot("[ActiveTurret {0}]" /* string literal */);
                goto L_1FE1A6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("[ActiveTurret {0}]" /* string literal */);
            *(0x3B0B33B) = 1;
            x20 = &slot("[ActiveTurret {0}]" /* string literal */);
            L_1FE1A6C:
            t1 = UnityEngine.Object.get_name(this);
            return System.String.Format(MEM64(x20), t1); // tail call
        }

        // RVA: 0x1FE1A94 Offset: 0x1FE1A94
        public void Init()
        {
            if ((*(0x3B0B33C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FE1AC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B33C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FE1AC8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FE1AD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FE1AD8:
            if (*(0x3B067FB) != 0) goto L_1FE1AF8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FE1AF8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FE1B0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FE1B0C:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x28), MEM64(MEM64(x0 + 0xB8) + 0x10));
            goto MEM64(MEM64(this) + 0x188); // indirect jump / switch
        }

        // RVA: 0x1FE1B38 Offset: 0x1FE1B38
        public bool IsTargetValid(Unit target)
        {
            if ((*(0x3B0B33D) & 1) != 0) {
                x1 = target;
                x19 = target;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FE1B74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B33D) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FE1B74:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FE1B84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FE1B84:
            t1 = UnityEngine.Object.op_Inequality(target, 0);
            if ((t1 & 1) == 0) goto L_1FE1C24;
            if (target == 0) {
                x0 = t1;
                goto L_1FE1C38;
            }
            if (MEM8(target + 0x30) == 0) goto L_1FE1C24;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.unit;
                goto L_1FE1BB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.unit;
            L_1FE1BB8:
            t2 = UnityEngine.Object.op_Inequality(target, x21);
            if ((t2 & 1) == 0) goto L_1FE1C24;
            if (this.unit == 0) {
                x0 = t2;
                goto L_1FE1C38;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(target + 0x20);
                x22 = MEM64(this.unit + 0x20);
                goto L_1FE1BEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(target + 0x20);
            x22 = MEM64(this.unit + 0x20);
            L_1FE1BEC:
            t3 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t3 & 1) == 0) goto L_1FE1C24;
            t4 = Pixelfactor.IP.Engine.ActiveTurret.get_Faction(this);
            return Pixelfactor.IP.Engine.Unit.IsTargettable(target, t4); // tail call
            L_1FE1C24:
            return 0;
            L_1FE1C38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE1C3C Offset: 0x1FE1C3C
        public void Update()
        {
            if ((*(0x3B0B33E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FE1C70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B33E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FE1C70:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.fireLoopAudioSource;
                goto L_1FE1C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.fireLoopAudioSource;
            L_1FE1C84:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FE1CC8;
            if (this.fireState == 2) goto L_1FE1CC8;
            t2 = UnityEngine.Time.get_time();
            if ((t2 - this.lastFireTime) <= ?) goto L_1FE1CC8;
            Pixelfactor.IP.Engine.ActiveTurret.CleanupFireLoopAudioSource(this);
            L_1FE1CC8:
            UnityEngine.Time.get_deltaTime();
            Pixelfactor.IP.Engine.ActiveTurret.UpdateFiring(this, x1);
            goto MEM64(MEM64(this) + 0x1D8); // indirect jump / switch
        }

        // RVA: 0x1FE2034 Offset: 0x1FE2034
        public bool IsReadyToFire(Unit target, bool ignoreFiringArc = False)
        {
            if ((*(0x3B0B33F) & 1) != 0) {
                x1 = target;
                x19 = target;
                x2 = ignoreFiringArc;
                x20 = ignoreFiringArc;
                x21 = this;
                goto L_1FE206C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B33F) = 1;
            L_1FE206C:
            if (this.fireState == 0) goto L_1FE2088;
            L_1FE2074:
            x0 = 0;
            L_1FE2078:
            return x0;
            L_1FE2088:
            t1 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FE20F4;
            }
            if (MEM8(t1 + 0xF0) == 0) goto L_1FE20EC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_1FE20B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_1FE20B4:
            t2 = UnityEngine.Object.op_Inequality(target, 0);
            if ((t2 & 1) == 0) goto L_1FE2074;
            goto MEM64(MEM64(this) + 0x178); // indirect jump / switch
            L_1FE20EC:
            x0 = 1;
            goto L_1FE2078;
            L_1FE20F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE20F8 Offset: 0x1FE20F8
        public bool Fire(Unit target)
        {
            if (this.fireState == 0) {
                x0 = this;
                x1 = target;
                goto L_1FE210C;
            }
            x0 = 0;
            goto L_1FE2114;
            L_1FE210C:
            Pixelfactor.IP.Engine.ActiveTurret.FireInternal(x0, target);
            x0 = 1;
            L_1FE2114:
            return x0;
        }

        // RVA: 0x1FE211C Offset: 0x1FE211C
        internal void FireInternal(Unit target)
        {
            this.lastFireTarget = target;
            IL2CPP_WRITE_BARRIER((this + 0x60), target);
            t1 = UnityEngine.Time.get_time();
            this.lastFireInitTime = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1E8))(this, MEM64(MEM64(this) + 0x1F0), x2, x3, x4, x5, x6, x7);
            this.burstRoundsRemaining = t2;
            Pixelfactor.IP.Engine.ActiveTurret.set_FireState(this, 1); // tail call
            return;
        }

        // RVA: 0x1FE215C Offset: 0x1FE215C
        public void ResetRecharge()
        {
            if (this.TurretComponent == 0) {
                x0 = this.TurretComponent;
                goto L_1FE2174;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.RemoveCharge(this.TurretComponent); // tail call
            return;
            L_1FE2174:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE2178 Offset: 0x1FE2178
        public virtual bool CanFireAt(Unit target, bool ignoreFiringArc = False)
        {
            if ((*(0x3B0B340) & 1) != 0) {
                x0 = this;
                x1 = target;
                x19 = this;
                x2 = ignoreFiringArc;
                x20 = target;
                x21 = ignoreFiringArc;
                goto L_1FE21B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B340) = 1;
            L_1FE21B0:
            if (target == 0) goto L_1FE2298;
            if (this.unit == 0) goto L_1FE2298;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(target + 0x20);
                x23 = MEM64(this.unit + 0x20);
                goto L_1FE21DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(target + 0x20);
            x23 = MEM64(this.unit + 0x20);
            L_1FE21DC:
            t1 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t1 & 1) == 0) goto L_1FE224C;
            if (MEM64(target + 0xE0) == 0) {
                x0 = t1;
                goto L_1FE2298;
            }
            if (MEM8(MEM64(target + 0xE0) + 0x68) == 0) goto L_1FE224C;
            t2 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FE2298;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x1C8))(t2, target, MEM64(MEM64(t2) + 0x1D0), x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FE2250;
            }
            if ((ignoreFiringArc & 1) != 0) {
                x0 = t3;
                goto L_1FE2250;
            }
            if (this.TurretComponent == 0) {
                x0 = this.TurretComponent;
                goto L_1FE2298;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.TurretComponent) + 0x178))(this.TurretComponent, MEM64(MEM64(this.TurretComponent) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FE2298;
            }
            if (MEM8(t4 + 0x5C) == 0) goto L_1FE2264;
            x0 = 1;
            goto L_1FE2250;
            L_1FE224C:
            x0 = 0;
            L_1FE2250:
            return (x0 & 1);
            L_1FE2264:
            t5 = UnityEngine.Component.get_transform(target);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FE2298;
            }
            UnityEngine.Transform.get_position(t5);
            if (this.TurretComponent == 0) {
                x0 = this.TurretComponent;
                goto L_1FE2298;
            }
            return Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsPositionInFiringArc(this.TurretComponent, 0); // tail call
            L_1FE2298:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE229C Offset: 0x1FE229C
        public bool IsPositionInFiringArc(Vector3 position)
        {
            if (this.TurretComponent == 0) {
                x0 = this.TurretComponent;
                x1 = position;
                goto L_1FE22B4;
            }
            return Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsPositionInFiringArc(this.TurretComponent, 0); // tail call
            L_1FE22B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDCE34 Offset: 0x1FDCE34
        public void CancelFiring()
        {
            Pixelfactor.IP.Engine.ActiveTurret.set_FireState(this, 0); // tail call
            return;
        }

        // RVA: 0x1FDCF48 Offset: 0x1FDCF48
        protected virtual void onInit()
        {
            return;
        }

        // RVA: 0x1FE22B8 Offset: 0x1FE22B8
        protected virtual void onDestroy()
        {
            return;
        }

        // RVA: 0x1FE22BC Offset: 0x1FE22BC
        protected virtual void OnNotEnoughEnergy()
        {
            Pixelfactor.IP.Engine.ActiveTurret.set_FireState(this, 0); // tail call
            return;
        }

        // RVA: 0x1FE06F4 Offset: 0x1FE06F4
        protected virtual void ApplyEnergyCostPerSecond(float elapsedTime)
        {
            t1 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FE0770;
            }
            if (this.unit == 0) {
                x0 = t1;
                goto L_1FE0770;
            }
            if (MEM64(this.unit + 0x88) == 0) {
                x0 = t1;
                goto L_1FE0770;
            }
            if (MEM64(MEM64(this.unit + 0x88) + 0xC0) == 0) {
                x0 = t1;
                goto L_1FE0770;
            }
            Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent.set_Charge(MEM64(MEM64(this.unit + 0x88) + 0xC0), 0);
            if ((MEM32(MEM64(MEM64(this.unit + 0x88) + 0xC0) + 0x58) - (MEM32(t1 + 0xB8) * f0)) <= 0) {
                x19 = this;
                goto L_1FE0758;
            }
            return;
            L_1FE0758:
            goto MEM64(MEM64(this) + 0x1A8); // indirect jump / switch
            L_1FE0770:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE22C4 Offset: 0x1FE22C4
        protected virtual void UpdateBurstCharge()
        {
            return;
        }

        // RVA: 0x1FDD7F8 Offset: 0x1FDD7F8
        protected virtual void update()
        {
            return;
        }

        // RVA: 0x1FDFCF8 Offset: 0x1FDFCF8
        protected virtual int GetFireBurstRounds()
        {
            return 1;
        }

        // RVA: 0x1FDE18C Offset: 0x1FDE18C
        protected virtual void fire(Unit target)
        {
            return;
        }

        // RVA: 0x1FE22C8 Offset: 0x1FE22C8
        protected virtual void onTargetChanged(Unit oldTarget, Unit newTarget)
        {
            return;
        }

        // RVA: 0x1FDF748 Offset: 0x1FDF748
        protected void FinishFiring()
        {
            if (this.fireState != 2) goto L_1FDF768;
            Pixelfactor.IP.Engine.ActiveTurret.set_FireState(this, (this.burstRoundsRemaining > 0 ? 3 : 0)); // tail call
            return;
            L_1FDF768:
            return;
        }

        // RVA: 0x1FDE1A8 Offset: 0x1FDE1A8
        protected virtual void OnFireStateChanged(TurretFireState oldFireState)
        {
            return;
        }

        // RVA: 0x1FE22CC Offset: 0x1FE22CC
        protected virtual Quaternion GenerateInaccuracy()
        {
            return Pixelfactor.IP.Engine.ActiveTurret.GenerateInaccuracyInternal(this, x1); // tail call
        }

        // RVA: 0x1FDCFF8 Offset: 0x1FDCFF8
        protected Quaternion GenerateInaccuracyInternal(float customInaccuracyMultiplier = 1)
        {
            if ((*(0x3B0B341) & 1) != 0) {
                f8 = f0;
                x1 = customInaccuracyMultiplier;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FDD03C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B341) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FDD03C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FDD04C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FDD04C:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_1FDD06C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_1FDD06C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FDD080;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FDD080:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FDD28C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FDD28C;
            if (MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2CC) == 0) goto L_1FDD23C;
            t1 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FDD28C;
            }
            if (MEM32(t1 + 0xE4) <= 0) {
                x0 = t1;
                goto L_1FDD23C;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f10 = MEM32(t1 + 0xE4);
                goto L_1FDD0C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f10 = MEM32(t1 + 0xE4);
            L_1FDD0C4:
            if (MEM8(x21 + 0xB16) != 0) goto L_1FDD0E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_1FDD0E0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FDD0F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FDD0F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FDD28C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FDD28C;
            if (this.TurretComponent == 0) {
                x0 = this.TurretComponent;
                goto L_1FDD28C;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_HealthNormalized(this.TurretComponent);
            if (t2 >= 0) {
                f11 = ?;
                f12 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x3D0);
                goto L_1FDD15C;
            }
            if (this.TurretComponent == 0) {
                x0 = this.TurretComponent;
                goto L_1FDD28C;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_NormalizedDamage(this.TurretComponent);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FDD28C;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FDD28C;
            }
            f11 = ?;
            f12 = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x3D0) + (t3 * MEM32(t4 + 0x3CC)));
            L_1FDD15C:
            t5 = UnityEngine.Random.get_value();
            t6 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_1FDD28C;
            }
            t7 = powf(t5, MEM32(t6 + 0xDC));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f9 = t7;
                goto L_1FDD194;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f9 = t7;
            L_1FDD194:
            if (MEM8(x21 + 0xB16) != 0) goto L_1FDD1B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_1FDD1B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FDD1C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FDD1C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FDD28C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FDD28C;
            t8 = UnityEngine.Random.Range(0, 2);
            t9 = UnityEngine.Random.get_value();
            t10 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            x0 = t10;
            goto L_1FDD274;
            L_1FDD23C:
            if (*(0x3B06670) != 0) goto L_1FDD25C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            L_1FDD25C:
            L_1FDD274:
            return x0;
            L_1FDD28C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE22D4 Offset: 0x1FE22D4
        public void SafeDestroy()
        {
            if ((*(0x3B0B342) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FE2308;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B342) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FE2308:
            Pixelfactor.IP.Engine.ActiveTurret.Cleanup(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FE2320;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FE2320:
            UnityEngine.Object.DestroyImmediate(this); // tail call
            return;
        }

        // RVA: 0x1FE235C Offset: 0x1FE235C
        private void OnDestroy()
        {
            Pixelfactor.IP.Engine.ActiveTurret.Cleanup(this); // tail call
            return;
        }

        // RVA: 0x1FE2334 Offset: 0x1FE2334
        private void Cleanup()
        {
            Pixelfactor.IP.Engine.ActiveTurret.set_FireState(this, 0);
            Pixelfactor.IP.Engine.ActiveTurret.set_ActiveUnitComponents(this, 0);
            Pixelfactor.IP.Engine.ActiveTurret.CleanUpAudioSources(this); // tail call
            return;
        }

        // RVA: 0x1FE1E78 Offset: 0x1FE1E78
        private void UpdateFiring(float elapsedTime)
        {
            if ((*(0x3B0B343) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = this;
                goto L_1FE1EAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B343) = 1;
            f8 = f0;
            L_1FE1EAC:
            if (this.fireState == 1) goto L_1FE1F1C;
            if (this.fireState == 3) goto L_1FE1F00;
            if (this.fireState != 2) goto L_1FE2008;
            t1 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FE2030;
            }
            if (MEM32(t1 + 0xB8) <= 0) goto L_1FE2008;
            goto MEM64(MEM64(this) + 0x1B8); // indirect jump / switch
            L_1FE1F00:
            goto MEM64(MEM64(this) + 0x1C8); // indirect jump / switch
            L_1FE1F1C:
            t2 = UnityEngine.Time.get_time();
            t3 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FE2030;
            }
            if (t2 <= (this.firePrewarmStartTime + MEM32(t3 + 0xD8))) goto L_1FE2008;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.lastFireTarget;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FE1F64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.lastFireTarget;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FE1F64:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) == 0) goto L_1FE1F8C;
            t5 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FE2030;
            }
            if (MEM8(t5 + 0xF0) != 0) goto L_1FE2018;
            L_1FE1F8C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.lastFireTarget;
                goto L_1FE1FA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.lastFireTarget;
            L_1FE1FA0:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1FE1FC4;
            t7 = Pixelfactor.IP.Engine.ActiveTurret.IsTargetValid(this, this.lastFireTarget);
            if ((t7 & 1) == 0) goto L_1FE2018;
            L_1FE1FC4:
            if (this.TurretComponent == 0) {
                x0 = this.TurretComponent;
                goto L_1FE2030;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(this.TurretComponent) + 0x288))(this.TurretComponent, MEM64(MEM64(this.TurretComponent) + 0x290), x2, x3, x4, x5, x6, x7);
            if ((t8 & 1) == 0) goto L_1FE1FFC;
            if (this.TurretComponent == 0) {
                x0 = this.TurretComponent;
                goto L_1FE2030;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(this.TurretComponent) + 0x2A8))(this.TurretComponent, MEM64(MEM64(this.TurretComponent) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if ((t9 & 1) == 0) goto L_1FE2018;
            L_1FE1FFC:
            goto L_1FE2020;
            L_1FE2008:
            return;
            L_1FE2018:
            L_1FE2020:
            Pixelfactor.IP.Engine.ActiveTurret.set_FireState(this, 0); // tail call
            return;
            L_1FE2030:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE1504 Offset: 0x1FE1504
        private AudioSource PlayFireSound()
        {
            if ((*(0x3B0B344) & 1) != 0) {
                x19 = this;
                goto L_1FE1530;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B344) = 1;
            L_1FE1530:
            t1 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FE15FC;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0xC0);
                goto L_1FE155C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t1 + 0xC0);
            L_1FE155C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x20 = 0;
                goto L_1FE15EC;
            }
            t3 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FE15FC;
            }
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FE15FC;
            }
            t5 = UnityEngine.Transform.get_position(t4);
            if (this.engine == 0) {
                x0 = t5;
                goto L_1FE15FC;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.PlayPooledAudioSource(this.engine, MEM64(t3 + 0xC0), 0);
            if (t6 == 0) {
                x0 = t6;
                goto L_1FE15FC;
            }
            t7 = UnityEngine.Component.get_transform(t6);
            t8 = UnityEngine.Component.get_transform(this);
            if (t7 == 0) {
                x0 = t8;
                goto L_1FE15FC;
            }
            UnityEngine.Transform.SetParent(t7, t8, 1);
            x20 = t6;
            L_1FE15EC:
            return x20;
            L_1FE15FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE1600 Offset: 0x1FE1600
        private AudioSource PlayFireLoopSound()
        {
            if ((*(0x3B0B345) & 1) != 0) {
                x19 = this;
                goto L_1FE162C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B345) = 1;
            L_1FE162C:
            t1 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FE1708;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0xD0);
                goto L_1FE1658;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t1 + 0xD0);
            L_1FE1658:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x20 = 0;
                goto L_1FE16F8;
            }
            t3 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FE1708;
            }
            if (MEM64(t3 + 0xD0) == 0) {
                x0 = MEM64(t3 + 0xD0);
                goto L_1FE1708;
            }
            t4 = UnityEngine.GameObject.get_gameObject(MEM64(t3 + 0xD0));
            t5 = UnityEngine.Component.get_transform(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FE1708;
            }
            t6 = UnityEngine.Transform.get_position(t5);
            if (this.engine == 0) {
                x0 = t6;
                goto L_1FE1708;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.PlayPooledAudioSource(this.engine, t4, 0);
            if (t7 == 0) {
                x0 = t7;
                goto L_1FE1708;
            }
            t8 = UnityEngine.Component.get_transform(t7);
            t9 = UnityEngine.Component.get_transform(this);
            if (t8 == 0) {
                x0 = t9;
                goto L_1FE1708;
            }
            UnityEngine.Transform.SetParent(t8, t9, 1);
            x20 = t7;
            L_1FE16F8:
            return x20;
            L_1FE1708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE2360 Offset: 0x1FE2360
        private void CleanUpAudioSources()
        {
            Pixelfactor.IP.Engine.ActiveTurret.CleanupAudioSource(this, this.fireAudioSource);
            MEM64((this + 0x30)) = 0;
            IL2CPP_WRITE_BARRIER((this + 0x30), 0);
            Pixelfactor.IP.Engine.ActiveTurret.CleanupFireLoopAudioSource(this); // tail call
            return;
        }

        // RVA: 0x1FE2398 Offset: 0x1FE2398
        private void CleanupAudioSource(AudioSource a)
        {
            if ((*(0x3B0B346) & 1) != 0) {
                x1 = a;
                x19 = a;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FE23D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B346) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FE23D4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FE23E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FE23E4:
            t1 = UnityEngine.Object.op_Inequality(a, 0);
            if ((t1 & 1) == 0) goto L_1FE2488;
            if (a == 0) {
                x0 = t1;
                goto L_1FE2498;
            }
            t2 = UnityEngine.Component.get_transform(a);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FE2498;
            }
            t3 = UnityEngine.Transform.get_parent(t2);
            t4 = UnityEngine.Component.get_transform(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t4;
                x21 = t3;
                goto L_1FE243C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t4;
            x21 = t3;
            L_1FE243C:
            t5 = UnityEngine.Object.op_Equality(x21, x20);
            if ((t5 & 1) == 0) goto L_1FE2488;
            UnityEngine.AudioSource.set_volume(a, 0);
            t6 = UnityEngine.Component.get_transform(a);
            if (t6 == 0) {
                x0 = t6;
                goto L_1FE2498;
            }
            UnityEngine.Transform.SetParent(t6, 0); // tail call
            return;
            L_1FE2488:
            return;
            L_1FE2498:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE1CF0 Offset: 0x1FE1CF0
        private void CleanupFireLoopAudioSource()
        {
            if ((*(0x3B0B347) & 1) != 0) {
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FE1D40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<FadeOutAudioSource>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.TryGetComponent<FadeOutAudioSource>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B347) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FE1D40:
            local_8 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = (this + 0x38);
                x21 = this.fireLoopAudioSource;
                goto L_1FE1D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = (this + 0x38);
            x21 = this.fireLoopAudioSource;
            L_1FE1D5C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1FE1E54;
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_1FE1E74;
            }
            t2 = UnityEngine.Component.get_transform(MEM64(x19));
            if (t2 == 0) {
                x0 = t2;
                goto L_1FE1E74;
            }
            t3 = UnityEngine.Transform.get_parent(t2);
            t4 = UnityEngine.Component.get_transform(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t4;
                x21 = t3;
                goto L_1FE1DB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t4;
            x21 = t3;
            L_1FE1DB4:
            t5 = UnityEngine.Object.op_Equality(x21, x20);
            if ((t5 & 1) == 0) goto L_1FE1E54;
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_1FE1E74;
            }
            t6 = UnityEngine.Component.get_gameObject(MEM64(x19));
            if (t6 == 0) {
                x0 = t6;
                goto L_1FE1E74;
            }
            t7 = UnityEngine.GameObject.TryGetComponent<object>(t6, (sp + 8));
            if ((t7 & 1) == 0) goto L_1FE1E0C;
            if (0 == 0) {
                x0 = 0;
                goto L_1FE1E74;
            }
            UnityEngine.Behaviour.set_enabled(0, 1);
            goto L_1FE1E34;
            L_1FE1E0C:
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_1FE1E74;
            }
            t8 = UnityEngine.Component.get_gameObject(MEM64(x19));
            if (t8 == 0) {
                x0 = t8;
                goto L_1FE1E74;
            }
            t9 = UnityEngine.GameObject.AddComponent<object>(t8);
            local_8 = t9;
            L_1FE1E34:
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_1FE1E74;
            }
            t10 = UnityEngine.Component.get_transform(MEM64(x19));
            if (t10 == 0) {
                x0 = t10;
                goto L_1FE1E74;
            }
            UnityEngine.Transform.SetParent(t10, 0);
            L_1FE1E54:
            MEM64(x19) = 0;
            IL2CPP_WRITE_BARRIER(x19, 0);
            return;
            L_1FE1E74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDD980 Offset: 0x1FDD980
        public Vector3 get_SectorPosition()
        {
            if (this.unit == 0) {
                x0 = this;
                goto L_1FDD9B8;
            }
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FDD9B8;
            }
            t2 = UnityEngine.Transform.get_position(t1);
            if (MEM64(this.unit + 0x20) == 0) {
                x0 = t2;
                goto L_1FDD9B8;
            }
            return Pixelfactor.IP.Engine.Sector.ToLocalPosition(MEM64(this.unit + 0x20), 0); // tail call
            L_1FDD9B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDF2D0 Offset: 0x1FDF2D0
        protected void .ctor()
        {
            if (*(0x3B06670) != 0) {
                x19 = this;
                goto L_1FDF2FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            L_1FDF2FC:
            this.LastFireInaccuracy = MEM64(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
