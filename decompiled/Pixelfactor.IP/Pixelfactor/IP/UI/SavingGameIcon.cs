// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 209
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class SavingGameIcon : MonoBehaviour
    {
        // ---- Fields ----
        public Image Image; // 0x18
        private float enabledRealTime; // 0x20
        public float FlashRate; // 0x24
        public float MinAlpha; // 0x28
        public float MaxAlpha; // 0x2C
        public float Duration; // 0x30

        // ---- Methods ----

        // RVA: 0x1F9A8B0 Offset: 0x1F9A8B0
        public void Awake()
        {
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_1F9A8CC;
            }
            UnityEngine.Behaviour.set_enabled(this.Image, 0); // tail call
            return;
            L_1F9A8CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9A8D0 Offset: 0x1F9A8D0
        public void Activate()
        {
            UnityEngine.Behaviour.set_enabled(this, 1);
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_1F9A90C;
            }
            UnityEngine.Behaviour.set_enabled(this.Image, 1);
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            this.enabledRealTime = t1;
            return;
            L_1F9A90C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9A910 Offset: 0x1F9A910
        private void Update()
        {
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            t2 = sinf(((t1 - this.enabledRealTime) * this.FlashRate));
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_1F9A9CC;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.Image) + 0x2A8))(this.Image, MEM64(MEM64(this.Image) + 0x2B0), x2, x3, x4, x5, x6, x7);
            t4 = UnityEngine.Time.get_realtimeSinceStartup();
            if ((t4 - this.enabledRealTime) <= this.Duration) goto L_1F9A9C4;
            UnityEngine.Behaviour.set_enabled(this, 0);
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_1F9A9CC;
            }
            UnityEngine.Behaviour.set_enabled(this.Image, 0); // tail call
            return;
            L_1F9A9C4:
            return;
            L_1F9A9CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9A9D0 Offset: 0x1F9A9D0
        public void .ctor()
        {
            this.FlashRate = *(0x2B42D70);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
