// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Extensions
// TypeDefIndex: 902
// ============================================================================
namespace Pixelfactor.IP.UI.Extensions
{
    public static class ButtonExtensions
    {
        // ---- Methods ----

        // RVA: 0x1EB6A40 Offset: 0x1EB6A40
        public static bool GetButtonActivated(Button button)
        {
            return 0;
        }

        // RVA: 0x1EB6A48 Offset: 0x1EB6A48
        public static void SetButtonActivated(Button button, bool activated)
        {
            return;
        }

        // RVA: 0x1EB6A4C Offset: 0x1EB6A4C
        public static void SetText(Button button, string text)
        {
            if ((*(0x3B0A7A6) & 1) != 0) {
                x0 = button;
                x1 = text;
                x19 = text;
                x20 = button;
                goto L_1EB6A98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<TextMeshProUGUI>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<Text>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7A6) = 1;
            L_1EB6A98:
            if (button == 0) goto L_1EB6B74;
            t1 = UnityEngine.Component.GetComponentInChildren<object>(button);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EB6AD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EB6AD0:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1EB6AFC;
            if (x21 == 0) {
                x0 = t2;
                goto L_1EB6B74;
            }
            goto L_1EB6B50;
            L_1EB6AFC:
            t3 = UnityEngine.Component.GetComponentInChildren<object>(button);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t3;
                goto L_1EB6B28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t3;
            L_1EB6B28:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1EB6B64;
            if (x20 == 0) {
                x0 = t4;
                goto L_1EB6B74;
            }
            L_1EB6B50:
            goto MEM64(MEM64(x20) + 0x5E8); // indirect jump / switch
            L_1EB6B64:
            return;
            L_1EB6B74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB6B78 Offset: 0x1EB6B78
        public static string GetText(Button button)
        {
            if ((*(0x3B0A7A7) & 1) != 0) {
                x0 = button;
                x19 = button;
                goto L_1EB6BC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<TextMeshProUGUI>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<Text>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            *(0x3B0A7A7) = 1;
            L_1EB6BC8:
            if (button == 0) goto L_1EB6CAC;
            t1 = UnityEngine.Component.GetComponentInChildren<object>(button);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EB6C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EB6C00:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1EB6C2C;
            if (x20 == 0) {
                x0 = t2;
                goto L_1EB6CAC;
            }
            goto L_1EB6C80;
            L_1EB6C2C:
            t3 = UnityEngine.Component.GetComponentInChildren<object>(button);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                goto L_1EB6C58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            L_1EB6C58:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) goto L_1EB6C8C;
            if (x19 == 0) {
                x0 = t4;
                goto L_1EB6CAC;
            }
            L_1EB6C80:
            goto MEM64(MEM64(x19) + 0x5D8); // indirect jump / switch
            L_1EB6C8C:
            return MEM64(MEM64(typeof(string) + 0xB8));
            L_1EB6CAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
