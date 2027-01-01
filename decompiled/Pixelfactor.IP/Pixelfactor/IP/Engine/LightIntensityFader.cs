// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1311
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class LightIntensityFader : MonoBehaviour
    {
        // ---- Fields ----
        public LightIntensityFaderOption FaderOption; // 0x18
        public float Duration; // 0x1C
        private float startTime; // 0x20
        private float startIntensity; // 0x24
        private Light ourLight; // 0x28

        // ---- Methods ----

        // RVA: 0x1FA894C Offset: 0x1FA894C
        private void Awake()
        {
            if ((*(0x3B0B15D) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Light>()));
                goto L_1FA8980;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Light>()));
            *(0x3B0B15D) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Light>()));
            L_1FA8980:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.ourLight = t1;
            IL2CPP_WRITE_BARRIER((this + 0x28), t1);
            if (MEM64((this + 0x28)) == 0) {
                x0 = MEM64((this + 0x28));
                goto L_1FA89C0;
            }
            t2 = UnityEngine.Light.get_intensity(MEM64((this + 0x28)));
            this.startIntensity = t2;
            return;
            L_1FA89C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA89C4 Offset: 0x1FA89C4
        private void OnEnable()
        {
            t1 = UnityEngine.Time.get_time();
            this.startTime = t1;
            return;
        }

        // RVA: 0x1FA89E0 Offset: 0x1FA89E0
        private void Update()
        {
            t1 = UnityEngine.Time.get_time();
            if ((t1 - this.startTime) <= this.Duration) {
                f0 = (t1 - this.startTime);
                f1 = this.Duration;
                x19 = this;
                goto L_1FA8A0C;
            }
            Pixelfactor.IP.Engine.LightIntensityFader.Finish(this); // tail call
            return;
            L_1FA8A0C:
            if (this.ourLight == 0) {
                x0 = this.ourLight;
                goto L_1FA8A34;
            }
            UnityEngine.Light.set_intensity(this.ourLight, 0); // tail call
            return;
            L_1FA8A34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA8A38 Offset: 0x1FA8A38
        public void Finish()
        {
            if ((*(0x3B0B15E) & 1) != 0) {
                x19 = this;
                goto L_1FA8A64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B15E) = 1;
            L_1FA8A64:
            if (this.FaderOption == 1) goto L_1FA8AB4;
            if (this.FaderOption != 0) goto L_1FA8AD8;
            t1 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_1FA8AA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_1FA8AA0:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
            L_1FA8AB4:
            t2 = UnityEngine.Component.get_gameObject(x19);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FA8AE4;
            }
            UnityEngine.GameObject.SetActive(t2, 0); // tail call
            return;
            L_1FA8AD8:
            return;
            L_1FA8AE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA8AE8 Offset: 0x1FA8AE8
        public void .ctor()
        {
            this.Duration = 0x40400000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
