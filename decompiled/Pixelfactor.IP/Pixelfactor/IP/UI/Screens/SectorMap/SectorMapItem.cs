// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.SectorMap
// TypeDefIndex: 525
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.SectorMap
{
    public class SectorMapItem : MonoBehaviour
    {
        // ---- Fields ----
        private bool isSelectable; // 0x18
        public Image Image; // 0x20
        public SectorMap SectorMap; // 0x28

        // ---- Methods ----

        // RVA: 0x21BFA40 Offset: 0x21BFA40
        public virtual void Refresh()
        {
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapItem.Reposition(this); // tail call
            return;
        }

        // RVA: 0x21BB6D4 Offset: 0x21BB6D4
        public void Reposition()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1F8))(this, MEM64(MEM64(this) + 0x200), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) {
                x19 = this;
                x20 = t1;
                goto L_21BB704;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x198))(this, MEM64(MEM64(this) + 0x1A0), x2, x3, x4, x5, x6, x7);
            x20 = t1;
            L_21BB704:
            goto MEM64(MEM64(this) + 0x208); // indirect jump / switch
        }

        // RVA: 0x21BFA44 Offset: 0x21BFA44
        public void PlaceAtWorldPosition(Vector3 worldPosition)
        {
            t1 = UnityEngine.Component.get_transform(this);
            if (this.SectorMap == 0) {
                x0 = t1;
                goto L_21BFAA4;
            }
            t2 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.ConvertWorldToScreen(this.SectorMap, x1);
            if (t1 == 0) {
                x0 = t2;
                goto L_21BFAA4;
            }
            UnityEngine.Transform.set_localPosition(t1, 0); // tail call
            return;
            L_21BFAA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BFAA8 Offset: 0x21BFAA8
        protected virtual bool get_RealWorldSize()
        {
            return 1;
        }

        // RVA: 0x21BFAB0 Offset: 0x21BFAB0
        protected virtual void OnReposition()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1E8))(this, MEM64(MEM64(this) + 0x1F0), x2, x3, x4, x5, x6, x7);
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_21BFB54;
            }
            t2 = UnityEngine.Component.get_transform(this.Image);
            t3 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t2 == 0) {
                x0 = t3;
                goto L_21BFB54;
            }
            UnityEngine.Transform.set_localRotation(t2, 0);
            t4 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1D8))(this, MEM64(MEM64(this) + 0x1E0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapItem.PlaceAtWorldPosition(this, x1);
            goto MEM64(MEM64(this) + 0x1A8); // indirect jump / switch
            L_21BFB54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BFB58 Offset: 0x21BFB58
        protected virtual void AppySize()
        {
            if ((*(0x3B0C3B0) & 1) != 0) {
                x19 = this;
                goto L_21BFBB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector2>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector2>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector2>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector2>.get_Value()));
            *(0x3B0C3B0) = 1;
            L_21BFBB0:
            local_28 = 0;
            local_20 = 0;
            local_18 = 0;
            local_10 = 0;
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1C8))(this, MEM64(MEM64(this) + 0x1D0), x2, x3, x4, x5, x6, x7);
            local_20 = t1;
            local_28 = x1;
            if ((t1 & 0xff) == 0) goto L_21BFCF8;
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x188))(this, MEM64(MEM64(this) + 0x190), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21BFC50;
            }
            if (this.SectorMap == 0) {
                x0 = t2;
                goto L_21BFD0C;
            }
            local_8 = 0;
            local_0 = 0;
            System.Nullable<Vector2>.ctor(sp, methodof(System.Nullable<Vector2>..ctor()));
            local_18 = 0;
            local_10 = 0;
            local_20 = 0;
            local_28 = 0;
            L_21BFC50:
            t3 = System.Nullable<Vector2>.get_Value((sp + 0x20));
            System.Nullable<Vector2>.get_Value((sp + 0x20));
            t4 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1B8))(this, MEM64(MEM64(this) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (f0 <= 0) {
                f8 = f0;
                f9 = f1;
                goto L_21BFCC0;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1B8))(this, MEM64(MEM64(this) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1B8))(this, MEM64(MEM64(this) + 0x1C0), x2, x3, x4, x5, x6, x7);
            f8 = (f0 > f0 ? f0 : f0);
            f9 = (f1 > f0 ? f1 : f0);
            L_21BFCC0:
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_21BFD0C;
            }
            t7 = UnityEngine.UI.Graphic.get_rectTransform(this.Image);
            Pixelfactor.IP.UI.Extensions.RectTransformExtensions.SetHeight(t7, 0);
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_21BFD0C;
            }
            t8 = UnityEngine.UI.Graphic.get_rectTransform(this.Image);
            Pixelfactor.IP.UI.Extensions.RectTransformExtensions.SetWidth(t8, 0);
            L_21BFCF8:
            return;
            L_21BFD0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BFD10 Offset: 0x21BFD10
        public virtual float get_MinDrawSize()
        {
            return this;
        }

        // RVA: 0x21BFD18 Offset: 0x21BFD18
        protected virtual Nullable<Vector2> GetSize()
        {
            return 0;
        }

        // RVA: 0x21BFD24 Offset: 0x21BFD24
        protected virtual Vector3 GetWorldPosition()
        {
            if (*(0x3B0666F) != 0) {
                x0 = this;
                goto L_21BFD48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_21BFD48:
            return x0;
        }

        // RVA: 0x21BFD68 Offset: 0x21BFD68
        protected virtual Vector3 GetRotation()
        {
            if (*(0x3B0666F) != 0) {
                x0 = this;
                goto L_21BFD8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_21BFD8C:
            return x0;
        }

        // RVA: 0x21BFDAC Offset: 0x21BFDAC
        protected virtual bool ShouldShowSprite()
        {
            return 1;
        }

        // RVA: 0x21BFDB4 Offset: 0x21BFDB4
        public bool get_IsSelectable()
        {
            return this.isSelectable;
        }

        // RVA: 0x21BFDBC Offset: 0x21BFDBC
        public void set_IsSelectable(bool value)
        {
            this.isSelectable = (value & 1);
            return;
        }

        // RVA: 0x21BFDC8 Offset: 0x21BFDC8
        public virtual void SetActivated(bool active)
        {
            if ((*(0x3B0C3B1) & 1) != 0) {
                x1 = active;
                x19 = active;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21BFE04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3B1) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21BFE04:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.Image;
                goto L_21BFE18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.Image;
            L_21BFE18:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_21BFE4C;
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_21BFE5C;
            }
            UnityEngine.Behaviour.set_enabled(this.Image, (active & 1)); // tail call
            return;
            L_21BFE4C:
            return;
            L_21BFE5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BFA38 Offset: 0x21BFA38
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
