// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 164
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class LoadingWidgetUI : MonoBehaviour
    {
        // ---- Fields ----
        public Transform TransformToRotate; // 0x18
        public float TimeBetweenRotation; // 0x20
        private float lastRotateTime; // 0x24

        // ---- Methods ----

        // RVA: 0x1F873F8 Offset: 0x1F873F8
        private void Update()
        {
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            if (t1 <= (this.lastRotateTime + this.TimeBetweenRotation)) goto L_1F8742C;
            Pixelfactor.IP.UI.LoadingWidgetUI.RotateWidget(this);
            t2 = UnityEngine.Time.get_realtimeSinceStartup();
            this.lastRotateTime = t2;
            L_1F8742C:
            return;
        }

        // RVA: 0x1F87434 Offset: 0x1F87434
        private void RotateWidget()
        {
            if (this.TransformToRotate == 0) {
                x0 = this.TransformToRotate;
                goto L_1F8745C;
            }
            UnityEngine.Transform.Rotate(this.TransformToRotate, 0); // tail call
            return;
            L_1F8745C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F87460 Offset: 0x1F87460
        public void .ctor()
        {
            this.TimeBetweenRotation = 0x3dcc;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
