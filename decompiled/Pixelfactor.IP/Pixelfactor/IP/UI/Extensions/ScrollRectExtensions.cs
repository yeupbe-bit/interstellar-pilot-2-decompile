// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Extensions
// TypeDefIndex: 905
// ============================================================================
namespace Pixelfactor.IP.UI.Extensions
{
    public static class ScrollRectExtensions
    {
        // ---- Methods ----

        // RVA: 0x1EB73A4 Offset: 0x1EB73A4
        public static void ResetScrollPosition(ScrollRect scrollRect)
        {
            if ((*(0x3B0A7A8) & 1) != 0) {
                x0 = scrollRect;
                x19 = scrollRect;
                goto L_1EB73D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7A8) = 1;
            L_1EB73D0:
            if (scrollRect == 0) goto L_1EB7450;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(scrollRect + 0x48);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EB73F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(scrollRect + 0x48);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EB73F0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EB740C;
            Pixelfactor.IP.UI.Extensions.UnityUIExtensions.ResetScrollValue(MEM64(scrollRect + 0x48));
            L_1EB740C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(scrollRect + 0x40);
                goto L_1EB7420;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(scrollRect + 0x40);
            L_1EB7420:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1EB7444;
            Pixelfactor.IP.UI.Extensions.UnityUIExtensions.ResetScrollValue(MEM64(scrollRect + 0x40)); // tail call
            return;
            L_1EB7444:
            return;
            L_1EB7450:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB748C Offset: 0x1EB748C
        public static void ScrollToPosition(ScrollRect scrollRect, float normalizedPosition)
        {
            if (scrollRect == 0) {
                x0 = scrollRect;
                x1 = normalizedPosition;
                goto L_1EB74E8;
            }
            if (MEM8(scrollRect + 0x21) == 0) {
                f8 = f0;
                f9 = ?;
                x19 = scrollRect;
                goto L_1EB74BC;
            }
            UnityEngine.UI.ScrollRect.set_verticalNormalizedPosition(scrollRect, 0);
            f8 = f0;
            f9 = ?;
            L_1EB74BC:
            if (MEM8(scrollRect + 0x20) == 0) goto L_1EB74DC;
            UnityEngine.UI.ScrollRect.set_horizontalNormalizedPosition(scrollRect, 0); // tail call
            return;
            L_1EB74DC:
            return;
            L_1EB74E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
