// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Assembly-CSharp.dll
// Namespace: UnityEngine.UI
// TypeDefIndex: 11347
// ============================================================================
namespace UnityEngine.UI
{
    public abstract class AbstractFlowLayoutGroup : LayoutGroup
    {
        // ---- Fields ----
        protected float m_Spacing; // 0x58
        protected float m_LineSpacing; // 0x5C
        protected bool m_ChildControlWidth; // 0x60
        protected bool m_ChildControlHeight; // 0x61
        protected bool m_ChildScaleWidth; // 0x62
        protected bool m_ChildScaleHeight; // 0x63
        protected bool m_ReverseArrangement; // 0x64

        // ---- Methods ----

        // RVA: 0xBAB610 Offset: 0xBAB610
        protected override void Awake()
        {
            if ((*(0x3B06662) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.UI.LayoutRebuilder));
                goto L_BAB644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.UI.LayoutRebuilder));
            *(0x3B06662) = 1;
            x20 = &slot(typeof(UnityEngine.UI.LayoutRebuilder));
            L_BAB644:
            UnityEngine.EventSystems.UIBehaviour.Awake(this);
            t1 = UnityEngine.UI.LayoutGroup.get_rectTransform(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_BAB674;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_BAB674:
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(x19); // tail call
            return;
        }

        // RVA: 0xBAB688 Offset: 0xBAB688
        public float get_spacing()
        {
            return this;
        }

