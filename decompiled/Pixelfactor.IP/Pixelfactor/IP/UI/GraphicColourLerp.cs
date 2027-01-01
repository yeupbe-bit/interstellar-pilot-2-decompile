// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 137
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class GraphicColourLerp : MonoBehaviour
    {
        // ---- Fields ----
        public float Duration; // 0x18
        private float elapsedTime; // 0x1C
        public Color EndColor; // 0x20
        public Graphic Graphic; // 0x30
        public bool IgnoreTimeScale; // 0x38
        public Color StartColor; // 0x3C
        private Color initialColor; // 0x4C
        public bool MultiplyInitialColor; // 0x5C

        // ---- Methods ----

        // RVA: 0x1E708D0 Offset: 0x1E708D0
        private void Awake()
        {
            if (this.Graphic == 0) {
                x0 = this.Graphic;
                goto L_1E70900;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.Graphic) + 0x298))(this.Graphic, MEM64(MEM64(this.Graphic) + 0x2A0), x2, x3, x4, x5, x6, x7);
            this.initialColor = f0;
            MEM64(this + 0x54) = f1;
            MEM64(this + 0x54) = f2;
            this.MultiplyInitialColor = f3;
            return;
            L_1E70900:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6C848 Offset: 0x1E6C848
        public void Complete()
        {
            this.elapsedTime = this.Duration;
            Pixelfactor.IP.UI.GraphicColourLerp.SetColor(this, this.Graphic); // tail call
            return;
        }

        // RVA: 0x1E70930 Offset: 0x1E70930
        public void Reset()
        {
            if ((*(0x3B0A481) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E70964;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A481) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E70964:
            this.elapsedTime = min(this.Duration, 0);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Graphic;
                goto L_1E70988;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Graphic;
            L_1E70988:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E709B0;
            Pixelfactor.IP.UI.GraphicColourLerp.SetColor(this, this.Graphic); // tail call
            return;
            L_1E709B0:
            return;
        }

        // RVA: 0x1E709DC Offset: 0x1E709DC
        private void Update()
        {
            if ((*(0x3B0A482) & 1) != 0) {
                x19 = this;
                goto L_1E70A0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A482) = 1;
            L_1E70A0C:
            if (this.IgnoreTimeScale == 0) {
                f8 = this.elapsedTime;
                x0 = 0;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E70A2C;
            }
            t1 = UnityEngine.Time.get_unscaledDeltaTime();
            f0 = t1;
            f8 = this.elapsedTime;
            x20 = &slot(typeof(UnityEngine.Object));
            goto L_1E70A30;
            L_1E70A2C:
            t2 = UnityEngine.Time.get_deltaTime();
            f0 = t2;
            L_1E70A30:
            this.elapsedTime = ((f8 + f0) >= 0 ? (this.Duration < 0 ? this.Duration : (f8 + f0)) : 0);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Graphic;
                goto L_1E70A64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Graphic;
            L_1E70A64:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1E70A90;
            Pixelfactor.IP.UI.GraphicColourLerp.SetColor(this, this.Graphic); // tail call
            return;
            L_1E70A90:
            return;
        }

        // RVA: 0x1E70928 Offset: 0x1E70928
        private void UpdateColor()
        {
            Pixelfactor.IP.UI.GraphicColourLerp.SetColor(this, this.Graphic); // tail call
            return;
        }

        // RVA: 0x1E70AA0 Offset: 0x1E70AA0
        private void SetColor(Graphic graphic)
        {
            if (this.MultiplyInitialColor == 0) {
                f0 = (this.StartColor + ((this.EndColor - this.StartColor) * ((this.elapsedTime / this.Duration) >= 0 ? min((this.elapsedTime / this.Duration), ?) : 0)));
                x0 = this;
                x1 = graphic;
                x8 = graphic;
                goto L_1E70AF4;
            }
            if (graphic == 0) goto L_1E70B1C;
            f0 = ((this.StartColor + ((this.EndColor - this.StartColor) * ((this.elapsedTime / this.Duration) >= 0 ? min((this.elapsedTime / this.Duration), ?) : 0))) * this.initialColor);
            x9 = MEM64(graphic);
            goto L_1E70AFC;
            L_1E70AF4:
            if (graphic == 0) goto L_1E70B1C;
            x9 = MEM64(graphic);
            L_1E70AFC:
            goto MEM64(x9 + 0x2A8); // indirect jump / switch
            L_1E70B1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6CC6C Offset: 0x1E6CC6C
        public bool get_IsComplete()
        {
            return ((this.elapsedTime / this.Duration) >= ? ? 1 : 0);
        }

        // RVA: 0x1E70B20 Offset: 0x1E70B20
        public float get_Progress()
        {
            return this;
        }

        // RVA: 0x1E70904 Offset: 0x1E70904
        public void set_Progress(float value)
        {
            this.elapsedTime = ((f0 >= 0 ? min(f0, ?) : 0) * this.Duration);
            return;
        }

        // RVA: 0x1E70B2C Offset: 0x1E70B2C
        public float get_ElapsedTime()
        {
            return this;
        }

        // RVA: 0x1E709BC Offset: 0x1E709BC
        public void set_ElapsedTime(float value)
        {
            this.elapsedTime = (f0 >= 0 ? (this.Duration < 0 ? this.Duration : f0) : 0);
            return;
        }

        // RVA: 0x1E70B34 Offset: 0x1E70B34
        public void .ctor()
        {
            this.Duration = 0x40400000;
            this.EndColor = ?;
            this.IgnoreTimeScale = 1;
            this.StartColor = *(0x2B42020);
            this.initialColor = ?;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
