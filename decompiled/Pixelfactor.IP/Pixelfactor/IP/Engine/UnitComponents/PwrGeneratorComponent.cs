// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2152
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class PwrGeneratorComponent : ComponentBase
    {
        // ---- Fields ----
        public PwrGeneratorClass PwrGeneratorClass; // 0x50

        // ---- Methods ----

        // RVA: 0x212686C Offset: 0x212686C
        public override ComponentClass get_ComponentClass()
        {
            return this.PwrGeneratorClass;
        }

        // RVA: 0x2126874 Offset: 0x2126874
        public override bool RequiresRecharge()
        {
            if ((*(0x3B0BDC5) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21268A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDC5) = 1;
            L_21268A0:
            if (MEM64(this + 0x40) == 0) goto L_2126908;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(MEM64(this + 0x40) + 0xC0);
                goto L_21268C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(MEM64(this + 0x40) + 0xC0);
            L_21268C4:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_21268F8;
            if (x19 == 0) {
                x0 = t1;
                goto L_2126908;
            }
            if (MEM64(x19 + 0x50) == 0) {
                x0 = t1;
                goto L_2126908;
            }
            x0 = (MEM32(x19 + 0x58) < 0 ? 1 : 0);
            goto L_21268FC;
            L_21268F8:
            x0 = 0;
            L_21268FC:
            return x0;
            L_2126908:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212690C Offset: 0x212690C
        protected override void rechargeTick(float elapsedTime)
        {
            if ((*(0x3B0BDC6) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = elapsedTime;
                x20 = this;
                goto L_2126948;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BDC6) = 1;
            f8 = f0;
            L_2126948:
            if (MEM64(this + 0x40) == 0) goto L_2126AC4;
            if (this.PwrGeneratorClass == 0) goto L_2126AC4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f9 = MEM32(this.PwrGeneratorClass + 0x88);
                x19 = MEM64(MEM64(this + 0x40) + 0xC0);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2126978;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f9 = MEM32(this.PwrGeneratorClass + 0x88);
            x19 = MEM64(MEM64(this + 0x40) + 0xC0);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2126978:
            if (*(0x3B07B16) != 0) goto L_2126998;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2126998:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21269AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21269AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2126AC4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2126AC4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_2126AC4;
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_2126AC4;
            }
            if (MEM32(this + 0x38) >= 0) {
                f9 = ((f9 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xA4)) * f8);
                x0 = t1;
                goto L_2126A38;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_NormalizedDamage(this);
            if (MEM64(this + 0x40) == 0) goto L_2126AC4;
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) {
                x0 = MEM64(MEM64(this + 0x40) + 0xF8);
                goto L_2126AC4;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(this + 0x40) + 0xF8));
            if (t3 == 0) {
                x0 = t3;
                goto L_2126AC4;
            }
            if (MEM64(t3 + 0xC8) == 0) {
                x0 = t3;
                goto L_2126AC4;
            }
            f9 = (((f9 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xA4)) * f8) - (((f9 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xA4)) * f8) * (t2 * MEM32(MEM64(t3 + 0xC8) + 0x18))));
            x0 = t3;
            L_2126A38:
            if (x19 == 0) goto L_2126AC4;
            t4 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x178))(x19, MEM64(MEM64(x19) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_2126AC4;
            }
            if (MEM32(x19 + 0x38) >= 0) goto L_2126AA0;
            t5 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_NormalizedDamage(x19);
            if (MEM64(this + 0x40) == 0) goto L_2126AC4;
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) {
                x0 = MEM64(MEM64(this + 0x40) + 0xF8);
                goto L_2126AC4;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(this + 0x40) + 0xF8));
            if (t6 == 0) {
                x0 = t6;
                goto L_2126AC4;
            }
            if (MEM64(t6 + 0xC8) == 0) {
                x0 = t6;
                goto L_2126AC4;
            }
            f9 = (f9 - (f9 * (t5 * MEM32(MEM64(t6 + 0xC8) + 0x20))));
            L_2126AA0:
            Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent.set_Charge(x19, x1); // tail call
            return;
            L_2126AC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2126AC8 Offset: 0x2126AC8
        protected override void onAttachedToUnit(UnitComponentHolder unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_2126AE8;
            }
            MEM64(unit + 0x148) = this;
            IL2CPP_WRITE_BARRIER((unit + 0x148), this); // tail call
            return;
            L_2126AE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2126AEC Offset: 0x2126AEC
        protected override void onDetachedFromUnit(UnitComponentHolder unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_2126B08;
            }
            MEM64(unit + 0x148) = 0;
            IL2CPP_WRITE_BARRIER((unit + 0x148), 0); // tail call
            return;
            L_2126B08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2126B0C Offset: 0x2126B0C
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
