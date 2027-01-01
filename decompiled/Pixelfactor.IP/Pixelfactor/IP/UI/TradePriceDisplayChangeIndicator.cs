// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 288
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class TradePriceDisplayChangeIndicator : MonoBehaviour
    {
        // ---- Fields ----
        public Image DisplayImage; // 0x18
        public bool PositiveChange; // 0x20
        public bool GoodChange; // 0x21
        private float onEnableTime; // 0x24
        public float ShowDuration; // 0x28
        public float VisibleThreshold; // 0x2C
        public float BlinkRate; // 0x30
        public EngineASX Engine; // 0x38

        // ---- Methods ----

        // RVA: 0x20B2F44 Offset: 0x20B2F44
        private void Awake()
        {
            if (this.DisplayImage == 0) {
                x0 = this.DisplayImage;
                goto L_20B2F6C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.DisplayImage);
            if (t1 == 0) {
                x0 = t1;
                goto L_20B2F6C;
            }
            UnityEngine.GameObject.SetActive(t1, 0); // tail call
            return;
            L_20B2F6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B2F70 Offset: 0x20B2F70
        private void OnEnable()
        {
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            this.onEnableTime = t1;
        }

        // RVA: 0x20B30A4 Offset: 0x20B30A4
        private void Update()
        {
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            if ((t1 - this.onEnableTime) <= this.ShowDuration) {
                f8 = (t1 - this.onEnableTime);
                x19 = this;
                goto L_20B30E4;
            }
            t2 = UnityEngine.Component.get_gameObject(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_20B3128;
            }
            goto L_20B3114;
            L_20B30E4:
            if (this.DisplayImage == 0) {
                x0 = this.DisplayImage;
                goto L_20B3128;
            }
            t3 = UnityEngine.Component.get_gameObject(this.DisplayImage);
            if (t3 == 0) {
                x0 = t3;
                goto L_20B3128;
            }
            t4 = sinf((f8 * this.BlinkRate));
            L_20B3114:
            UnityEngine.GameObject.SetActive(t3, (t4 > this.VisibleThreshold ? 1 : 0)); // tail call
            return;
            L_20B3128:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B2EC8 Offset: 0x20B2EC8
        public void Show()
        {
            Pixelfactor.IP.UI.TradePriceDisplayChangeIndicator.RefreshAppearance(this);
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_20B2F24;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(t1);
            if ((t2 & 1) == 0) {
                x19 = this;
                goto L_20B2F04;
            }
            t3 = UnityEngine.Time.get_realtimeSinceStartup();
            this.onEnableTime = t3;
            return;
            L_20B2F04:
            t4 = UnityEngine.Component.get_gameObject(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_20B2F24;
            }
            UnityEngine.GameObject.SetActive(t4, 1); // tail call
            return;
            L_20B2F24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B2F90 Offset: 0x20B2F90
        private void RefreshAppearance()
        {
            if ((*(0x3B0B9B1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20B2FC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9B1) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20B2FC4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Engine;
                goto L_20B2FD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Engine;
            L_20B2FD8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B304C;
            if (this.Engine == 0) {
                x0 = t1;
                goto L_20B30A0;
            }
            if (this.GoodChange == 0) {
                x0 = this.DisplayImage;
                x11 = this.Engine;
                x8 = this.GoodChange;
                goto L_20B3018;
            }
            if (this.DisplayImage != 0) {
                x0 = this.DisplayImage;
                x10 = (this.Engine + 0x310);
                x11 = (this.Engine + 0x314);
                x8 = (this.Engine + 0x308);
                x9 = (this.Engine + 0x30c);
                goto L_20B302C;
            }
            x0 = this.DisplayImage;
            goto L_20B30A0;
            L_20B3018:
            if (x0 == 0) goto L_20B30A0;
            x10 = (x11 + 0x330);
            x11 = (x11 + 0x334);
            x8 = (x11 + 0x328);
            x9 = (x11 + 0x32c);
            L_20B302C:
            t2 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x2A8))(x0, MEM64(MEM64(x0) + 0x2B0), x2, x3, x4, x5, x6, x7);
            L_20B304C:
            if (this.DisplayImage == 0) {
                x0 = this.DisplayImage;
                goto L_20B30A0;
            }
            t3 = UnityEngine.UI.Graphic.get_rectTransform(this.DisplayImage);
            t4 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t3 == 0) {
                x0 = t4;
                goto L_20B30A0;
            }
            UnityEngine.Transform.set_localRotation(t3, 0); // tail call
            return;
            L_20B30A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B312C Offset: 0x20B312C
        public void ResetTime()
        {
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            this.onEnableTime = t1;
            return;
        }

        // RVA: 0x20B3148 Offset: 0x20B3148
        public void .ctor()
        {
            this.PositiveChange = 0x101;
            this.ShowDuration = 0x40000000;
            this.BlinkRate = 0x41000000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
