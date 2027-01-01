// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2144
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class LaserTurretComponent : TurretComponent
    {
        // ---- Fields ----
        private static DamageType damageType; // 0x0
        public LaserTurretClass LaserTurretClass; // 0x80

        // ---- Methods ----

        // RVA: 0x2124368 Offset: 0x2124368
        protected override ActiveTurret AddActiveTurretComponent(GameObject g)
        {
            if ((*(0x3B0BDA5) & 1) != 0) {
                x0 = this;
                x1 = g;
                x19 = this;
                x20 = g;
                goto L_2124398;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveLaserTurret>()));
            *(0x3B0BDA5) = 1;
            L_2124398:
            if (g == 0) goto L_21243D4;
            t1 = UnityEngine.GameObject.AddComponent<object>(g);
            if (t1 == 0) {
                x0 = t1;
                goto L_21243D4;
            }
            MEM64(t1 + 0xA0) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0xA0), this);
            return t1;
            L_21243D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21243D8 Offset: 0x21243D8
        protected override void InactiveFire(Unit target)
        {
            if ((*(0x3B0BDA6) & 1) != 0) {
                x1 = target;
                x19 = target;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_212441C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDA6) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_212441C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_212442C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_212442C:
            t1 = UnityEngine.Object.op_Inequality(target, 0);
            if ((t1 & 1) == 0) goto L_21244B0;
            if (this.LaserTurretClass == 0) {
                x0 = t1;
                goto L_21244C8;
            }
            t2 = UnityEngine.Random.Range(0, x1);
            if (MEM64(this + 0x40) == 0) goto L_21244C8;
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) {
                x0 = MEM64(MEM64(this + 0x40) + 0xF8);
                goto L_21244C8;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(this + 0x40) + 0xF8));
            if (t3 == 0) {
                x0 = t3;
                goto L_21244C8;
            }
            Pixelfactor.IP.Engine.UnitComponents.LaserTurretComponent.applyDamageInactive(this, target, x2); // tail call
            return;
            L_21244B0:
            return;
            L_21244C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2124508 Offset: 0x2124508
        private void applyDamageInactive(Unit target, float damage)
        {
            if ((*(0x3B0BDA7) & 1) != 0) {
                f8 = f0;
                x1 = target;
                x19 = this;
                x2 = damage;
                x20 = target;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2124590;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretComponent));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("Applying damage {0} to {1}" /* string literal */);
            *(0x3B0BDA7) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2124590:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21245A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21245A0:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretComponent));
                goto L_2124618;
            }
            local_8 = f8;
            il2cpp_helper_0xB0EA88(typeof(float));
            t2 = System.String.Format("Applying damage {0} to {1}" /* string literal */, x0, target);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t2;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretComponent));
                goto L_2124604;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t2;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretComponent));
            L_2124604:
            Pixelfactor.IP.LogWrapper.Log(x21, this, 3);
            L_2124618:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_212462C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_212462C:
            if (this.LaserTurretClass == 0) goto L_21247B8;
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_21247B8;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x14) = MEM32(this.LaserTurretClass + 0x140);
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x10) = f8;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = MEM32(this.LaserTurretClass + 0xF8);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_212466C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_212466C:
            if (*(0x3B07B16) != 0) goto L_212468C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_212468C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21246A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21246A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21247B8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21247B8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_21247B8;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x18) == 0) goto L_212479C;
            if (target == 0) goto L_21247B8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(target + 0x90);
                goto L_21246E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(target + 0x90);
            L_21246E4:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_212479C;
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_21247B8;
            }
            UnityEngine.Transform.get_position(t4);
            t5 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Faction(this);
            t6 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x19 = t6;
                x20 = MEM64(target + 0x90);
                x21 = t5;
                x8 = MEM64(x22);
                goto L_2124750;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x19 = t6;
            x20 = MEM64(target + 0x90);
            x21 = t5;
            x8 = MEM64(x22);
            L_2124750:
            t7 = UnityEngine.Random.Range(0, 6);
            if (x20 == 0) {
                x0 = t7;
                goto L_21247B8;
            }
            Pixelfactor.IP.Engine.DestructableUnit.ApplyDamage(x20, x21, x19, MEM64(MEM64(x8 + 0xB8)), 0, t7, 0);
            L_212479C:
            return;
            L_21247B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21247BC Offset: 0x21247BC
        public void .ctor()
        {
            MEM8(this + 0x20) = 1;
            MEM32(this + 0x30) = 0x3f800000;
            MEM32(this + 0x38) = 0x3f800000;
            MEM8(this + 0x48) = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21247DC Offset: 0x21247DC
        private static void .cctor()
        {
            if ((*(0x3B0BDA8) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.DamageType));
                goto L_2124818;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DamageType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretComponent));
            *(0x3B0BDA8) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.DamageType));
            L_2124818:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_212485C;
            Pixelfactor.IP.Engine.DamageType.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretComponent) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretComponent) + 0xB8), x0); // tail call
            return;
            L_212485C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
