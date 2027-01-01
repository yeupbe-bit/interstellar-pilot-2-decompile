// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Extensions
// TypeDefIndex: 904
// ============================================================================
namespace Pixelfactor.IP.UI.Extensions
{
    public static class RectTransformExtensions
    {
        // ---- Methods ----

        // RVA: 0x1EB6D20 Offset: 0x1EB6D20
        public static void SetDefaultScale(RectTransform trans)
        {
            if (trans == 0) {
                x0 = trans;
                goto L_1EB6D38;
            }
            UnityEngine.Transform.set_localScale(trans, 0); // tail call
            return;
            L_1EB6D38:
            local_-10 = x30;
            IL2CPP_THROW_NULL_REFERENCE(trans);
        }

        // RVA: 0x1EB6D40 Offset: 0x1EB6D40
        public static void SetPivotAndAnchors(RectTransform trans, Vector2 aVec)
        {
            if (trans == 0) {
                x0 = trans;
                x1 = aVec;
                goto L_1EB6D90;
            }
            UnityEngine.RectTransform.set_pivot(trans, 0);
            UnityEngine.RectTransform.set_anchorMin(trans, 0);
            UnityEngine.RectTransform.set_anchorMax(trans, 0); // tail call
            return;
            L_1EB6D90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB6D94 Offset: 0x1EB6D94
        public static Vector2 GetSize(RectTransform trans)
        {
            local_8 = 0;
            local_10 = x30;
            local_0 = 0;
            if (trans == 0) {
                x0 = trans;
                goto L_1EB6DCC;
            }
            UnityEngine.RectTransform.get_rect(trans);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            t1 = UnityEngine.Rect.get_size(sp);
            return t1;
            L_1EB6DCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB6DD0 Offset: 0x1EB6DD0
        public static float GetWidth(RectTransform trans)
        {
            local_8 = 0;
            local_10 = x30;
            local_0 = 0;
            if (trans == 0) {
                x0 = trans;
                goto L_1EB6E08;
            }
            UnityEngine.RectTransform.get_rect(trans);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            UnityEngine.Rect.get_width(sp);
            return x0;
            L_1EB6E08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB6E0C Offset: 0x1EB6E0C
        public static float GetHeight(RectTransform trans)
        {
            local_8 = 0;
            local_10 = x30;
            local_0 = 0;
            if (trans == 0) {
                x0 = trans;
                goto L_1EB6E44;
            }
            UnityEngine.RectTransform.get_rect(trans);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            UnityEngine.Rect.get_height(sp);
            return x0;
            L_1EB6E44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB6E48 Offset: 0x1EB6E48
        public static void SetPositionOfPivot(RectTransform trans, Vector2 newPos)
        {
            if (trans == 0) {
                x0 = trans;
                x1 = newPos;
                goto L_1EB6E84;
            }
            UnityEngine.Transform.get_localPosition(trans);
            UnityEngine.Transform.set_localPosition(trans, 0); // tail call
            return;
            L_1EB6E84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB6E88 Offset: 0x1EB6E88
        public static void SetLeftBottomPosition(RectTransform trans, Vector2 newPos)
        {
            local_0 = 0;
            local_8 = 0;
            if (trans == 0) {
                x0 = trans;
                x1 = newPos;
                goto L_1EB6F54;
            }
            UnityEngine.RectTransform.get_pivot(trans);
            UnityEngine.RectTransform.get_rect(trans);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            t1 = UnityEngine.Rect.get_width(sp);
            UnityEngine.RectTransform.get_pivot(trans);
            UnityEngine.RectTransform.get_rect(trans);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            t2 = UnityEngine.Rect.get_height(sp);
            UnityEngine.Transform.get_localPosition(trans);
            UnityEngine.Transform.set_localPosition(trans, 0);
            return;
            L_1EB6F54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB6F58 Offset: 0x1EB6F58
        public static void SetLeftTopPosition(RectTransform trans, Vector2 newPos)
        {
            local_0 = 0;
            local_8 = 0;
            if (trans == 0) {
                x0 = trans;
                x1 = newPos;
                goto L_1EB702C;
            }
            UnityEngine.RectTransform.get_pivot(trans);
            UnityEngine.RectTransform.get_rect(trans);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            t1 = UnityEngine.Rect.get_width(sp);
            UnityEngine.RectTransform.get_pivot(trans);
            UnityEngine.RectTransform.get_rect(trans);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            t2 = UnityEngine.Rect.get_height(sp);
            UnityEngine.Transform.get_localPosition(trans);
            UnityEngine.Transform.set_localPosition(trans, 0);
            return;
            L_1EB702C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB7030 Offset: 0x1EB7030
        public static void SetRightBottomPosition(RectTransform trans, Vector2 newPos)
        {
            local_0 = 0;
            local_8 = 0;
            if (trans == 0) {
                x0 = trans;
                x1 = newPos;
                goto L_1EB7104;
            }
            UnityEngine.RectTransform.get_pivot(trans);
            UnityEngine.RectTransform.get_rect(trans);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            t1 = UnityEngine.Rect.get_width(sp);
            UnityEngine.RectTransform.get_pivot(trans);
            UnityEngine.RectTransform.get_rect(trans);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            t2 = UnityEngine.Rect.get_height(sp);
            UnityEngine.Transform.get_localPosition(trans);
            UnityEngine.Transform.set_localPosition(trans, 0);
            return;
            L_1EB7104:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB7108 Offset: 0x1EB7108
        public static void SetRightTopPosition(RectTransform trans, Vector2 newPos)
        {
            local_0 = 0;
            local_8 = 0;
            if (trans == 0) {
                x0 = trans;
                x1 = newPos;
                goto L_1EB71E0;
            }
            UnityEngine.RectTransform.get_pivot(trans);
            UnityEngine.RectTransform.get_rect(trans);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            t1 = UnityEngine.Rect.get_width(sp);
            UnityEngine.RectTransform.get_pivot(trans);
            UnityEngine.RectTransform.get_rect(trans);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            t2 = UnityEngine.Rect.get_height(sp);
            UnityEngine.Transform.get_localPosition(trans);
            UnityEngine.Transform.set_localPosition(trans, 0);
            return;
            L_1EB71E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB71E4 Offset: 0x1EB71E4
        public static void SetSize(RectTransform trans, Vector2 newSize)
        {
            local_0 = 0;
            local_8 = 0;
            if (trans == 0) {
                x0 = trans;
                x1 = newSize;
                goto L_1EB72EC;
            }
            UnityEngine.RectTransform.get_rect(trans);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            UnityEngine.Rect.get_size(sp);
            UnityEngine.RectTransform.get_offsetMin(trans);
            UnityEngine.RectTransform.get_pivot(trans);
            UnityEngine.RectTransform.get_pivot(trans);
            UnityEngine.RectTransform.set_offsetMin(trans, 0);
            UnityEngine.RectTransform.get_offsetMax(trans);
            UnityEngine.RectTransform.get_pivot(trans);
            UnityEngine.RectTransform.get_pivot(trans);
            UnityEngine.RectTransform.set_offsetMax(trans, 0);
            return;
            L_1EB72EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB72F0 Offset: 0x1EB72F0
        public static void SetSize(RectTransform trans, float width, float height)
        {
            Pixelfactor.IP.UI.Extensions.RectTransformExtensions.SetSize(trans, width); // tail call
            return;
        }

        // RVA: 0x1EB72F4 Offset: 0x1EB72F4
        public static void SetWidth(RectTransform trans, float newSize)
        {
            local_0 = 0;
            local_8 = 0;
            if (trans == 0) {
                x0 = trans;
                x1 = newSize;
                goto L_1EB7348;
            }
            UnityEngine.RectTransform.get_rect(trans);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            UnityEngine.Rect.get_size(sp);
            Pixelfactor.IP.UI.Extensions.RectTransformExtensions.SetSize(trans, x1);
            return;
            L_1EB7348:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB734C Offset: 0x1EB734C
        public static void SetHeight(RectTransform trans, float newSize)
        {
            local_0 = 0;
            local_8 = 0;
            if (trans == 0) {
                x0 = trans;
                x1 = newSize;
                goto L_1EB73A0;
            }
            UnityEngine.RectTransform.get_rect(trans);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            UnityEngine.Rect.get_size(sp);
            Pixelfactor.IP.UI.Extensions.RectTransformExtensions.SetSize(trans, x1);
            return;
            L_1EB73A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
