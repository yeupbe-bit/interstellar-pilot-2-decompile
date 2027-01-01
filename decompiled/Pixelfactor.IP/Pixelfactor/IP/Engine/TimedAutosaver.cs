// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1360
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class TimedAutosaver : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1FC1800 Offset: 0x1FC1800
        private void Update()
        {
            if ((*(0x3B0B241) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC1850;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.GetValueOrDefault()));
            *(0x3B0B241) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC1850:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FC1864;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FC1864:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FC1A9C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FC1888;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FC1888:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1FC18A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1FC18A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC18BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC18BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FC1AB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) == 0) goto L_1FC1AB0;
            if (MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) + 0x18) == 0) goto L_1FC1A9C;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FC18E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FC18E8:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1FC1908;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1FC1908:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FC191C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FC191C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC1AB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_1FC1AB0;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x114) != 1) goto L_1FC1A9C;
            if (MEM32(x0 + 0xE0) != 0) goto L_1FC1948;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1FC1948:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1FC1964;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1FC1964:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FC1978;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FC1978:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC1AB0;
            if (MEM8(x21 + 0x7FB) != 0) {
                f8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
                goto L_1FC19A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0x7FB) = 1;
            f8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            x0 = MEM64(x19);
            L_1FC19A4:
            if (MEM32(x0 + 0xE0) != 0) goto L_1FC19B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_1FC19B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FC1AB0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f9 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1D8);
                goto L_1FC19D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f9 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1D8);
            L_1FC19D4:
            if (MEM8(x22 + 0xB16) != 0) goto L_1FC19F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1FC19F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FC1A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FC1A04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FC1AB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) == 0) goto L_1FC1AB0;
            if ((f8 - f9) <= ((float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x140) + 0x28)) * 0x404e000000000000)) goto L_1FC1A9C;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FC1A48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FC1A48:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1FC1A64;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1FC1A64:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FC1A78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FC1A78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FC1AB0;
            }
            Pixelfactor.IP.Engine.EngineASX.AutoSaveIfPossible(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
            L_1FC1A9C:
            return;
            L_1FC1AB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC1AB4 Offset: 0x1FC1AB4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
