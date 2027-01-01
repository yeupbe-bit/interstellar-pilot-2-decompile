// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 122
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public static class ToggleExtensions
    {
        // ---- Methods ----

        // RVA: 0x1E6CE94 Offset: 0x1E6CE94
        public static void SetText(Toggle toggle, string text)
        {
            if ((*(0x3B0A455) & 1) != 0) {
                x0 = toggle;
                x1 = text;
                x19 = text;
                x20 = toggle;
                goto L_1E6CEE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<TextMeshProUGUI>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<Text>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A455) = 1;
            L_1E6CEE0:
            if (toggle == 0) goto L_1E6CFBC;
            t1 = UnityEngine.Component.GetComponentInChildren<object>(toggle);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E6CF18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E6CF18:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1E6CF44;
            if (x21 == 0) {
                x0 = t2;
                goto L_1E6CFBC;
            }
            goto L_1E6CF98;
            L_1E6CF44:
            t3 = UnityEngine.Component.GetComponentInChildren<object>(toggle);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t3;
                goto L_1E6CF70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t3;
            L_1E6CF70:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1E6CFAC;
            if (x20 == 0) {
                x0 = t4;
                goto L_1E6CFBC;
            }
            L_1E6CF98:
            goto MEM64(MEM64(x20) + 0x5E8); // indirect jump / switch
            L_1E6CFAC:
            return;
            L_1E6CFBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
