// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 199
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public static class RectTransformExtensiosn
    {
        // ---- Methods ----

        // RVA: 0x1F97EA0 Offset: 0x1F97EA0
        public static void SetLeft(RectTransform rt, float left)
        {
            if (rt == 0) {
                x0 = rt;
                x1 = left;
                goto L_1F97ED4;
            }
            UnityEngine.RectTransform.get_offsetMin(rt);
            UnityEngine.RectTransform.set_offsetMin(rt, 0); // tail call
            return;
            L_1F97ED4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F97ED8 Offset: 0x1F97ED8
        public static void SetRight(RectTransform rt, float right)
        {
            if (rt == 0) {
                x0 = rt;
                x1 = right;
                goto L_1F97F0C;
            }
            UnityEngine.RectTransform.get_offsetMax(rt);
            UnityEngine.RectTransform.set_offsetMax(rt, 0); // tail call
            return;
            L_1F97F0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F97F10 Offset: 0x1F97F10
        public static void SetTop(RectTransform rt, float top)
        {
            if (rt == 0) {
                x0 = rt;
                x1 = top;
                goto L_1F97F44;
            }
            UnityEngine.RectTransform.get_offsetMax(rt);
            UnityEngine.RectTransform.set_offsetMax(rt, 0); // tail call
            return;
            L_1F97F44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F97F48 Offset: 0x1F97F48
        public static void SetBottom(RectTransform rt, float bottom)
        {
            if (rt == 0) {
                x0 = rt;
                x1 = bottom;
                goto L_1F97F7C;
            }
            UnityEngine.RectTransform.get_offsetMin(rt);
            UnityEngine.RectTransform.set_offsetMin(rt, 0); // tail call
            return;
            L_1F97F7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
