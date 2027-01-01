// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.SectorMap
// TypeDefIndex: 524
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.SectorMap
{
    public class SectorMapGridLineItem : SectorMapItem
    {
        // ---- Fields ----
        public SectorMapGridLineItem.OrientationMode Orientation; // 0x30
        public Vector3 WorldPosition; // 0x34
        public float Thickness; // 0x40

        // ---- Methods ----

        // RVA: 0x21BF928 Offset: 0x21BF928
        protected override Vector3 GetWorldPosition()
        {
            return this;
        }

        // RVA: 0x21BF934 Offset: 0x21BF934
        protected override Vector3 GetRotation()
        {
            if (this.Orientation == 0) {
                x0 = this;
                goto L_21BF97C;
            }
            if (*(0x3B0666F) != 0) goto L_21BF960;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_21BF960:
            goto L_21BF98C;
            L_21BF97C:
            L_21BF98C:
            return x0;
        }

        // RVA: 0x21BF994 Offset: 0x21BF994
        protected override void AppySize()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_21BFA1C;
            }
            t1 = UnityEngine.UI.Graphic.get_rectTransform(MEM64(this + 0x20));
            t2 = Pixelfactor.IP.UI.Extensions.RectTransformExtensions.GetWidth(t1);
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21BFA1C;
            }
            t3 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.GetMapWorldRadius(MEM64(this + 0x28));
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_21BFA1C;
            }
            t4 = UnityEngine.UI.Graphic.get_rectTransform(MEM64(this + 0x20));
            if (MEM64(this + 0x28) == 0) {
                x0 = t4;
                goto L_21BFA1C;
            }
            Pixelfactor.IP.UI.Extensions.RectTransformExtensions.SetHeight(t4, 0);
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_21BFA1C;
            }
            UnityEngine.UI.Graphic.get_rectTransform(MEM64(this + 0x20));
            Pixelfactor.IP.UI.Extensions.RectTransformExtensions.SetWidth(x0, 0); // tail call
            return;
            L_21BFA1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BFA20 Offset: 0x21BFA20
        public override float get_MinDrawSize()
        {
            return this;
        }

        // RVA: 0x21BFA28 Offset: 0x21BFA28
        public void .ctor()
        {
            this.Thickness = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
