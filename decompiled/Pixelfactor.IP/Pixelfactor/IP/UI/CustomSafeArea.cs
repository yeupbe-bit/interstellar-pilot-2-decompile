// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 106
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class CustomSafeArea : MonoBehaviour
    {
        // ---- Fields ----
        public static CustomSafeArea.SimDevice Sim; // 0x0
        private Rect[] NSA_iPhoneX; // 0x18
        private Rect[] NSA_iPhoneXsMax; // 0x20
        private Rect[] NSA_Pixel3XL_LSL; // 0x28
        private Rect[] NSA_Pixel3XL_LSR; // 0x30
        private RectTransform Panel; // 0x38
        private Rect LastSafeArea; // 0x40
        private Vector2Int LastScreenSize; // 0x50
        private ScreenOrientation LastOrientation; // 0x58
        private bool ConformX; // 0x5C
        private bool ConformY; // 0x5D
        private bool Logging; // 0x5E

        // ---- Methods ----

        // RVA: 0x1E66810 Offset: 0x1E66810
        private void Start()
        {
            if ((*(0x3B0A409) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<RectTransform>()));
                goto L_1E66874;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<RectTransform>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot apply safe area - no RectTransform found on " /* string literal */);
            *(0x3B0A409) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<RectTransform>()));
            L_1E66874:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.Panel = t1;
            IL2CPP_WRITE_BARRIER((this + 0x38), t1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64((this + 0x38));
                goto L_1E668A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64((this + 0x38));
            L_1E668A8:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E66940;
            t3 = UnityEngine.Object.get_name(this);
            t4 = System.String.Concat("Cannot apply safe area - no RectTransform found on " /* string literal */, t3);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t4;
                goto L_1E66904;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t4;
            L_1E66904:
            UnityEngine.Debug.LogError(x20);
            t5 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t5;
                goto L_1E66934;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t5;
            L_1E66934:
            UnityEngine.Object.Destroy(x20);
            L_1E66940:
        }

        // RVA: 0x1E66A20 Offset: 0x1E66A20
        private void Update()
        {
            Pixelfactor.IP.UI.CustomSafeArea.RefreshIfRequired(this); // tail call
            return;
        }

        // RVA: 0x1E66954 Offset: 0x1E66954
        private void RefreshIfRequired()
        {
            Pixelfactor.IP.UI.CustomSafeArea.GetSafeArea(this);
            t1 = UnityEngine.Rect.op_Inequality(0, x1);
            if ((t1 & 1) != 0) {
                f10 = f2;
                f11 = f3;
                f8 = f0;
                f9 = f1;
                x19 = this;
                goto L_1E669D8;
            }
            t2 = UnityEngine.Screen.get_width();
            if (t2 != this.LastScreenSize) {
                f10 = f2;
                f11 = f3;
                f8 = f0;
                f9 = f1;
                goto L_1E669D8;
            }
            t3 = UnityEngine.Screen.get_height();
            if (t3 != MEM32(this + 0x54)) {
                f10 = f2;
                f11 = f3;
                f8 = f0;
                f9 = f1;
                goto L_1E669D8;
            }
            t4 = UnityEngine.Screen.get_orientation();
            if (t4 != this.LastOrientation) {
                f10 = f2;
                f11 = f3;
                f8 = f0;
                f9 = f1;
                goto L_1E669D8;
            }
            return;
            L_1E669D8:
            t5 = UnityEngine.Screen.get_width();
            this.LastScreenSize = t5;
            t6 = UnityEngine.Screen.get_height();
            MEM32(this + 0x54) = t6;
            t7 = UnityEngine.Screen.get_orientation();
            this.LastOrientation = t7;
            Pixelfactor.IP.UI.CustomSafeArea.ApplySafeArea(this, x1); // tail call
            return;
        }

        // RVA: 0x1E67154 Offset: 0x1E67154
        public void Refresh()
        {
            Pixelfactor.IP.UI.CustomSafeArea.GetSafeArea(this);
            t1 = UnityEngine.Screen.get_width();
            this.LastScreenSize = t1;
            t2 = UnityEngine.Screen.get_height();
            MEM32(this + 0x54) = t2;
            t3 = UnityEngine.Screen.get_orientation();
            this.LastOrientation = t3;
            Pixelfactor.IP.UI.CustomSafeArea.ApplySafeArea(this, x1); // tail call
            return;
        }

        // RVA: 0x1E66A24 Offset: 0x1E66A24
        private Rect GetSafeArea()
        {
            if ((*(0x3B0A40A) & 1) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1E66A68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A40A) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1E66A68:
            UnityEngine.Screen.get_safeArea();
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E66A88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E66A88:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_1E66AA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_1E66AA8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E66ABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E66ABC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E66CA8;
            t1 = UnityEngine.Screen.get_width();
            if (MEM8(x23 + 0xB16) != 0) {
                f8 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xB0);
                x19 = t1;
                goto L_1E66AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            f8 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xB0);
            x19 = t1;
            L_1E66AF4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E66B08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E66B08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E66CA8;
            t2 = UnityEngine.Screen.get_width();
            if (MEM8(x23 + 0xB16) != 0) {
                f9 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xB4);
                x20 = t2;
                goto L_1E66B40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            f9 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xB4);
            x20 = t2;
            L_1E66B40:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E66B54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E66B54:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E66CA8;
            t3 = UnityEngine.Screen.get_height();
            if (MEM8(x23 + 0xB16) != 0) {
                f10 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA8);
                x21 = t3;
                goto L_1E66B8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            f10 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xA8);
            x21 = t3;
            L_1E66B8C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E66BA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E66BA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E66CA8;
            t4 = UnityEngine.Screen.get_height();
            t5 = UnityEngine.Rect.get_x(sp);
            UnityEngine.Rect.set_x(sp, 0);
            t6 = UnityEngine.Rect.get_y(sp);
            UnityEngine.Rect.set_y(sp, 0);
            t7 = UnityEngine.Rect.get_width(sp);
            UnityEngine.Rect.set_width(sp, 0);
            t8 = UnityEngine.Rect.get_width(sp);
            UnityEngine.Rect.set_width(sp, 0);
            t9 = UnityEngine.Rect.get_height(sp);
            UnityEngine.Rect.set_height(sp, 0);
            t10 = UnityEngine.Rect.get_height(sp);
            UnityEngine.Rect.set_height(sp, 0);
            return x0;
            L_1E66CA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E66CAC Offset: 0x1E66CAC
        private void ApplySafeArea(Rect r)
        {
            local_10 = f0;
            local_18 = f1;
            local_18 = f2;
            local_20 = f3;
            if ((*(0x3B0A40B) & 1) != 0) {
                x0 = this;
                x1 = r;
                x20 = this;
                goto L_1E66D24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("New safe area applied to {0}: x={1}, y={2}, w={3}, h={4} on full extents w={5}, h={6}" /* string literal */);
            *(0x3B0A40B) = 1;
            L_1E66D24:
            this.LastSafeArea = f0;
            if (this.ConformX != 0) goto L_1E66D5C;
            UnityEngine.Rect.set_x((sp + 0x10), 0);
            t1 = UnityEngine.Screen.get_width();
            UnityEngine.Rect.set_width((sp + 0x10), 0);
            L_1E66D5C:
            if (this.ConformY != 0) goto L_1E66D8C;
            UnityEngine.Rect.set_y((sp + 0x10), 0);
            t2 = UnityEngine.Screen.get_height();
            UnityEngine.Rect.set_height((sp + 0x10), 0);
            L_1E66D8C:
            t3 = UnityEngine.Screen.get_width();
            if (t3 < 1) goto L_1E66E84;
            t4 = UnityEngine.Screen.get_height();
            if (t4 < 1) goto L_1E66E84;
            t5 = UnityEngine.Rect.get_position((sp + 0x10));
            t6 = UnityEngine.Rect.get_position((sp + 0x10));
            UnityEngine.Rect.get_size((sp + 0x10));
            t7 = UnityEngine.Screen.get_width();
            t8 = UnityEngine.Screen.get_height();
            t9 = UnityEngine.Screen.get_width();
            t10 = UnityEngine.Screen.get_height();
            if ((f0 / (float)(t7)) < 0) goto L_1E66E84;
            if ((f1 / (float)(t8)) < 0) goto L_1E66E84;
            if (((f0 + f0) / (float)(t9)) < 0) goto L_1E66E84;
            if (((f1 + f1) / (float)(t10)) < 0) goto L_1E66E84;
            if (this.Panel == 0) {
                x0 = this.Panel;
                goto L_1E67150;
            }
            UnityEngine.RectTransform.set_anchorMin(this.Panel, 0);
            if (this.Panel == 0) {
                x0 = this.Panel;
                goto L_1E67150;
            }
            UnityEngine.RectTransform.set_anchorMax(this.Panel, 0);
            L_1E66E84:
            if (this.Logging == 0) goto L_1E67120;
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            t11 = UnityEngine.Object.get_name(this);
            if (x0 == 0) {
                x0 = t11;
                goto L_1E67150;
            }
            if (t11 == 0) {
                x0 = t11;
                x19 = x0;
                x20 = t11;
                goto L_1E66ED0;
            }
            il2cpp_helper_0xB0EA84(t11);
            if (x0 == 0) goto L_1E67144;
            x19 = x0;
            x20 = t11;
            L_1E66ED0:
            if (MEM32(x19 + 0x18) == 0) goto L_1E67140;
            MEM64(x19 + 0x20) = x20;
            IL2CPP_WRITE_BARRIER((x19 + 0x20), x20);
            t12 = UnityEngine.Rect.get_x((sp + 0x10));
            local_5c = t12;
            il2cpp_helper_0xB0EA88(typeof(float));
            if (x0 == 0) {
                x20 = x0;
                x21 = &slot(typeof(float));
                goto L_1E66F28;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1E67144;
            x20 = x0;
            x21 = &slot(typeof(float));
            L_1E66F28:
            if (MEM32(x19 + 0x18) <= 1) goto L_1E67140;
            MEM64(x19 + 0x28) = x20;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), x20);
            t13 = UnityEngine.Rect.get_y((sp + 0x10));
            local_58 = t13;
            il2cpp_helper_0xB0EA88(MEM64(x21));
            if (x0 == 0) {
                x20 = x0;
                goto L_1E66F7C;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1E67144;
            x20 = x0;
            L_1E66F7C:
            if (MEM32(x19 + 0x18) <= 2) goto L_1E67140;
            MEM64(x19 + 0x30) = x20;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), x20);
            t14 = UnityEngine.Rect.get_width((sp + 0x10));
            local_c = t14;
            il2cpp_helper_0xB0EA88(MEM64(x21));
            if (x0 == 0) {
                x20 = x0;
                goto L_1E66FD0;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1E67144;
            x20 = x0;
            L_1E66FD0:
            if (MEM32(x19 + 0x18) <= 3) goto L_1E67140;
            MEM64(x19 + 0x38) = x20;
            IL2CPP_WRITE_BARRIER((x19 + 0x38), x20);
            t15 = UnityEngine.Rect.get_height((sp + 0x10));
            local_8 = t15;
            il2cpp_helper_0xB0EA88(MEM64(x21));
            if (x0 == 0) {
                x20 = x0;
                goto L_1E67024;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1E67144;
            x20 = x0;
            L_1E67024:
            if (MEM32(x19 + 0x18) <= 4) goto L_1E67140;
            MEM64(x19 + 0x40) = x20;
            IL2CPP_WRITE_BARRIER((x19 + 0x40), x20);
            t16 = UnityEngine.Screen.get_width();
            local_4 = t16;
            il2cpp_helper_0xB0EA88(typeof(int));
            if (x0 == 0) {
                x20 = x0;
                x21 = &slot(typeof(int));
                goto L_1E67080;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1E67144;
            x20 = x0;
            x21 = &slot(typeof(int));
            L_1E67080:
            if (MEM32(x19 + 0x18) <= 5) goto L_1E67140;
            MEM64(x19 + 0x48) = x20;
            IL2CPP_WRITE_BARRIER((x19 + 0x48), x20);
            t17 = UnityEngine.Screen.get_height();
            local_0 = t17;
            il2cpp_helper_0xB0EA88(MEM64(x21));
            if (x0 == 0) {
                x20 = x0;
                goto L_1E670D4;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1E67144;
            x20 = x0;
            L_1E670D4:
            if (MEM32(x19 + 0x18) <= 6) goto L_1E67140;
            MEM64(x19 + 0x50) = x20;
            IL2CPP_WRITE_BARRIER((x19 + 0x50), x20);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = &slot("New safe area applied to {0}: x={1}, y={2}, w={3}, h={4} on full extents w={5}, h={6}" /* string literal */);
                goto L_1E67110;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = &slot("New safe area applied to {0}: x={1}, y={2}, w={3}, h={4} on full extents w={5}, h={6}" /* string literal */);
            L_1E67110:
            UnityEngine.Debug.LogFormat(MEM64(x21), x19);
            L_1E67120:
            return;
            L_1E67140:
            il2cpp_helper_0xB0EBC8(x0);
            L_1E67144:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1E67150:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E671C0 Offset: 0x1E671C0
        public void .ctor()
        {
            if ((*(0x3B0A40C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Rect[]));
                goto L_1E671FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Rect[]));
            *(0x3B0A40C) = 1;
            x21 = &slot(typeof(UnityEngine.Rect[]));
            L_1E671FC:
            il2cpp_helper_0xB0E9F0(MEM64(x21));
            local_80 = 0;
            local_88 = 0;
            UnityEngine.Rect.ctor((sp + 0x80), 0, x2, x3, x4);
            if (x0 == 0) goto L_1E674B8;
            if (MEM32(x0 + 0x18) == 0) goto L_1E674B4;
            MEM64(x0 + 0x20) = 0;
            local_70 = 0;
            local_78 = 0;
            UnityEngine.Rect.ctor((sp + 0x70), 0, x2, x3, x4);
            if (MEM32(x0 + 0x18) <= 1) goto L_1E674B4;
            MEM64(x0 + 0x30) = 0;
            this.NSA_iPhoneX = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0E9F0(MEM64(x21));
            local_60 = 0;
            local_68 = 0;
            UnityEngine.Rect.ctor((sp + 0x60), 0, x2, x3, x4);
            if (x0 == 0) goto L_1E674B8;
            if (MEM32(x0 + 0x18) == 0) goto L_1E674B4;
            MEM64(x0 + 0x20) = 0;
            local_50 = 0;
            local_58 = 0;
            UnityEngine.Rect.ctor((sp + 0x50), 0, x2, x3, x4);
            if (MEM32(x0 + 0x18) <= 1) goto L_1E674B4;
            MEM64(x0 + 0x30) = 0;
            this.NSA_iPhoneXsMax = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0E9F0(MEM64(x21));
            local_40 = 0;
            local_48 = 0;
            UnityEngine.Rect.ctor((sp + 0x40), 0, x2, x3, x4);
            if (x0 == 0) goto L_1E674B8;
            if (MEM32(x0 + 0x18) == 0) goto L_1E674B4;
            MEM64(x0 + 0x20) = 0;
            local_30 = 0;
            local_38 = 0;
            UnityEngine.Rect.ctor((sp + 0x30), 0, x2, x3, x4);
            if (MEM32(x0 + 0x18) <= 1) goto L_1E674B4;
            MEM64(x0 + 0x30) = 0;
            this.NSA_Pixel3XL_LSL = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0E9F0(MEM64(x21));
            local_20 = 0;
            local_28 = 0;
            UnityEngine.Rect.ctor((sp + 0x20), 0, x2, x3, x4);
            if (x0 == 0) goto L_1E674B8;
            if (MEM32(x0 + 0x18) == 0) goto L_1E674B4;
            MEM64(x0 + 0x20) = 0;
            local_10 = 0;
            local_18 = 0;
            UnityEngine.Rect.ctor((sp + 0x10), 0, x2, x3, x4);
            if (MEM32(x0 + 0x18) <= 1) goto L_1E674B4;
            MEM64(x0 + 0x30) = 0;
            this.NSA_Pixel3XL_LSR = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            local_0 = 0;
            local_8 = 0;
            UnityEngine.Rect.ctor(sp, 0, x2, x3, x4);
            this.LastScreenSize = 0;
            this.LastOrientation = 5;
            this.LastSafeArea = 0;
            this.ConformX = 0x101;
            UnityEngine.MonoBehaviour.ctor(this);
            return;
            L_1E674B4:
            il2cpp_helper_0xB0EBC8(x0);
            L_1E674B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
