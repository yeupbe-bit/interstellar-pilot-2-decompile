// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 240
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ScreenSizeToScale : MonoBehaviour
    {
        // ---- Fields ----
        private int x; // 0x18
        private int y; // 0x1C

        // ---- Methods ----

        // RVA: 0x20A8098 Offset: 0x20A8098
        public void Apply()
        {
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_20A8108;
            }
            UnityEngine.Transform.get_localScale(t1);
            t2 = UnityEngine.Screen.get_width();
            t3 = UnityEngine.Screen.get_height();
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_20A8108;
            }
            UnityEngine.Transform.set_localScale(t4, 0); // tail call
            return;
            L_20A8108:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A810C Offset: 0x20A810C
        private void Update()
        {
            t1 = UnityEngine.Screen.get_width();
            if (t1 != this.x) {
                x19 = this;
                goto L_20A8144;
            }
            t2 = UnityEngine.Screen.get_height();
            if (t2 != this.y) goto L_20A8144;
            return;
            L_20A8144:
            t3 = UnityEngine.Screen.get_width();
            this.x = t3;
            t4 = UnityEngine.Screen.get_height();
            this.y = t4;
            Pixelfactor.IP.UI.ScreenSizeToScale.Apply(this); // tail call
            return;
        }

        // RVA: 0x20A8168 Offset: 0x20A8168
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
