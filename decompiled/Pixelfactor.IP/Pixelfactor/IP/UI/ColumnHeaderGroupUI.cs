// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 94
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ColumnHeaderGroupUI : MonoBehaviour
    {
        // ---- Fields ----
        public GameObject ArrowWidget; // 0x18
        private ColumnHeaderUI selectedHeader; // 0x20
        public int SortDirection; // 0x28

        // ---- Methods ----

        // RVA: 0x1E6297C Offset: 0x1E6297C
        public ColumnHeaderUI get_SelectedHeader()
        {
            return this.selectedHeader;
        }

        // RVA: 0x1E62984 Offset: 0x1E62984
        public void set_SelectedHeader(ColumnHeaderUI value)
        {
            if ((*(0x3B0A3E5) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E629C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A3E5) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E629C0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x20);
                x21 = this.selectedHeader;
                goto L_1E629D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x20);
            x21 = this.selectedHeader;
            L_1E629D4:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1E62A04;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value); // tail call
            return;
            L_1E62A04:
            return;
        }

        // RVA: 0x1E62A14 Offset: 0x1E62A14
        public void SelectColumnHeader(ColumnHeaderUI columnHeader)
        {
            if ((*(0x3B0A3E6) & 1) != 0) {
                x1 = columnHeader;
                x19 = this;
                x20 = columnHeader;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E62A50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A3E6) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E62A50:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.selectedHeader;
                goto L_1E62A64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.selectedHeader;
            L_1E62A64:
            t1 = UnityEngine.Object.op_Equality(columnHeader, x21);
            if ((t1 & 1) == 0) goto L_1E62A88;
            this.SortDirection = (-this.SortDirection);
            goto L_1E62A9C;
            L_1E62A88:
            this.SortDirection = 1;
            Pixelfactor.IP.UI.ColumnHeaderGroupUI.set_SelectedHeader(this, columnHeader);
            L_1E62A9C:
            Pixelfactor.IP.UI.ColumnHeaderGroupUI.RefreshArrow(this);
            goto MEM64(MEM64(this) + 0x178); // indirect jump / switch
        }

        // RVA: 0x1E62AC0 Offset: 0x1E62AC0
        public void RefreshArrow()
        {
            if ((*(0x3B0A3E7) & 1) != 0) {
                x19 = this;
                goto L_1E62AF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A3E7) = 1;
            L_1E62AF8:
            if (this.ArrowWidget == 0) {
                x0 = this.ArrowWidget;
                goto L_1E62CFC;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.ArrowWidget);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = this.selectedHeader;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E62B2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = this.selectedHeader;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E62B2C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t2;
                goto L_1E62CFC;
            }
            UnityEngine.GameObject.SetActive(x20, (t2 & 1));
            t3 = UnityEngine.Object.op_Inequality(this.selectedHeader, 0);
            if ((t3 & 1) == 0) goto L_1E62CE4;
            if (this.ArrowWidget == 0) {
                x0 = this.ArrowWidget;
                goto L_1E62CFC;
            }
            t4 = UnityEngine.GameObject.get_transform(this.ArrowWidget);
            if (this.selectedHeader == 0) {
                x0 = t4;
                goto L_1E62CFC;
            }
            t5 = UnityEngine.Component.get_transform(this.selectedHeader);
            if (t4 == 0) {
                x0 = t5;
                goto L_1E62CFC;
            }
            UnityEngine.Transform.SetParent(t4, t5);
            if (*(0x3B0666F) != 0) goto L_1E62BC0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1E62BC0:
            if (this.selectedHeader == 0) goto L_1E62CFC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
                f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
                f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
                x20 = MEM64(this.selectedHeader + 0x20);
                goto L_1E62BF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            x20 = MEM64(this.selectedHeader + 0x20);
            L_1E62BF4:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1E62C48;
            if (this.selectedHeader == 0) {
                x0 = t6;
                goto L_1E62CFC;
            }
            if (MEM64(this.selectedHeader + 0x20) == 0) {
                x0 = MEM64(this.selectedHeader + 0x20);
                goto L_1E62CFC;
            }
            t7 = UnityEngine.UI.Graphic.get_rectTransform(MEM64(this.selectedHeader + 0x20));
            t8 = Pixelfactor.IP.UI.Extensions.RectTransformExtensions.GetWidth(t7);
            f10 = (f10 + ((t8 * ?) + ?));
            f8 = (f8 + 0);
            f9 = (f9 + 0);
            L_1E62C48:
            if (this.ArrowWidget == 0) {
                x0 = this.ArrowWidget;
                goto L_1E62CFC;
            }
            t9 = UnityEngine.GameObject.get_transform(this.ArrowWidget);
            if (t9 == 0) {
                x0 = t9;
                goto L_1E62CFC;
            }
            UnityEngine.Transform.set_localPosition(t9, 0);
            if (this.ArrowWidget == 0) {
                x0 = this.ArrowWidget;
                goto L_1E62CFC;
            }
            t10 = UnityEngine.GameObject.get_transform(this.ArrowWidget);
            if (t10 == 0) {
                x0 = t10;
                goto L_1E62CFC;
            }
            UnityEngine.Transform.get_localScale(t10);
            if (this.ArrowWidget == 0) {
                x0 = this.ArrowWidget;
                goto L_1E62CFC;
            }
            t11 = UnityEngine.GameObject.get_transform(this.ArrowWidget);
            if (t11 == 0) {
                x0 = t11;
                goto L_1E62CFC;
            }
            UnityEngine.Transform.set_localScale(t11, 0); // tail call
            return;
            L_1E62CE4:
            return;
            L_1E62CFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E62D00 Offset: 0x1E62D00
        protected virtual void applySort()
        {
            return;
        }

        // RVA: 0x1E62D04 Offset: 0x1E62D04
        public void .ctor()
        {
            this.SortDirection = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
