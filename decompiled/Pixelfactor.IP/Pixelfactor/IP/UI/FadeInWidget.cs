// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 129
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class FadeInWidget : MonoBehaviour
    {
        // ---- Fields ----
        private Color fadeColor; // 0x18
        private float fadeProgress; // 0x28
        public float FadeRate; // 0x2C
        private Graphic graphic; // 0x30
        private Color initialColor; // 0x38
        private bool isFading; // 0x48
        private float lastRealTime; // 0x4C

        // ---- Methods ----

        // RVA: 0x1E6F9C8 Offset: 0x1E6F9C8
        private void Awake()
        {
            if ((*(0x3B0A476) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Graphic>()));
                goto L_1E6F9FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Graphic>()));
            *(0x3B0A476) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Graphic>()));
            L_1E6F9FC:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.graphic = t1;
            IL2CPP_WRITE_BARRIER((this + 0x30), t1);
            if (MEM64((this + 0x30)) == 0) {
                x0 = MEM64((this + 0x30));
                goto L_1E6FA54;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64((this + 0x30))) + 0x298))(MEM64((this + 0x30)), MEM64(MEM64(MEM64((this + 0x30))) + 0x2A0), x2, x3, x4, x5, x6, x7);
            this.initialColor = f0;
            MEM64(this + 0x40) = f1;
            MEM64(this + 0x40) = f2;
            this.isFading = f3;
            this.fadeColor = f0;
            MEM64(this + 0x20) = f1;
            MEM32(this + 0x20) = f2;
            MEM32(this + 0x24) = 0;
            return;
            L_1E6FA54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6FA58 Offset: 0x1E6FA58
        private void OnDisable()
        {
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6FA98;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(t1);
            if ((t2 & 1) == 0) {
                x19 = this;
                goto L_1E6FA80;
            }
            return;
            L_1E6FA80:
            this.isFading = 1;
            this.fadeProgress = 0;
            Pixelfactor.IP.UI.FadeInWidget.SetWidgetColor(this); // tail call
            return;
            L_1E6FA98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6FAFC Offset: 0x1E6FAFC
        private void OnEnable()
        {
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            this.lastRealTime = t1;
            return;
        }

        // RVA: 0x1E6FB18 Offset: 0x1E6FB18
        private void Update()
        {
            if (this.isFading == 0) goto L_1E6FB74;
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            t2 = UnityEngine.Time.get_realtimeSinceStartup();
            this.lastRealTime = t2;
            this.fadeProgress = (this.fadeProgress + ((t1 - this.lastRealTime) * this.FadeRate));
            Pixelfactor.IP.UI.FadeInWidget.SetWidgetColor(this);
            if (this.fadeProgress < ?) goto L_1E6FB74;
            this.isFading = 0;
            L_1E6FB74:
            return;
        }

        // RVA: 0x1E6FA9C Offset: 0x1E6FA9C
        private void SetWidgetColor()
        {
            if (this.graphic == 0) {
                x0 = this.graphic;
                goto L_1E6FAF8;
            }
            goto MEM64(MEM64(this.graphic) + 0x2A8); // indirect jump / switch
            L_1E6FAF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6FB80 Offset: 0x1E6FB80
        public void .ctor()
        {
            this.fadeColor = ?;
            this.FadeRate = 0x3f800000;
            this.initialColor = ?;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
