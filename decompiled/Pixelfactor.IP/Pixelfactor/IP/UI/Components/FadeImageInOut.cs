// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Components
// TypeDefIndex: 939
// ============================================================================
namespace Pixelfactor.IP.UI.Components
{
    public class FadeImageInOut : MonoBehaviour
    {
        // ---- Fields ----
        public Image Image; // 0x18
        public bool ForwardDirection; // 0x20
        private float currentElapsedTime; // 0x24
        public float Duration; // 0x28
        public float FadeDuration; // 0x2C
        private Color startColor; // 0x30

        // ---- Methods ----

        // RVA: 0x1EBEBE8 Offset: 0x1EBEBE8
        private void Awake()
        {
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_1EBEC18;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.Image) + 0x298))(this.Image, MEM64(MEM64(this.Image) + 0x2A0), x2, x3, x4, x5, x6, x7);
            this.startColor = f0;
            MEM64(this + 0x38) = f1;
            MEM64(this + 0x38) = f2;
            MEM64(this + 0x40) = f3;
            return;
            L_1EBEC18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBEC1C Offset: 0x1EBEC1C
        private void Update()
        {
            t1 = UnityEngine.Time.get_deltaTime();
            this.currentElapsedTime = (this.currentElapsedTime + t1);
            if ((this.currentElapsedTime + t1) <= this.Duration) {
                f0 = (this.currentElapsedTime + t1);
                x19 = this;
                goto L_1EBEC50;
            }
            this.currentElapsedTime = 0;
            f0 = 0;
            L_1EBEC50:
            if (this.ForwardDirection == 0) {
                f3 = MEM32(this + 0x3C);
                f4 = ((f0 / this.FadeDuration) >= 0 ? min((f0 / this.FadeDuration), ?) : 0);
                f5 = ?;
                x0 = this.Image;
                goto L_1EBEC90;
            }
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_1EBECBC;
            }
            f3 = MEM32(this + 0x3C);
            f4 = ((f0 / this.FadeDuration) >= 0 ? min((f0 / this.FadeDuration), ?) : 0);
            x8 = MEM64(this.Image);
            goto L_1EBECA4;
            L_1EBEC90:
            if (x0 == 0) goto L_1EBECBC;
            f4 = (f5 - f4);
            x8 = MEM64(x0);
            L_1EBECA4:
            goto MEM64(x8 + 0x2A8); // indirect jump / switch
            L_1EBECBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBECC0 Offset: 0x1EBECC0
        private void OnDisable()
        {
            this.currentElapsedTime = 0;
            return;
        }

        // RVA: 0x1EBECC8 Offset: 0x1EBECC8
        public void .ctor()
        {
            this.ForwardDirection = 1;
            this.Duration = *(0x2B41758);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
