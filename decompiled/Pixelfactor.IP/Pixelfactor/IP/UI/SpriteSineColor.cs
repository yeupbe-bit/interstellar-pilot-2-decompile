// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 270
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class SpriteSineColor : MonoBehaviour
    {
        // ---- Fields ----
        public Color from; // 0x18
        public float Speed; // 0x28
        public Color to; // 0x2C
        public bool UseRealTime; // 0x3C
        private Graphic widget; // 0x40

        // ---- Methods ----

        // RVA: 0x20AF35C Offset: 0x20AF35C
        private void Awake()
        {
            if ((*(0x3B0B993) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Graphic>()));
                goto L_20AF390;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Graphic>()));
            *(0x3B0B993) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Graphic>()));
            L_20AF390:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.widget = t1;
            IL2CPP_WRITE_BARRIER((this + 0x40), t1); // tail call
            return;
        }

        // RVA: 0x20AF3B4 Offset: 0x20AF3B4
        private void Update()
        {
            t1 = Pixelfactor.IP.UI.SpriteSineColor.GetColor(this);
            if (this.widget == 0) {
                x0 = t1;
                goto L_20AF3DC;
            }
            goto MEM64(MEM64(this.widget) + 0x2A8); // indirect jump / switch
            L_20AF3DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AF3E0 Offset: 0x20AF3E0
        public Color GetColor()
        {
            if (this.UseRealTime == 0) {
                x19 = this;
                goto L_20AF3FC;
            }
            UnityEngine.Time.get_realtimeSinceStartup();
            goto L_20AF404;
            L_20AF3FC:
            UnityEngine.Time.get_time();
            L_20AF404:
        }

        // RVA: 0x20AF448 Offset: 0x20AF448
        public void Reset()
        {
            if (this.widget == 0) {
                x0 = this.widget;
                goto L_20AF474;
            }
            goto MEM64(MEM64(this.widget) + 0x2A8); // indirect jump / switch
            L_20AF474:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AF410 Offset: 0x20AF410
        private Color GetColor(float elapsedTime)
        {
            local_0 = (f17 * f0);
            t1 = Pixelfactor.IP.UI.SpriteSineColor.GetColor(this, elapsedTime, x2);
            return t1;
        }

        // RVA: 0x20AF478 Offset: 0x20AF478
        public static Color GetColor(Color from, Color to, float elapsedTime)
        {
            t1 = Pixelfactor.Maths.Sine01(0);
            return x0;
        }

        // RVA: 0x20AF518 Offset: 0x20AF518
        public void .ctor()
        {
            this.from = ?;
            this.Speed = ?;
            MEM32(this + 0x38) = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
