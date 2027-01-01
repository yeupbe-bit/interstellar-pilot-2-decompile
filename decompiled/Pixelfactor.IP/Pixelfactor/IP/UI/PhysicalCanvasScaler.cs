// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 195
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class PhysicalCanvasScaler : MonoBehaviour
    {
        // ---- Fields ----
        private Canvas canvas; // 0x18
        private int oldScreenX; // 0x20
        private int oldScreenY; // 0x24
        public float ReferenceScreenHeight; // 0x28
        public float TargetScreenHeightInches; // 0x2C

        // ---- Methods ----

        // RVA: 0x1F97674 Offset: 0x1F97674
        public void UpdateCanvasScaleFactor()
        {
            Pixelfactor.IP.UI.PhysicalCanvasScaler.GetDesiredCanvasScaleFactor(this);
            if (this.canvas == 0) {
                x0 = this.canvas;
                goto L_1F97694;
            }
            UnityEngine.Canvas.set_scaleFactor(this.canvas, 0); // tail call
            return;
            L_1F97694:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F976E0 Offset: 0x1F976E0
        private void Start()
        {
            if ((*(0x3B0B07E) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Canvas>()));
                goto L_1F97714;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Canvas>()));
            *(0x3B0B07E) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Canvas>()));
            L_1F97714:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.canvas = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            Pixelfactor.IP.UI.PhysicalCanvasScaler.UpdateCanvasScaleFactor(this); // tail call
            return;
        }

        // RVA: 0x1F97698 Offset: 0x1F97698
        private float GetDesiredCanvasScaleFactor()
        {
            Pixelfactor.IP.Android.AndroidDisplayMetrics.GetMetrics();
            t1 = Pixelfactor.IP.Android.AndroidDisplayMetrics.get_PhysicalHeight();
            t2 = UnityEngine.Screen.get_height();
            return t2;
        }

        // RVA: 0x1F97758 Offset: 0x1F97758
        private void Update()
        {
            t1 = UnityEngine.Screen.get_width();
            if (t1 != this.oldScreenX) {
                x19 = this;
                goto L_1F97788;
            }
            t2 = UnityEngine.Screen.get_height();
            if (t2 == this.oldScreenY) goto L_1F977A8;
            L_1F97788:
            Pixelfactor.IP.UI.PhysicalCanvasScaler.UpdateCanvasScaleFactor(this);
            t3 = UnityEngine.Screen.get_height();
            this.oldScreenY = t3;
            t4 = UnityEngine.Screen.get_width();
            this.oldScreenX = t4;
            L_1F977A8:
            return;
        }

        // RVA: 0x1F97740 Offset: 0x1F97740
        private float GetPhysicalHeight()
        {
            Pixelfactor.IP.Android.AndroidDisplayMetrics.GetMetrics();
            return Pixelfactor.IP.Android.AndroidDisplayMetrics.get_PhysicalHeight(); // tail call
        }

        // RVA: 0x1F977B0 Offset: 0x1F977B0
        public void .ctor()
        {
            t1 = UnityEngine.Screen.get_width();
            this.oldScreenX = t1;
            t2 = UnityEngine.Screen.get_height();
            this.oldScreenY = t2;
            this.ReferenceScreenHeight = *(0x2B42D68);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
