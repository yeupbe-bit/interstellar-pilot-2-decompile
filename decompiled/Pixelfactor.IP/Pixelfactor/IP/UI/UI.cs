// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 296
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public static class UI
    {
        // ---- Fields ----
        public const int buttonWidth = 400;
        public const int buttonHeight = 120;
        public const int screenBorder = 10;
        public const float preferredScreenWidth = 800;
        public const float preferredScreenHeight = 480;
        public const int UnityLeftButton = 0;
        public const int UnityMiddleButton = 2;
        public const int UnityRightButton = 1;

        // ---- Methods ----

        // RVA: 0x20B7B3C Offset: 0x20B7B3C
        public static bool get_IsMobileDevice()
        {
            t1 = UnityEngine.Application.get_platform();
            if (t1 == 8) goto L_20B7B60;
            t2 = UnityEngine.Application.get_platform();
            if (t2 != 11) goto L_20B7B68;
            L_20B7B60:
            x0 = 1;
            goto L_20B7B78;
            L_20B7B68:
            t3 = UnityEngine.Application.get_platform();
            x0 = (t3 == 0x14 ? 1 : 0);
            L_20B7B78:
            return x0;
        }

        // RVA: 0x20B7B80 Offset: 0x20B7B80
        public static bool get_TouchInputEnabled()
        {
            if ((*(0x3B0B9DD) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20B7BB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B9DD) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20B7BB0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20B7BC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20B7BC0:
            if (*(0x3B07B16) != 0) goto L_20B7BE0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20B7BE0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20B7BF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20B7BF4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20B7C4C;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x401) != 0) goto L_20B7C28;
            t1 = UnityEngine.Application.get_platform();
            if (t1 == 8) goto L_20B7C28;
            t2 = UnityEngine.Application.get_platform();
            if (t2 != 11) goto L_20B7C38;
            L_20B7C28:
            x0 = 1;
            L_20B7C2C:
            return x0;
            L_20B7C38:
            t3 = UnityEngine.Application.get_platform();
            x0 = (t3 == 0x14 ? 1 : 0);
            goto L_20B7C2C;
            L_20B7C4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B7C50 Offset: 0x20B7C50
        public static void QuitToMainMenu()
        {
            if ((*(0x3B0B9DE) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20B7C80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B9DE) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20B7C80:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20B7C90;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20B7C90:
            if (*(0x3B07B16) != 0) goto L_20B7CB0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20B7CB0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20B7CC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20B7CC4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20B7CE0;
            }
            Pixelfactor.IP.Engine.GameController.QuitToMainMenu(MEM64(MEM64(x0 + 0xB8) + 0x8)); // tail call
            return;
            L_20B7CE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