        // RVA: 0xBAB690 Offset: 0xBAB690
        public void set_spacing(float value)
        {
            if ((*(0x3B06663) & 1) != 0) {
                f8 = f0;
                x1 = value;
                x19 = this;
                x20 = &slot(methodof(UnityEngine.UI.LayoutGroup.SetProperty<float>()));
                goto L_BAB6CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.UI.LayoutGroup.SetProperty<float>()));
            *(0x3B06663) = 1;
            f8 = f0;
            x20 = &slot(methodof(UnityEngine.UI.LayoutGroup.SetProperty<float>()));
            L_BAB6CC:
            UnityEngine.UI.LayoutGroup.SetProperty<float>(this, (this + 0x58), MEM64(x20)); // tail call
            return;
        }

        // RVA: 0xBAB6EC Offset: 0xBAB6EC
        public float get_lineSpacing()
        {
            return this;
        }

        // RVA: 0xBAB6F4 Offset: 0xBAB6F4
        public void set_lineSpacing(float value)
        {
            if ((*(0x3B06664) & 1) != 0) {
                f8 = f0;
                x1 = value;
                x19 = this;
                x20 = &slot(methodof(UnityEngine.UI.LayoutGroup.SetProperty<float>()));
                goto L_BAB730;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.UI.LayoutGroup.SetProperty<float>()));
            *(0x3B06664) = 1;
            f8 = f0;
            x20 = &slot(methodof(UnityEngine.UI.LayoutGroup.SetProperty<float>()));
            L_BAB730:
            UnityEngine.UI.LayoutGroup.SetProperty<float>(this, (this + 0x5c), MEM64(x20)); // tail call
            return;
        }

        // RVA: 0xBAB750 Offset: 0xBAB750
        public virtual Vector2 get_Spacing()
        {
            return this;
        }

        // RVA: 0xBAB758 Offset: 0xBAB758
        public bool get_childControlWidth()
        {
            return this.m_ChildControlWidth;
        }

        // RVA: 0xBAB760 Offset: 0xBAB760
        public void set_childControlWidth(bool value)
        {
            if ((*(0x3B06665) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x21 = &slot(methodof(UnityEngine.UI.LayoutGroup.SetProperty<bool>()));
                goto L_BAB79C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.UI.LayoutGroup.SetProperty<bool>()));
            *(0x3B06665) = 1;
            x21 = &slot(methodof(UnityEngine.UI.LayoutGroup.SetProperty<bool>()));
            L_BAB79C:
            UnityEngine.UI.LayoutGroup.SetProperty<bool>(this, (this + 0x60), (value & 1)); // tail call
            return;
        }

        // RVA: 0xBAB7BC Offset: 0xBAB7BC
        public bool get_childControlHeight()
        {
            return this.m_ChildControlHeight;
        }

        // RVA: 0xBAB7C4 Offset: 0xBAB7C4
        public void set_childControlHeight(bool value)
        {
            if ((*(0x3B06666) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x21 = &slot(methodof(UnityEngine.UI.LayoutGroup.SetProperty<bool>()));
                goto L_BAB800;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.UI.LayoutGroup.SetProperty<bool>()));
            *(0x3B06666) = 1;
            x21 = &slot(methodof(UnityEngine.UI.LayoutGroup.SetProperty<bool>()));
            L_BAB800:
            UnityEngine.UI.LayoutGroup.SetProperty<bool>(this, (this + 0x61), (value & 1)); // tail call
            return;
        }

        // RVA: 0xBAB820 Offset: 0xBAB820
        public bool get_childScaleWidth()
        {
            return this.m_ChildScaleWidth;
        }

        // RVA: 0xBAB828 Offset: 0xBAB828
        public void set_childScaleWidth(bool value)
        {
            if ((*(0x3B06667) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x21 = &slot(methodof(UnityEngine.UI.LayoutGroup.SetProperty<bool>()));
                goto L_BAB864;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.UI.LayoutGroup.SetProperty<bool>()));
            *(0x3B06667) = 1;
            x21 = &slot(methodof(UnityEngine.UI.LayoutGroup.SetProperty<bool>()));
            L_BAB864:
            UnityEngine.UI.LayoutGroup.SetProperty<bool>(this, (this + 0x62), (value & 1)); // tail call
            return;
        }

        // RVA: 0xBAB884 Offset: 0xBAB884
        public bool get_childScaleHeight()
        {
            return this.m_ChildScaleHeight;
        }

        // RVA: 0xBAB88C Offset: 0xBAB88C
        public void set_childScaleHeight(bool value)
        {
            if ((*(0x3B06668) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x21 = &slot(methodof(UnityEngine.UI.LayoutGroup.SetProperty<bool>()));
                goto L_BAB8C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.UI.LayoutGroup.SetProperty<bool>()));
            *(0x3B06668) = 1;
            x21 = &slot(methodof(UnityEngine.UI.LayoutGroup.SetProperty<bool>()));
            L_BAB8C8:
            UnityEngine.UI.LayoutGroup.SetProperty<bool>(this, (this + 0x63), (value & 1)); // tail call
            return;
        }

        // RVA: 0xBAB8E8 Offset: 0xBAB8E8
        public bool get_reverseArrangement()
        {
            return this.m_ReverseArrangement;
        }

        // RVA: 0xBAB8F0 Offset: 0xBAB8F0
        public void set_reverseArrangement(bool value)
        {
            if ((*(0x3B06669) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x21 = &slot(methodof(UnityEngine.UI.LayoutGroup.SetProperty<bool>()));
                goto L_BAB92C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.UI.LayoutGroup.SetProperty<bool>()));
            *(0x3B06669) = 1;
            x21 = &slot(methodof(UnityEngine.UI.LayoutGroup.SetProperty<bool>()));
            L_BAB92C:
            UnityEngine.UI.LayoutGroup.SetProperty<bool>(this, (this + 0x64), (value & 1)); // tail call
            return;
        }

        // RVA: 0xBAB94C Offset: 0xBAB94C
        protected void CalcAlongAxis(int axis, bool isVertical)
        {
            if ((*(0x3B0666A) & 1) != 0) {
                x19 = axis;
                x2 = isVertical;
                x20 = this;
                x23 = isVertical;
                goto L_BAB9B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<RectTransform>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<RectTransform>.get_Item()));
            *(0x3B0666A) = 1;
            L_BAB9B0:
            local_40 = 0;
            local_48 = 0;
            local_30 = 0;
            local_38 = 0;
            local_28 = 0;
            t1 = UnityEngine.UI.LayoutGroup.get_rectTransform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_BABDD4;
            }
            t2 = UnityEngine.RectTransform.get_rect(t1);
            local_40 = f0;
            local_48 = f1;
            local_48 = f2;
            local_50 = f3;
            UnityEngine.Rect.get_size((sp + 0x40));
            if (axis >= 2) goto L_BABEBC;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_BABDD4;
            }
            if (axis == 0) {
                x0 = MEM64(this + 0x18);
                x1 = 0;
                goto L_BABA08;
            }
            UnityEngine.RectOffset.get_vertical(MEM64(this + 0x18));
            goto L_BABA0C;
            L_BABA08:
            UnityEngine.RectOffset.get_horizontal(x0);
            L_BABA0C:
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_BABDD4;
            }
            if (axis == 0) {
                x0 = MEM64(this + 0x18);
                x1 = 0;
                goto L_BABA24;
            }
            t3 = UnityEngine.RectOffset.get_vertical(MEM64(this + 0x18));
            x0 = t3;
            goto L_BABA28;
            L_BABA24:
            t4 = UnityEngine.RectOffset.get_horizontal(x0);
            x0 = t4;
            L_BABA28:
            if (MEM64(this + 0x50) == 0) {
                x28 = (axis == 1 ? 1 : 0);
                goto L_BABDD4;
            }
            t5 = UnityEngine.UI.LayoutGroup.get_rectTransform(this);
            if (t5 == 0) {
                x0 = t5;
                x28 = (axis == 1 ? 1 : 0);
                goto L_BABDD4;
            }
            t6 = UnityEngine.RectTransform.get_rect(t5);
            local_40 = f0;
            local_48 = f1;
            local_48 = f2;
            local_50 = f3;
            UnityEngine.Rect.get_size((sp + 0x40));
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                x28 = (axis == 1 ? 1 : 0);
                goto L_BABDD4;
            }
            if (axis == 0) {
                f8 = (axis != 0 ? f0 : f1);
                x0 = MEM64(this + 0x18);
                x1 = 0;
                x21 = (axis == 0 ? 1 : 0);
                x24 = x0;
                x25 = MEM8(this[(axis != 0 ? (0x60 + 1) : 0x60)]);
                x26 = MEM8(this[(axis != 0 ? (0x62 + 1) : 0x62)]);
                x28 = (axis == 1 ? 1 : 0);
                goto L_BABAAC;
            }
            t7 = UnityEngine.RectOffset.get_horizontal(MEM64(this + 0x18));
            f8 = (axis != 0 ? f0 : f1);
            x0 = t7;
            x21 = (axis == 0 ? 1 : 0);
            x24 = x0;
            x25 = MEM8(this[(axis != 0 ? (0x60 + 1) : 0x60)]);
            x26 = MEM8(this[(axis != 0 ? (0x62 + 1) : 0x62)]);
            x28 = (axis == 1 ? 1 : 0);
            goto L_BABAB0;
            L_BABAAC:
            t8 = UnityEngine.RectOffset.get_vertical(x0);
            x0 = t8;
            L_BABAB0:
            local_24 = MEM8(this[(axis == 0 ? (0x62 + 1) : 0x62)]);
            if (this.m_ReverseArrangement == 0) {
                x0 = MEM64(this + 0x50);
                x8 = x0;
                x9 = this.m_ReverseArrangement;
                goto L_BABAE8;
            }
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                goto L_BABDD4;
            }
            x0 = MEM64(this + 0x50);
            x22 = (MEM32(MEM64(this + 0x50) + 0x18) - 1);
            x8 = x0;
            x9 = this.m_ReverseArrangement;
            goto L_BABAF4;
            L_BABAE8:
            if (x0 == 0) goto L_BABDD4;
            x22 = 0;
            L_BABAF4:
            if ((x9 == 0 ? (x22 < x29 ? 1 : 0) : (x22 >= x29 ? 1 : 0)) != 1) {
                f11 = (float)(x24);
                x28 = (x28 ^ isVertical);
                goto L_BABDD8;
            }
            if (x0 == 0) {
                f11 = (float)(x24);
                x28 = (x28 ^ isVertical);
                goto L_BABDD4;
            }
            local_20 = 0;
            local_18 = (f8 - (float)(x8));
            local_20 = 0;
            local_14 = (float)(x24);
            f11 = (float)(x24);
            f12 = 0;
            f13 = ?;
            f14 = (float)(x24);
            f15 = (float)(x24);
            f8 = 0;
            f9 = 0;
            x27 = (x9 != 0 ? -1 : 1);
            x28 = (x28 ^ isVertical);
            L_BABB54:
            t9 = System.Collections.Generic.List<object>.get_Item(x0, x22);
            UnityEngine.UI.AbstractFlowLayoutGroup.GetChildSizes(t9, t9, axis, (x25 != 0 ? 1 : 0), 0, (sp + 0x3c), (sp + 0x38), (sp + 0x34));
            UnityEngine.UI.AbstractFlowLayoutGroup.GetChildSizes(x0, t9, x21, (x25 != 0 ? 1 : 0), 0, (sp + 0x30), (sp + 0x2c), (sp + 0x28));
            if (x26 == 0) {
                x23 = t9;
                goto L_BABBE4;
            }
            if (t9 == 0) goto L_BABDD4;
            t10 = UnityEngine.Transform.get_localScale(t9);
            if (axis == 0) {
                x0 = t10;
                x23 = t9;
                goto L_BABC10;
            }
            if (axis == 2) {
                x0 = t10;
                x23 = t9;
                goto L_BABC0C;
            }
            if (axis != 1) goto L_BABE7C;
            f0 = f1;
            x0 = t10;
            x23 = t9;
            goto L_BABC10;
            L_BABBE4:
            if ((x28 & 1) != 0) {
                f1 = local_3c;
                goto L_BABC30;
            }
            f1 = local_3c;
            L_BABBEC:
            f14 = (f14 + (this.m_Spacing + 0));
            f15 = (f15 + (f1 + this.m_Spacing));
            f8 = (f8 + local_34);
            goto L_BABDA8;
            L_BABC0C:
            f0 = f2;
            L_BABC10:
            local_38 = (f0 * 0);
            local_40 = (f0 * local_3c);
            local_34 = (f0 * local_34);
            if ((x28 & 1) == 0) {
                f1 = (f0 * local_3c);
                goto L_BABBEC;
            }
            f1 = (f0 * local_3c);
            L_BABC30:
            if (x23 == 0) goto L_BABDD4;
            UnityEngine.RectTransform.get_sizeDelta(x23);
            if (MEM8(this[(axis == 0 ? (0x62 + 1) : 0x62)]) == 0) {
                f0 = f13;
                f10 = (axis != 0 ? f0 : f1);
                f14 = (((f0 * 0) + f11) > f14 ? ((f0 * 0) + f11) : f14);
                f15 = ((f1 + f11) > f15 ? (f1 + f11) : f15);
                f8 = ((f0 * local_34) > f8 ? (f0 * local_34) : f8);
                goto L_BABC8C;
            }
            UnityEngine.Transform.get_localScale(x23);
            f0 = (axis != 0 ? f0 : f1);
            f10 = (axis != 0 ? f0 : f1);
            f14 = (((f0 * 0) + f11) > f14 ? ((f0 * 0) + f11) : f14);
            f15 = ((f1 + f11) > f15 ? (f1 + f11) : f15);
            f8 = ((f0 * local_34) > f8 ? (f0 * local_34) : f8);
            L_BABC8C:
            if ((f9 + (f10 * f0)) <= (f8 - (float)(x8))) {
                f10 = (f9 + (f10 * f0));
                x0 = x23;
                x1 = 0;
                goto L_BABCC0;
            }
            UnityEngine.RectTransform.get_sizeDelta(x23);
            if (axis == 0) goto L_BABCD8;
            if (axis != 1) goto L_BABEBC;
            f9 = f1;
            goto L_BABCDC;
            L_BABCC0:
            t11 = UnityEngine.RectTransform.get_sizeDelta(x0);
            if (axis == 0) {
                x0 = t11;
                goto L_BABD08;
            }
            if (axis != 1) goto L_BABEBC;
            f9 = f1;
            x0 = t11;
            goto L_BABD0C;
            L_BABCD8:
            f9 = f0;
            L_BABCDC:
            if (x26 == 0) {
                f10 = f13;
                f11 = f13;
                goto L_BABD44;
            }
            UnityEngine.Transform.get_localScale(x23);
            if (axis == 0) {
                f11 = f13;
                goto L_BABD40;
            }
            if (axis != 1) goto L_BABE7C;
            f10 = f1;
            f11 = f13;
            goto L_BABD44;
            L_BABD08:
            f9 = f0;
            L_BABD0C:
            if (x26 == 0) {
                f0 = f13;
                goto L_BABD30;
            }
            t12 = UnityEngine.Transform.get_localScale(x23);
            if (axis == 0) {
                x0 = t12;
                goto L_BABD30;
            }
            if (axis != 1) goto L_BABE7C;
            f0 = f1;
            x0 = t12;
            L_BABD30:
            f12 = ((f9 * f0) > f12 ? (f9 * f0) : f12);
            goto L_BABDA0;
            L_BABD40:
            f10 = f0;
            L_BABD44:
            local_20 = (0 + 1);
            t13 = UnityEngine.RectTransform.get_sizeDelta(x23);
            if (MEM8(this[(axis == 0 ? (0x62 + 1) : 0x62)]) == 0) {
                f0 = f11;
                f13 = (axis != 0 ? f0 : f1);
                x0 = t13;
                goto L_BABD84;
            }
            t14 = UnityEngine.Transform.get_localScale(x23);
            f0 = (axis != 0 ? f0 : f1);
            f13 = (axis != 0 ? f0 : f1);
            x0 = t14;
            L_BABD84:
            local_1c = (f12 + local_1c);
            f10 = (f13 * f0);
            f12 = (f9 * f10);
            f13 = f11;
            L_BABDA0:
            f9 = (f10 + this.m_Spacing);
            L_BABDA8:
            if ((this.m_ReverseArrangement == 0 ? ((x22 + x27) < x29 ? 1 : 0) : ((x22 + x27) >= x29 ? 1 : 0)) != 1) goto L_BABE1C;
            if (MEM64(this + 0x50) != 0) {
                x0 = MEM64(this + 0x50);
                x22 = (x22 + x27);
                goto L_BABB54;
            }
            x0 = MEM64(this + 0x50);
            L_BABDD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_BABDD8:
            if ((x28 & 1) == 0) {
                f8 = 0;
                goto L_BABE28;
            }
            f12 = 0;
            f14 = f11;
            f15 = f11;
            f2 = 0;
            f8 = 0;
            x8 = 0;
            L_BABDF4:
            x0 = this;
            goto L_BABE3C;
            L_BABE1C:
            if ((x28 & 1) != 0) {
                f2 = (f12 + local_1c);
                x8 = (0 + 1);
                goto L_BABDF4;
            }
            L_BABE28:
            if (MEM64(this + 0x50) == 0) goto L_BABDD4;
            L_BABE3C:
            UnityEngine.UI.LayoutGroup.SetLayoutInputForAxis(this, axis, 0, x3, x4);
            return;
            L_BABE7C:
            il2cpp_helper_0xB0E95C(typeof(System.IndexOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Invalid Vector3 index!" /* string literal */);
            System.IndexOutOfRangeException.ctor(x0, x0);
            x0 = &slot(methodof(UnityEngine.Vector3.get_Item()));
            x19 = x0;
            goto L_BABEF8;
            L_BABEBC:
            il2cpp_helper_0xB0E95C(typeof(System.IndexOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Invalid Vector2 index!" /* string literal */);
            System.IndexOutOfRangeException.ctor(x0, x0);
            x0 = &slot(methodof(UnityEngine.Vector2.get_Item()));
            x19 = x0;
            L_BABEF8:
            il2cpp_helper_0xB0E95C(x0);
            il2cpp_helper_0xB0EA70(x19);
        }

        // RVA: 0xBABFF8 Offset: 0xBABFF8
        public float get_GetWidth()
        {
            local_0 = 0;
            local_8 = 0;
            t1 = UnityEngine.UI.LayoutGroup.get_rectTransform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_BAC060;
            }
            UnityEngine.RectTransform.get_rect(t1);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            t2 = UnityEngine.Rect.get_width(sp);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_BAC060;
            }
            t3 = UnityEngine.RectOffset.get_horizontal(MEM64(this + 0x18));
            return t3;
            L_BAC060:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0xBAC064 Offset: 0xBAC064
        public float get_GetHeight()
        {
            local_8 = 0;
            local_10 = x30;
            local_0 = 0;
            t1 = UnityEngine.UI.LayoutGroup.get_rectTransform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_BAC0A4;
            }
            UnityEngine.RectTransform.get_rect(t1);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            UnityEngine.Rect.get_height(sp);
            return x0;
            L_BAC0A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0xBAC0A8 Offset: 0xBAC0A8
        protected void SetChildrenAlongAxis(int axis, bool isVertical)
        {
            if ((*(0x3B0666B) & 1) != 0) {
                x0 = this;
                x19 = this;
                x2 = isVertical;
                x20 = isVertical;
                x21 = axis;
                x8 = *(0x3B0666B);
                goto L_BAC10C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<RectTransform>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<RectTransform>.get_Item()));
            *(0x3B0666B) = 1;
            x8 = 1;
            L_BAC10C:
            local_80 = 0;
            local_50 = 0;
            local_58 = 0;
            local_40 = 0;
            local_48 = 0;
            local_30 = 0;
            local_38 = 0;
            local_28 = 0;
            local_24 = 0;
            local_60 = f0;
            local_68 = f0;
            local_60 = axis;
            local_68 = this;
            IL2CPP_WRITE_BARRIER(((sp + 0x60) | 8), this);
            t1 = UnityEngine.UI.LayoutGroup.get_rectTransform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_BACA4C;
            }
            t2 = UnityEngine.RectTransform.get_rect(t1);
            local_50 = f0;
            local_58 = f1;
            local_58 = f2;
            local_60 = f3;
            UnityEngine.Rect.get_size((sp + 0x50));
            local_20 = f0;
            if (f3 == 0) {
                x8 = f3;
                goto L_BAC188;
            }
            if (f3 != 1) goto L_BACA50;
            local_20 = f1;
            x8 = f3;
            L_BAC188:
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_BACA4C;
            }
            if (x8 == 0) {
                x0 = MEM64(this + 0x18);
                x1 = 0;
                goto L_BAC1A0;
            }
            t3 = UnityEngine.RectOffset.get_vertical(MEM64(this + 0x18));
            x0 = t3;
            goto L_BAC1A4;
            L_BAC1A0:
            t4 = UnityEngine.RectOffset.get_horizontal(x0);
            x0 = t4;
            L_BAC1A4:
            local_78 = (f1 - (float)(x0));
            local_74 = MEM8(this[(f3 != 0 ? (0x60 + 1) : 0x60)]);
            local_75 = MEM8(this[(f3 != 0 ? (0x62 + 1) : 0x62)]);
            t5 = UnityEngine.UI.LayoutGroup.GetAlignmentOnAxis(this, f3);
            local_18 = t5;
            if (this.m_ReverseArrangement == 0) {
                x21 = ((x25 == 1 ? 1 : 0) ^ isVertical);
                x8 = this.m_ReverseArrangement;
                goto L_BAC234;
            }
            if (MEM64(this + 0x50) == 0) goto L_BACA4C;
            MEM32((this.m_ReverseArrangement == 0 ? 0 : (sp + 0x60)) + 0x10) = (MEM32(MEM64(this + 0x50) + 0x18) - 1);
            x21 = (((x25 == 1 ? 1 : 0) ^ isVertical) & (this.m_ReverseArrangement != 0 ? 1 : 0));
            x8 = this.m_ReverseArrangement;
            x9 = 0;
            goto L_BAC244;
            L_BAC234:
            local_70 = 0;
            if (MEM64(this + 0x50) == 0) goto L_BACA4C;
            x9 = MEM32(MEM64(this + 0x50) + 0x18);
            L_BAC244:
            local_7c = (x8 != 0 ? -1 : 1);
            local_80 = x9;
            t6 = UnityEngine.UI.LayoutGroup.get_rectTransform(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_BACA4C;
            }
            t7 = UnityEngine.RectTransform.get_rect(t6);
            local_50 = f0;
            local_58 = f1;
            local_58 = f2;
            local_60 = f3;
            UnityEngine.Rect.get_size((sp + 0x50));
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_BACA4C;
            }
            if (x25 == 0) {
                f8 = (x25 == 0 ? f1 : f0);
                x0 = MEM64(this + 0x18);
                x20 = (x25 == 0 ? 1 : 0);
                x24 = &slot(methodof(System.Collections.Generic.List<RectTransform>.get_Item()));
                x26 = MEM8(this[(x25 == 0 ? (0x62 + 1) : 0x62)]);
                goto L_BAC2D8;
            }
            t8 = UnityEngine.RectOffset.get_horizontal(MEM64(this + 0x18));
            if (((x21 & (x25 != 0 ? 1 : 0)) & 1) == 0) {
                x24 = &slot(methodof(System.Collections.Generic.List<RectTransform>.get_Item()));
                goto L_BAC6C0;
            }
            f0 = ((x25 == 0 ? 0 : f0) - (float)(t8));
            x20 = (x25 == 0 ? 1 : 0);
            x24 = &slot(methodof(System.Collections.Generic.List<RectTransform>.get_Item()));
            x26 = MEM8(this[(x25 == 0 ? (0x62 + 1) : 0x62)]);
            goto L_BAC2EC;
            L_BAC2D8:
            t9 = UnityEngine.RectOffset.get_vertical(x0);
            if ((x21 & 1) == 0) goto L_BAC6C0;
            f0 = (f8 - (float)(t9));
            L_BAC2EC:
            local_1c = f0;
            if ((this.m_ReverseArrangement == 0 ? (x21 < x9 ? 1 : 0) : (x21 >= x9 ? 1 : 0)) != 1) goto L_BACA1C;
            f12 = 0;
            f14 = 0;
            f15 = ?;
            f9 = 0;
            x27 = 0;
            x28 = 1;
            L_BAC334:
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                goto L_BACA4C;
            }
            t10 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x50), x21);
            UnityEngine.UI.AbstractFlowLayoutGroup.GetChildSizes(t10, t10, f3, (MEM8(this[(f3 != 0 ? (0x60 + 1) : 0x60)]) & 1), 0, (sp + 0x4c), (sp + 0x48), (sp + 0x44));
            UnityEngine.UI.AbstractFlowLayoutGroup.GetChildSizes(x0, t10, x20, (MEM8(this[(f3 != 0 ? (0x60 + 1) : 0x60)]) & 1), 0, (sp + 0x40), (sp + 0x3c), (sp + 0x38));
            if ((MEM8(this[(f3 != 0 ? (0x62 + 1) : 0x62)]) & 1) != 0) {
                x22 = t10;
                goto L_BAC3A8;
            }
            f10 = f15;
            x1 = f3;
            x22 = t10;
            goto L_BAC3E4;
            L_BAC3A8:
            if (x22 == 0) goto L_BACA4C;
            UnityEngine.Transform.get_localScale(x22);
            if (f3 == 0) {
                x1 = f3;
                goto L_BAC3E0;
            }
            if (f3 == 2) {
                x1 = f3;
                goto L_BAC3D8;
            }
            if (f3 != 1) {
                x1 = f3;
                goto L_BACA90;
            }
            f10 = f1;
            x1 = f3;
            goto L_BAC3E4;
            L_BAC3D8:
            f10 = f2;
            goto L_BAC3E4;
            L_BAC3E0:
            f10 = f0;
            L_BAC3E4:
            t11 = UnityEngine.UI.LayoutGroup.GetTotalPreferredSize(this, x1);
            if (f3 == 0) {
                f0 = (f8 - t11);
                f1 = ((f8 - t11) * ?);
                f11 = ((f1 - (float)(x0)) >= 0 ? ((f1 - (float)(x0)) > (local_44 > 0 ? f8 : 0) ? (local_44 > 0 ? f8 : 0) : (f1 - (float)(x0))) : local_4c);
                f8 = 0;
                x8 = f3;
                x9 = MEM32(this + 0x20);
                goto L_BAC454;
            }
            if (MEM32(this + 0x20) == 0) {
                f11 = ((f1 - (float)(x0)) >= 0 ? ((f1 - (float)(x0)) > (local_44 > 0 ? f8 : 0) ? (local_44 > 0 ? f8 : 0) : (f1 - (float)(x0))) : local_4c);
                f8 = 0;
                x8 = f3;
                goto L_BAC484;
            }
            if ((MEM32(this + 0x20) - 3) < 3) {
                f1 = ((f8 - t11) * ?);
                f11 = ((f1 - (float)(x0)) >= 0 ? ((f1 - (float)(x0)) > (local_44 > 0 ? f8 : 0) ? (local_44 > 0 ? f8 : 0) : (f1 - (float)(x0))) : local_4c);
                x8 = f3;
                goto L_BAC46C;
            }
            if ((MEM32(this + 0x20) - 1) < 2) {
                f11 = ((f1 - (float)(x0)) >= 0 ? ((f1 - (float)(x0)) > (local_44 > 0 ? f8 : 0) ? (local_44 > 0 ? f8 : 0) : (f1 - (float)(x0))) : local_4c);
                f8 = 0;
                x8 = f3;
                goto L_BAC484;
            }
            f0 = (f8 - t11);
            f11 = ((f1 - (float)(x0)) >= 0 ? ((f1 - (float)(x0)) > (local_44 > 0 ? f8 : 0) ? (local_44 > 0 ? f8 : 0) : (f1 - (float)(x0))) : local_4c);
            x8 = f3;
            goto L_BAC480;
            L_BAC454:
            if (x9 == 0) goto L_BAC484;
            if (x9 > 7) goto L_BAC480;
            if (((x28 << x9) & x29) == 0) {
                x9 = (x28 << x9);
                goto L_BAC474;
            }
            L_BAC46C:
            f8 = f1;
            goto L_BAC484;
            L_BAC474:
            if ((x9 & 0x48) != 0) goto L_BAC484;
            L_BAC480:
            f8 = f0;
            L_BAC484:
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_BACA4C;
            }
            if (x8 == 0) {
                x0 = MEM64(this + 0x18);
                x1 = 0;
                goto L_BAC49C;
            }
            t12 = UnityEngine.RectOffset.get_top(MEM64(this + 0x18));
            x0 = t12;
            goto L_BAC4A0;
            L_BAC49C:
            t13 = UnityEngine.RectOffset.get_left(x0);
            x0 = t13;
            L_BAC4A0:
            if (x22 == 0) goto L_BACA4C;
            UnityEngine.RectTransform.get_sizeDelta(x22);
            if (x26 == 0) {
                f0 = f15;
                f13 = (x25 == 0 ? f1 : f0);
                x23 = x0;
                goto L_BAC4D8;
            }
            UnityEngine.Transform.get_localScale(x22);
            f0 = (x25 == 0 ? f1 : f0);
            f13 = (x25 == 0 ? f1 : f0);
            x23 = x0;
            L_BAC4D8:
            if ((f12 + (f13 * f0)) <= f0) {
                f13 = (f12 + (f13 * f0));
                x0 = x22;
                x1 = 0;
                goto L_BAC510;
            }
            UnityEngine.RectTransform.get_sizeDelta(x22);
            if (f3 == 0) goto L_BAC52C;
            if (f3 != 1) goto L_BACA50;
            f12 = f1;
            goto L_BAC530;
            L_BAC510:
            UnityEngine.RectTransform.get_sizeDelta(x0);
            if (f3 == 0) goto L_BAC568;
            if (f3 != 1) goto L_BACA50;
            f12 = f1;
            goto L_BAC56C;
            L_BAC52C:
            f12 = f0;
            L_BAC530:
            if ((MEM8(this[(f3 != 0 ? (0x62 + 1) : 0x62)]) & 1) == 0) {
                f13 = f15;
                goto L_BAC5C0;
            }
            UnityEngine.Transform.get_localScale(x22);
            if (f3 == 0) goto L_BAC5BC;
            if (f3 == 2) goto L_BAC5B4;
            if (f3 != 1) goto L_BACA90;
            f13 = f1;
            goto L_BAC5C0;
            L_BAC568:
            f12 = f0;
            L_BAC56C:
            if (x26 == 0) {
                f0 = f15;
                goto L_BAC5A4;
            }
            UnityEngine.Transform.get_localScale(x22);
            if (f3 == 0) goto L_BAC5A4;
            if (f3 == 2) goto L_BAC5A0;
            if (f3 != 1) goto L_BACA90;
            f0 = f1;
            goto L_BAC5A4;
            L_BAC5A0:
            f0 = f2;
            L_BAC5A4:
            f9 = ((f12 * f0) > f9 ? (f12 * f0) : f9);
            goto L_BAC600;
            L_BAC5B4:
            f13 = f2;
            goto L_BAC5C0;
            L_BAC5BC:
            f13 = f0;
            L_BAC5C0:
            UnityEngine.RectTransform.get_sizeDelta(x22);
            if (x26 == 0) {
                f0 = ?;
                f15 = (x25 == 0 ? f1 : f0);
                x27 = (x27 + 1);
                goto L_BAC5F4;
            }
            UnityEngine.Transform.get_localScale(x22);
            f0 = (x25 == 0 ? f1 : f0);
            f15 = (x25 == 0 ? f1 : f0);
            x27 = (x27 + 1);
            L_BAC5F4:
            f13 = (f15 * f0);
            f14 = (f14 + f9);
            f9 = (f12 * f13);
            L_BAC600:
            if ((MEM8(this[(f3 != 0 ? (0x60 + 1) : 0x60)]) & 1) != 0) {
                f12 = this.m_Spacing;
                f15 = (f14 + (this.m_LineSpacing * (float)(x27)));
                f8 = (f8 + (float)(x23));
                goto L_BAC66C;
            }
            UnityEngine.RectTransform.get_sizeDelta(x22);
            if (f3 == 0) {
                f12 = this.m_Spacing;
                f15 = (f14 + (this.m_LineSpacing * (float)(x27)));
                f8 = (f8 + (float)(x23));
                x2 = f3;
                goto L_BAC640;
            }
            if (f3 != 1) {
                x2 = f3;
                goto L_BACA50;
            }
            f0 = f1;
            f12 = this.m_Spacing;
            f15 = (f14 + (this.m_LineSpacing * (float)(x27)));
            f8 = (f8 + (float)(x23));
            x2 = f3;
            L_BAC640:
            UnityEngine.UI.LayoutGroup.SetChildAlongAxisWithScale(this, x22, x2, 0, x4);
            goto L_BAC68C;
            L_BAC66C:
            UnityEngine.UI.LayoutGroup.SetChildAlongAxisWithScale(this, x22, f3, 0, x4, x5);
            L_BAC68C:
            if ((this.m_ReverseArrangement == 0 ? (((x8 != 0 ? -1 : 1) + x21) < x9 ? 1 : 0) : (((x8 != 0 ? -1 : 1) + x21) >= x9 ? 1 : 0)) == 1) {
                f12 = (f13 + f12);
                f15 = ?;
                x21 = ((x8 != 0 ? -1 : 1) + x21);
                goto L_BAC334;
            }
            goto L_BACA1C;
            L_BAC6C0:
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_BACA4C;
            }
            if (f3 == 0) {
                x0 = MEM64(this + 0x18);
                goto L_BAC6DC;
            }
            t14 = UnityEngine.RectOffset.get_top(MEM64(this + 0x18));
            x0 = t14;
            goto L_BAC6E4;
            L_BAC6DC:
            t15 = UnityEngine.RectOffset.get_left(x0);
            x0 = t15;
            L_BAC6E4:
            UnityEngine.UI.LayoutGroup.GetTotalPreferredSize(this, f3);
            t16 = UnityEngine.UI.LayoutGroup.GetTotalMinSize(this, f3);
            t17 = UnityEngine.UI.LayoutGroup.GetTotalPreferredSize(this, f3);
            if (t16 == t17) {
                f11 = ?;
                f8 = 0;
                x22 = x0;
                goto L_BAC780;
            }
            t18 = UnityEngine.UI.LayoutGroup.GetTotalMinSize(this, f3);
            t19 = UnityEngine.UI.LayoutGroup.GetTotalPreferredSize(this, f3);
            t20 = UnityEngine.UI.LayoutGroup.GetTotalMinSize(this, f3);
            if (((f1 - t18) / (t19 - t20)) < 0) {
                f11 = ?;
                f8 = 0;
                x22 = x0;
                goto L_BAC780;
            }
            f11 = ?;
            f8 = min(((f1 - t18) / (t19 - t20)), ?);
            x22 = x0;
            L_BAC780:
            t21 = UnityEngine.UI.AbstractFlowLayoutGroup.<SetChildrenAlongAxis>g__DivideIntoRows|36_1(this, (sp + 0x60));
            local_30 = t21;
            IL2CPP_WRITE_BARRIER((sp + 0x30), t21);
            if ((this.m_ReverseArrangement == 0 ? (x20 < x9 ? 1 : 0) : (x20 >= x9 ? 1 : 0)) != 1) goto L_BACA1C;
            f10 = 0;
            f12 = max(f8, 0);
            f13 = (float)(x22);
            f14 = 0;
            x21 = 0;
            L_BAC7D8:
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                goto L_BACA4C;
            }
            t22 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x50), x20);
            UnityEngine.UI.AbstractFlowLayoutGroup.GetChildSizes(t22, t22, f3, (MEM8(this[(f3 != 0 ? (0x60 + 1) : 0x60)]) & 1), 0, (sp + 0x2c), (sp + 0x28), (sp + 0x24));
            local_2c = x23;
            if (t22 == 0) goto L_BACA4C;
            UnityEngine.RectTransform.get_sizeDelta(t22);
            if (f3 == 0) {
                x22 = t22;
                goto L_BAC844;
            }
            if (f3 != 1) goto L_BACA50;
            f8 = f1;
            x22 = t22;
            goto L_BAC848;
            L_BAC844:
            f8 = f0;
            L_BAC848:
            if ((MEM8(this[(f3 != 0 ? (0x62 + 1) : 0x62)]) & 1) == 0) {
                f0 = f11;
                goto L_BAC884;
            }
            UnityEngine.Transform.get_localScale(x22);
            if (f3 == 0) goto L_BAC884;
            if (f3 == 2) goto L_BAC880;
            if (f3 != 1) goto L_BACA90;
            f0 = f1;
            goto L_BAC884;
            L_BAC880:
            f0 = f2;
            L_BAC884:
            if ((f14 + (f8 * f0)) <= (f1 - (float)(x0))) {
                f14 = (f14 + (f8 * f0));
                goto L_BAC930;
            }
            UnityEngine.RectTransform.get_sizeDelta(x22);
            if (f3 == 0) {
                x8 = f3;
                goto L_BAC8BC;
            }
            if (f3 != 1) goto L_BACA50;
            f8 = f1;
            x8 = f3;
            goto L_BAC8C0;
            L_BAC8BC:
            f8 = f0;
            L_BAC8C0:
            if ((MEM8(this[(f3 != 0 ? (0x62 + 1) : 0x62)]) & 1) == 0) {
                f9 = f11;
                goto L_BAC908;
            }
            UnityEngine.Transform.get_localScale(x22);
            if (f3 == 0) {
                x8 = f3;
                goto L_BAC8FC;
            }
            if (f3 == 2) {
                x8 = f3;
                goto L_BAC904;
            }
            if (f3 != 1) goto L_BACA90;
            f9 = f1;
            x8 = 2;
            goto L_BAC908;
            L_BAC8FC:
            f9 = f0;
            goto L_BAC908;
            L_BAC904:
            f9 = f2;
            L_BAC908:
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_BACA4C;
            }
            if (x8 == 0) {
                x0 = MEM64(this + 0x18);
                x1 = 0;
                x21 = (x21 + 1);
                goto L_BAC924;
            }
            t23 = UnityEngine.RectOffset.get_top(MEM64(this + 0x18));
            x0 = t23;
            x21 = (x21 + 1);
            goto L_BAC928;
            L_BAC924:
            t24 = UnityEngine.RectOffset.get_left(x0);
            x0 = t24;
            L_BAC928:
            f13 = (float)(x0);
            f14 = (f8 * f9);
            L_BAC930:
            if ((MEM8(this[(f3 != 0 ? (0x62 + 1) : 0x62)]) & 1) == 0) {
                f15 = this.m_Spacing;
                f8 = f11;
                goto L_BAC978;
            }
            UnityEngine.Transform.get_localScale(x22);
            if (f3 == 0) {
                f15 = this.m_Spacing;
                goto L_BAC96C;
            }
            if (f3 == 2) {
                f15 = this.m_Spacing;
                goto L_BAC974;
            }
            if (f3 != 1) goto L_BACA90;
            f15 = this.m_Spacing;
            f8 = f1;
            goto L_BAC978;
            L_BAC96C:
            f8 = f0;
            goto L_BAC978;
            L_BAC974:
            f8 = f2;
            L_BAC978:
            t25 = UnityEngine.UI.AbstractFlowLayoutGroup.<SetChildrenAlongAxis>g__CalcRowOffset|36_3(this, x21, (sp + 0x60), (sp + 0x30));
            if ((MEM8(this[(f3 != 0 ? (0x60 + 1) : 0x60)]) & 1) != 0) {
                f9 = ((0 * f10) + ((f12 * (x23 - x23)) + x23));
                x0 = this;
                x1 = x22;
                x2 = f3;
                goto L_BAC9D0;
            }
            UnityEngine.UI.LayoutGroup.SetChildAlongAxisWithScale(this, x22, f3, 0, x4);
            f9 = ((0 * f10) + ((f12 * (x23 - x23)) + x23));
            goto L_BAC9E0;
            L_BAC9D0:
            UnityEngine.UI.LayoutGroup.SetChildAlongAxisWithScale(x0, x1, x2, 0, x4, x5);
            L_BAC9E0:
            if ((this.m_ReverseArrangement == 0 ? (((x8 != 0 ? -1 : 1) + x20) < x9 ? 1 : 0) : (((x8 != 0 ? -1 : 1) + x20) >= x9 ? 1 : 0)) == 1) {
                f13 = (f13 + ((f8 * f9) + this.m_Spacing));
                f14 = (f14 + f15);
                x20 = ((x8 != 0 ? -1 : 1) + x20);
                goto L_BAC7D8;
            }
            L_BACA1C:
            return;
            L_BACA4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_BACA50:
            il2cpp_helper_0xB0E95C(typeof(System.IndexOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Invalid Vector2 index!" /* string literal */);
            System.IndexOutOfRangeException.ctor(x0, x0);
            x0 = &slot(methodof(UnityEngine.Vector2.get_Item()));
            x19 = x0;
            goto L_BACACC;
            L_BACA90:
            il2cpp_helper_0xB0E95C(typeof(System.IndexOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Invalid Vector3 index!" /* string literal */);
            System.IndexOutOfRangeException.ctor(x0, x0);
            x0 = &slot(methodof(UnityEngine.Vector3.get_Item()));
            x19 = x0;
            L_BACACC:
            il2cpp_helper_0xB0E95C(x0);
            il2cpp_helper_0xB0EA70(x19);
        }

        // RVA: 0xBABF08 Offset: 0xBABF08
        private void GetChildSizes(RectTransform child, int axis, bool controlSize, bool childForceExpand, out float min, out float preferred, out float flexible)
        {
            if ((controlSize & 1) == 0) {
                x0 = this;
                x1 = child;
                x19 = flexible;
                x2 = axis;
                x20 = preferred;
                x21 = min;
                x22 = axis;
                x23 = child;
                x3 = controlSize;
                x4 = childForceExpand;
                x5 = min;
                x6 = preferred;
                x7 = flexible;
                goto L_BABF68;
            }
            t1 = UnityEngine.UI.LayoutUtility.GetMinSize(child, axis);
            MEM32(min) = t1;
            t2 = UnityEngine.UI.LayoutUtility.GetPreferredSize(child, axis);
            MEM32(preferred) = t2;
            t3 = UnityEngine.UI.LayoutUtility.GetFlexibleSize(child, axis);
            f0 = t3;
            goto L_BABF94;
            L_BABF68:
            if (child == 0) goto L_BABFA8;
            UnityEngine.RectTransform.get_sizeDelta(child);
            if (axis == 0) goto L_BABF88;
            if (axis != 1) goto L_BABFAC;
            f0 = f1;
            L_BABF88:
            MEM32(min) = f0;
            MEM32(preferred) = f0;
            f0 = 0;
            L_BABF94:
            MEM32(flexible) = f0;
            return;
            L_BABFA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_BABFAC:
            il2cpp_helper_0xB0E95C(typeof(System.IndexOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Invalid Vector2 index!" /* string literal */);
            System.IndexOutOfRangeException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(UnityEngine.Vector2.get_Item()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0xBAD090 Offset: 0xBAD090
        protected void .ctor()
        {
            this.m_ChildControlWidth = 0x101;
            UnityEngine.UI.LayoutGroup.ctor(this); // tail call
            return;
        }

        // RVA: 0xBACADC Offset: 0xBACADC
        private float <SetChildrenAlongAxis>g__CalcOtherAxisOffset|36_0(float delta, ref AbstractFlowLayoutGroup.<>c__DisplayClass36_0 )
        {
            if (MEM32(delta) == 0) {
                f1 = f0;
                x0 = this;
                x8 = MEM32(this + 0x20);
                goto L_BACB14;
            }
            if (MEM32(this + 0x20) == 0) goto L_BACB3C;
            if ((MEM32(this + 0x20) - 3) < 3) {
                f1 = f0;
                goto L_BACB34;
            }
            if ((MEM32(this + 0x20) - 1) < 2) goto L_BACB3C;
            f1 = f0;
            L_BACB0C:
            return this;
            L_BACB14:
            if (x8 == 0) goto L_BACB3C;
            if (x8 > 7) goto L_BACB0C;
            if (((1 << x8) & 0x92) == 0) {
                x8 = (1 << x8);
                goto L_BACB40;
            }
            L_BACB34:
            L_BACB3C:
            return this;
            L_BACB40:
            if ((x8 & 0x48) != 0) goto L_BACB3C;
            goto L_BACB0C;
        }

        // RVA: 0xBACB50 Offset: 0xBACB50
        private List<List<RectTransform>> <SetChildrenAlongAxis>g__DivideIntoRows|36_1(ref AbstractFlowLayoutGroup.<>c__DisplayClass36_0 )
        {
            if ((*(0x3B0666C) & 1) != 0) {
                x1 = AbstractFlowLayoutGroup.<>c__DisplayClass36_0;
                x19 = AbstractFlowLayoutGroup.<>c__DisplayClass36_0;
                x20 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<List<RectTransform>>));
                goto L_BACBF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<RectTransform>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<List<RectTransform>>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<List<RectTransform>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<RectTransform>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<List<RectTransform>>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<RectTransform>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<List<RectTransform>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<RectTransform>));
            *(0x3B0666C) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<List<RectTransform>>));
            L_BACBF8:
            local_18 = 0;
            local_c = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_BACF70;
            System.Collections.Generic.List<object>.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<RectTransform>));
            if (x0 == 0) goto L_BACF70;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_BACF70;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x21 = x0;
                x22 = x0;
                x28 = &slot(methodof(System.Collections.Generic.List<List<RectTransform>>.Add()));
                x9 = methodof(System.Collections.Generic.List<List<RectTransform>>.Add());
                goto L_BACC94;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM64((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20), x0);
            x21 = x0;
            x28 = &slot(methodof(System.Collections.Generic.List<List<RectTransform>>.Add()));
            goto L_BACCAC;
            L_BACC94:
            System.Collections.Generic.List<object>.AddWithResize(x21, x22);
            L_BACCAC:
            if ((this.m_ReverseArrangement == 0 ? (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0 + 0x10) < MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0 + 0x20) ? 1 : 0) : (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0 + 0x10) >= MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0 + 0x20) ? 1 : 0)) != 1) goto L_BACF44;
            f10 = 0;
            f9 = ?;
            x22 = MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0 + 0x10);
            x23 = 0;
            x26 = &slot(methodof(System.Collections.Generic.List<List<RectTransform>>.get_Item()));
            x27 = &slot(methodof(System.Collections.Generic.List<RectTransform>.Add()));
            L_BACCF8:
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                goto L_BACF70;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x50), x22);
            UnityEngine.UI.AbstractFlowLayoutGroup.GetChildSizes(t1, t1, MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0), MEM8(AbstractFlowLayoutGroup.<>c__DisplayClass36_0 + 0x14), 0, (sp + 0x1c), (sp + 0x18), (sp + 12));
            local_1c = 0;
            if (t1 == 0) goto L_BACF70;
            UnityEngine.RectTransform.get_sizeDelta(t1);
            if (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0) == 0) {
                x24 = t1;
                goto L_BACD60;
            }
            if (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0) != 1) goto L_BACF74;
            f8 = f1;
            x24 = t1;
            goto L_BACD64;
            L_BACD60:
            f8 = f0;
            L_BACD64:
            if (MEM8(AbstractFlowLayoutGroup.<>c__DisplayClass36_0 + 0x15) == 0) {
                f0 = f9;
                goto L_BACDA0;
            }
            UnityEngine.Transform.get_localScale(x24);
            if (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0) == 0) goto L_BACDA0;
            if (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0) == 2) goto L_BACD9C;
            if (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0) != 1) goto L_BACFB4;
            f0 = f1;
            goto L_BACDA0;
            L_BACD9C:
            f0 = f2;
            L_BACDA0:
            if ((f10 + (f8 * f0)) <= MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0 + 0x18)) {
                f8 = (f10 + (f8 * f0));
                goto L_BACEA4;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<RectTransform>));
            if (x0 == 0) goto L_BACF70;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM32(x21 + 0x1C) = (MEM32(x21 + 0x1C) + 1);
            if (MEM64(x21 + 0x10) == 0) goto L_BACF70;
            if (MEM64(x21 + 0x18) >= MEM32(MEM64(x21 + 0x10) + 0x18)) {
                x25 = x0;
                x9 = MEM64(x28);
                goto L_BACE20;
            }
            MEM32(x21 + 0x18) = (MEM64(x21 + 0x18) + 1);
            MEM64((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20), x0);
            goto L_BACE38;
            L_BACE20:
            System.Collections.Generic.List<object>.AddWithResize(x21, x25);
            L_BACE38:
            UnityEngine.RectTransform.get_sizeDelta(x24);
            if (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0) == 0) goto L_BACE5C;
            if (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0) != 1) goto L_BACF74;
            f8 = f1;
            goto L_BACE60;
            L_BACE5C:
            f8 = f0;
            L_BACE60:
            if (MEM8(AbstractFlowLayoutGroup.<>c__DisplayClass36_0 + 0x15) == 0) {
                f0 = f9;
                goto L_BACE9C;
            }
            UnityEngine.Transform.get_localScale(x24);
            if (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0) == 0) goto L_BACE9C;
            if (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0) == 2) goto L_BACE98;
            if (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0) != 1) goto L_BACFB4;
            f0 = f1;
            goto L_BACE9C;
            L_BACE98:
            f0 = f2;
            L_BACE9C:
            f8 = (f8 * f0);
            x23 = (x23 + 1);
            L_BACEA4:
            t2 = System.Collections.Generic.List<object>.get_Item(x21, x23);
            if (t2 == 0) {
                x0 = t2;
                goto L_BACF70;
            }
            MEM32(t2 + 0x1C) = (MEM32(t2 + 0x1C) + 1);
            if (MEM64(t2 + 0x10) == 0) {
                x0 = t2;
                goto L_BACF70;
            }
            if (MEM64(t2 + 0x18) >= MEM32(MEM64(t2 + 0x10) + 0x18)) {
                x0 = t2;
                x9 = MEM64(x27);
                goto L_BACF00;
            }
            MEM32(t2 + 0x18) = (MEM64(t2 + 0x18) + 1);
            MEM64((MEM64(t2 + 0x10) + MEM64(t2 + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(t2 + 0x10) + MEM64(t2 + 0x18)) + 0x20), x24);
            goto L_BACF14;
            L_BACF00:
            System.Collections.Generic.List<object>.AddWithResize(x0, x24);
            L_BACF14:
            if ((this.m_ReverseArrangement == 0 ? ((MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0 + 0x1C) + x22) < MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0 + 0x20) ? 1 : 0) : ((MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0 + 0x1C) + x22) >= MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0 + 0x20) ? 1 : 0)) == 1) {
                f10 = (f8 + this.m_Spacing);
                x22 = (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0 + 0x1C) + x22);
                goto L_BACCF8;
            }
            L_BACF44:
            return x21;
            L_BACF70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_BACF74:
            il2cpp_helper_0xB0E95C(typeof(System.IndexOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Invalid Vector2 index!" /* string literal */);
            System.IndexOutOfRangeException.ctor(x0, x0);
            x0 = &slot(methodof(UnityEngine.Vector2.get_Item()));
            x19 = x0;
            goto L_BACFF0;
            L_BACFB4:
            il2cpp_helper_0xB0E95C(typeof(System.IndexOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Invalid Vector3 index!" /* string literal */);
            System.IndexOutOfRangeException.ctor(x0, x0);
            x0 = &slot(methodof(UnityEngine.Vector3.get_Item()));
            x19 = x0;
            L_BACFF0:
            il2cpp_helper_0xB0E95C(x0);
            il2cpp_helper_0xB0EA70(x19);
        }

        // RVA: 0xBAD0A0 Offset: 0xBAD0A0
        private float <SetChildrenAlongAxis>g__CalcRowSize|36_2(int index, ref AbstractFlowLayoutGroup.<>c__DisplayClass36_0 , ref AbstractFlowLayoutGroup.<>c__DisplayClass36_1 )
        {
            if ((*(0x3B0666D) & 1) != 0) {
                x1 = index;
                x19 = this;
                x2 = AbstractFlowLayoutGroup.<>c__DisplayClass36_0;
                x20 = index;
                x21 = AbstractFlowLayoutGroup.<>c__DisplayClass36_0;
                x22 = AbstractFlowLayoutGroup.<>c__DisplayClass36_1;
                x23 = 0x3b06000;
                x3 = AbstractFlowLayoutGroup.<>c__DisplayClass36_1;
                goto L_BAD128;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<RectTransform>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<RectTransform>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<RectTransform>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<RectTransform>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<RectTransform>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<List<RectTransform>>.get_Item()));
            *(0x3B0666D) = 1;
            x23 = 0x3b06000;
            L_BAD128:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM64(AbstractFlowLayoutGroup.<>c__DisplayClass36_1) == 0) {
                x0 = MEM64(AbstractFlowLayoutGroup.<>c__DisplayClass36_1);
                goto L_BAD308;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(AbstractFlowLayoutGroup.<>c__DisplayClass36_1), index);
            if (t1 == 0) {
                x0 = t1;
                goto L_BAD308;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            f10 = ?;
            f8 = 0;
            x0 = t2;
            x20 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<RectTransform>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<RectTransform>.MoveNext()));
            L_BAD190:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_BAD220;
            }
            if (AbstractFlowLayoutGroup.<>c__DisplayClass36_1 == 0) {
                x0 = t3;
                goto L_BAD280;
            }
            t4 = UnityEngine.RectTransform.get_sizeDelta(AbstractFlowLayoutGroup.<>c__DisplayClass36_1);
            if (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0) == 0) {
                x0 = t4;
                goto L_BAD1CC;
            }
            if (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0) != 1) goto L_BAD264;
            f9 = f1;
            x0 = t4;
            goto L_BAD1D0;
            L_BAD1CC:
            f9 = f0;
            L_BAD1D0:
            if (MEM8(AbstractFlowLayoutGroup.<>c__DisplayClass36_0 + 0x15) == 0) {
                f0 = f10;
                goto L_BAD20C;
            }
            t5 = UnityEngine.Transform.get_localScale(AbstractFlowLayoutGroup.<>c__DisplayClass36_1);
            if (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0) == 0) {
                x0 = t5;
                goto L_BAD20C;
            }
            if (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0) == 2) {
                x0 = t5;
                goto L_BAD208;
            }
            if (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0) != 1) goto L_BAD284;
            f0 = f1;
            x0 = t5;
            goto L_BAD20C;
            L_BAD208:
            f0 = f2;
            L_BAD20C:
            f8 = (this.m_Spacing + (f8 + (f9 * f0)));
            goto L_BAD190;
            L_BAD220:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_BAD22C:
            if (MEM32(x20 + 0x18) <= 0) goto L_BAD240;
            f8 = (f8 - this.m_Spacing);
            L_BAD240:
            return x0;
            L_BAD264:
            il2cpp_helper_0xB0E95C(typeof(System.IndexOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 != 0) {
                x21 = x0;
                goto L_BAD2A0;
            }
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_BAD280:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_BAD284:
            il2cpp_helper_0xB0E95C(typeof(System.IndexOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 != 0) {
                x21 = x0;
                goto L_BAD2D4;
            }
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x0;
            L_BAD2A0:
            il2cpp_helper_0xB0E95C("Invalid Vector2 index!" /* string literal */);
            System.IndexOutOfRangeException.ctor(x21, x0);
            il2cpp_helper_0xB0E95C(methodof(UnityEngine.Vector2.get_Item()));
            il2cpp_helper_0xB0EA70(x21);
            L_BAD2D4:
            il2cpp_helper_0xB0E95C("Invalid Vector3 index!" /* string literal */);
            System.IndexOutOfRangeException.ctor(x21, x0);
            il2cpp_helper_0xB0E95C(methodof(UnityEngine.Vector3.get_Item()));
            il2cpp_helper_0xB0EA70(x21);
            L_BAD308:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_BAD320;
            L_BAD320:
            if (x1 != 1) {
                x21 = x0;
                goto L_BAD354;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_BAD22C;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x21 = x0;
            L_BAD354:
            x22 = 0;
            goto L_BAD360;
            L_BAD360:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_BAD378;
            _Unwind_Resume(x21);
            L_BAD378:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0xBAD000 Offset: 0xBAD000
        private float <SetChildrenAlongAxis>g__CalcRowOffset|36_3(int index, ref AbstractFlowLayoutGroup.<>c__DisplayClass36_0 , ref AbstractFlowLayoutGroup.<>c__DisplayClass36_1 )
        {
            t1 = UnityEngine.UI.AbstractFlowLayoutGroup.<SetChildrenAlongAxis>g__CalcRowSize|36_2(this, index, AbstractFlowLayoutGroup.<>c__DisplayClass36_0, AbstractFlowLayoutGroup.<>c__DisplayClass36_1);
            if (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0) == 0) {
                f1 = (MEM32(AbstractFlowLayoutGroup.<>c__DisplayClass36_0 + 0x18) - t1);
                x8 = MEM32(this + 0x20);
                goto L_BAD048;
            }
            if (cond_LO) goto L_BAD084;
            goto L_BAD084;
            L_BAD048:
            if (x8 > 7) goto L_BAD080;
            if (((1 << x8) & 0x49) != 0) goto L_BAD084;
            if (((1 << x8) & 0x92) == 0) goto L_BAD080;
            goto L_BAD084;
            L_BAD080:
            L_BAD084:
            return x0;
        }
    }
}
