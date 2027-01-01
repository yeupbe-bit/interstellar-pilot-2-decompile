// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 58
// ============================================================================
namespace Pixelfactor.IP
{
    public class TweenLightColor : MonoBehaviour
    {
        // ---- Fields ----
        public Color Color1; // 0x18
        public Color Color2; // 0x28
        public float Duration; // 0x38
        private Light tweenLight; // 0x40

        // ---- Methods ----

        // RVA: 0x1D6F584 Offset: 0x1D6F584
        private void Awake()
        {
            if ((*(0x3B09CFF) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Light>()));
                goto L_1D6F5B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Light>()));
            *(0x3B09CFF) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Light>()));
            L_1D6F5B8:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.tweenLight = t1;
            IL2CPP_WRITE_BARRIER((this + 0x40), t1); // tail call
            return;
        }

        // RVA: 0x1D6F5DC Offset: 0x1D6F5DC
        private void Update()
        {
            UnityEngine.Time.get_time();
            t1 = Pixelfactor.Maths.Sine01(0);
            if (this.tweenLight == 0) goto L_1D6F654;
            UnityEngine.Light.set_color(this.tweenLight, 0); // tail call
            return;
            L_1D6F654:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6F658 Offset: 0x1D6F658
        public void .ctor()
        {
            this.Color1 = ?;
            this.Color2 = *(0x2B41810);
            this.Duration = 0x40000000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
