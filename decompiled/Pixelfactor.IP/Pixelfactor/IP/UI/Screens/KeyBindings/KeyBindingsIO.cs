// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.KeyBindings
// TypeDefIndex: 681
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.KeyBindings
{
    public static class KeyBindingsIO
    {
        // ---- Methods ----

        // RVA: 0x21EC890 Offset: 0x21EC890
        public static void LoadBindings()
        {
            if ((*(0x3B0C5A7) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21EC8C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C5A7) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21EC8C0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21EC8D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21EC8D0:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_21EC8F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_21EC8F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21EC904;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21EC904:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21EC9A0;
            t1 = UnityEngine.PlayerPrefs.GetString(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x310));
            t2 = System.String.IsNullOrEmpty(t1);
            if ((t2 & 1) == 0) {
                x19 = t1;
                goto L_21EC938;
            }
            return;
            L_21EC938:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21EC948;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21EC948:
            if (MEM8(x21 + 0xB16) != 0) goto L_21EC964;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_21EC964:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21EC978;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21EC978:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21EC9A0;
            UnityEngine.InputSystem.InputActionRebindingExtensions.LoadBindingOverridesFromJson(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18), x19, 1); // tail call
            return;
            L_21EC9A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EC9A4 Offset: 0x21EC9A4
        public static void SaveBindings()
        {
            if ((*(0x3B0C5A8) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21EC9D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C5A8) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21EC9D4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21EC9E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21EC9E4:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_21ECA04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_21ECA04:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21ECA18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21ECA18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21ECA88;
            t1 = UnityEngine.InputSystem.InputActionRebindingExtensions.SaveBindingOverridesAsJson(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18));
            if (MEM8(x21 + 0xB16) != 0) {
                x19 = t1;
                goto L_21ECA50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            x19 = t1;
            L_21ECA50:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21ECA64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21ECA64:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21ECA88;
            UnityEngine.PlayerPrefs.SetString(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x310), x19); // tail call
            return;
            L_21ECA88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
