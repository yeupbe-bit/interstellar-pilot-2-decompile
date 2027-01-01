// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core
// TypeDefIndex: 2164
// ============================================================================
namespace Pixelfactor.IP.Engine.Core
{
    public class AutoSpectatorController : MonoBehaviour
    {
        // ---- Fields ----
        public AutoSpectator autoSpectator; // 0x18
        private Nullable<double> timeWhenNoPlayer; // 0x20
        public double DelayBeforeSpectate; // 0x30

        // ---- Methods ----

        // RVA: 0x212AA84 Offset: 0x212AA84
        private void Update()
        {
            t1 = Pixelfactor.IP.Engine.Core.AutoSpectatorController.GetShouldBeActive(this);
            if (this.autoSpectator == 0) {
                x0 = t1;
                goto L_212AAA8;
            }
            UnityEngine.Behaviour.set_enabled(this.autoSpectator, (t1 & 1)); // tail call
            return;
            L_212AAA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212AAAC Offset: 0x212AAAC
        public bool GetShouldBeActive()
        {
            if ((*(0x3B0BDF5) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_212AB1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDF5) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_212AB1C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_212AB30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_212AB30:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_212AD4C;
            if (MEM32(x0 + 0xE0) != 0) goto L_212AB48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_212AB48:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_212AB68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_212AB68:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_212AB7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_212AB7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_212ADB0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_212ABA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
            x23 = &slot(typeof(UnityEngine.Object));
            L_212ABA4:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_212AD4C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_212ABC8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_212ABC8:
            if (MEM8(x22 + 0x7FB) != 0) goto L_212ABE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_212ABE4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_212ABF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_212ABF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_212ADB0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_212AC18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
            L_212AC18:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_212AD68;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_212AC3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_212AC3C:
            if (MEM8(x22 + 0x7FB) != 0) goto L_212AC58;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_212AC58:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_212AC6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_212AC6C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_212ADB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_212ADB0;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x114) == 2) goto L_212AD4C;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x114) != 3) goto L_212ACF8;
            if (MEM32(x0 + 0xE0) != 0) goto L_212ACA0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_212ACA0:
            if (MEM8(x22 + 0x7FB) != 0) goto L_212ACBC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_212ACBC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_212ACD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_212ACD0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_212ADB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_212ADB0;
            }
            t3 = Pixelfactor.IP.Engine.WorldBase.get_RealTimeSinceLastStateChange(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t3 < 0) goto L_212AD4C;
            L_212ACF8:
            t4 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (this.timeWhenNoPlayer == 0) {
                f8 = t4;
                x20 = (this + 0x20);
                x21 = &slot(methodof(System.Nullable<double>..ctor()));
                goto L_212AD74;
            }
            if (MEM8((this + 0x20)) == 0) {
                f8 = t4;
                x8 = MEM8((this + 0x20));
                goto L_212AD98;
            }
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, methodof(System.Nullable<double>..ctor()));
            f0 = 0;
            f8 = t4;
            x8 = (0 != 0 ? 1 : 0);
            goto L_212AD9C;
            L_212AD4C:
            x0 = 0;
            L_212AD50:
            return x0;
            L_212AD68:
            this.timeWhenNoPlayer = 0;
            MEM64(this + 0x28) = 0;
            x0 = 0;
            goto L_212AD50;
            L_212AD74:
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, MEM64(x21));
            MEM64(x20) = 0;
            x0 = 0;
            goto L_212AD50;
            L_212AD98:
            f0 = 0;
            L_212AD9C:
            x0 = ((x8 ^ 1) | (f8 >= 0 ? 1 : 0));
            goto L_212AD50;
            L_212ADB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212ADB4 Offset: 0x212ADB4
        public void .ctor()
        {
            this.DelayBeforeSpectate = 0x3ff0000000000000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
