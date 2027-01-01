// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 208
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class RollingTextUI : MonoBehaviour
    {
        // ---- Fields ----
        public AudioClip AudioClip; // 0x18
        public AudioSource AudioSource; // 0x20
        public float CharsPerSecond; // 0x28
        private double curExpiryTime; // 0x30
        private int currentCharCount; // 0x38
        private string currentText; // 0x40
        public float FadeOutTime; // 0x48
        public Text Label; // 0x50
        private double lastLetterPrint; // 0x58
        public bool PlayOnAwake; // 0x60
        public bool ShowExpiry; // 0x61
        public double ShowTime; // 0x68
        private RollingTextUI.ShowMessageState state; // 0x70
        private RollingTextUI.StateChangedHandler StateChanged; // 0x78
        public bool UseRealTime; // 0x80

        // ---- Methods ----

        // RVA: 0x1F99F9C Offset: 0x1F99F9C
        public void add_StateChanged(RollingTextUI.StateChangedHandler value)
        {
            if ((*(0x3B0B09D) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F99FD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.RollingTextUI.StateChangedHandler));
            *(0x3B0B09D) = 1;
            L_1F99FD0:
            x20 = (this + 0x78);
            x21 = this.StateChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.RollingTextUI.StateChangedHandler));
            L_1F99FDC:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F9A004;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F9A030;
            }
            x8 = t1;
            L_1F9A004:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F99FDC;
            }
            return;
            L_1F9A030:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F9A038 Offset: 0x1F9A038
        public void remove_StateChanged(RollingTextUI.StateChangedHandler value)
        {
            if ((*(0x3B0B09E) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F9A06C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.RollingTextUI.StateChangedHandler));
            *(0x3B0B09E) = 1;
            L_1F9A06C:
            x20 = (this + 0x78);
            x21 = this.StateChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.RollingTextUI.StateChangedHandler));
            L_1F9A078:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F9A0A0;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F9A0CC;
            }
            x8 = t1;
            L_1F9A0A0:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F9A078;
            }
            return;
            L_1F9A0CC:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F9A0D4 Offset: 0x1F9A0D4
        public RollingTextUI.ShowMessageState get_State()
        {
            return this.state;
        }

        // RVA: 0x1F9A0DC Offset: 0x1F9A0DC
        private void set_State(RollingTextUI.ShowMessageState value)
        {
            if (this.state == value) goto L_1F9A214;
            this.state = value;
            if (value > 3) {
                x1 = value;
                x19 = this;
                x20 = this.state;
                goto L_1F9A1C4;
            }
            goto (0x1f9a11c + MEM8(0x2b42d80[value])); // indirect jump / switch
            L_1F9A1C4:
            if (this.Label == 0) {
                x0 = this.Label;
                goto L_1F9A220;
            }
            t1 = UnityEngine.Component.get_gameObject(this.Label);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F9A220;
            }
            UnityEngine.GameObject.SetActive(t1, (this.state != 0 ? 1 : 0));
            if (this.StateChanged == 0) goto L_1F9A214;
            goto MEM64(this.StateChanged + 0x18); // indirect jump / switch
            L_1F9A214:
            return;
            L_1F9A220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9A224 Offset: 0x1F9A224
        private double CurrentGameTime()
        {
            if (this.UseRealTime == 0) goto L_1F9A234;
            return UnityEngine.Time.get_realtimeSinceStartupAsDouble(); // tail call
            L_1F9A234:
            return UnityEngine.Time.get_timeAsDouble(); // tail call
        }

        // RVA: 0x1F9A23C Offset: 0x1F9A23C
        public void Clear()
        {
            Pixelfactor.IP.UI.RollingTextUI.set_State(this, 0);
            if (this.Label == 0) {
                x0 = this.Label;
                goto L_1F9A26C;
            }
            goto MEM64(MEM64(this.Label) + 0x5E8); // indirect jump / switch
            L_1F9A26C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9A270 Offset: 0x1F9A270
        public void SetText(string text)
        {
            Pixelfactor.IP.UI.RollingTextUI.Clear(this);
            t1 = System.String.IsNullOrEmpty(text);
            if ((t1 & 1) == 0) {
                x19 = this;
                x20 = text;
                goto L_1F9A2A0;
            }
            return;
            L_1F9A2A0:
            this.currentText = text;
            IL2CPP_WRITE_BARRIER((this + 0x40), text);
            Pixelfactor.IP.UI.RollingTextUI.set_State(this, 1); // tail call
            return;
        }

        // RVA: 0x1F9A2C4 Offset: 0x1F9A2C4
        public void FinishBuilding()
        {
            if (this.currentText == 0) {
                x0 = this;
                goto L_1F9A2F0;
            }
            this.currentCharCount = MEM32(this.currentText + 0x10);
            Pixelfactor.IP.UI.RollingTextUI.set_State(this, 2);
            Pixelfactor.IP.UI.RollingTextUI.SetLabelText(this); // tail call
            return;
            L_1F9A2F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9A2F4 Offset: 0x1F9A2F4
        public void SetLabelText()
        {
            if (this.currentText == 0) {
                x0 = this.currentText;
                goto L_1F9A34C;
            }
            if (this.currentCharCount <= MEM32(this.currentText + 0x10)) {
                x0 = this.currentText;
                x2 = this.currentCharCount;
                x8 = this;
                goto L_1F9A31C;
            }
            return;
            L_1F9A31C:
            t1 = System.String.Substring(x0, 0, x2);
            if (this.Label == 0) {
                x0 = t1;
                goto L_1F9A34C;
            }
            goto MEM64(MEM64(this.Label) + 0x5E8); // indirect jump / switch
            L_1F9A34C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9A350 Offset: 0x1F9A350
        private void Awake()
        {
            if ((*(0x3B0B09F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F9A39C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("RollingTextUI missing Label Component" /* string literal */);
            *(0x3B0B09F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F9A39C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Label;
                goto L_1F9A3B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Label;
            L_1F9A3B0:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F9A3F4;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("RollingTextUI missing Label Component" /* string literal */);
                goto L_1F9A3E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("RollingTextUI missing Label Component" /* string literal */);
            L_1F9A3E4:
            UnityEngine.Debug.LogWarning(MEM64(x20), this);
            L_1F9A3F4:
            if (this.PlayOnAwake == 0) goto L_1F9A410;
            Pixelfactor.IP.UI.RollingTextUI.SetText(this, this.currentText); // tail call
            return;
            L_1F9A410:
            return;
        }

        // RVA: 0x1F9A41C Offset: 0x1F9A41C
        private void Update()
        {
            if ((*(0x3B0B0A0) & 1) != 0) {
                x19 = this;
                goto L_1F9A44C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B0A0) = 1;
            L_1F9A44C:
            if (this.state == 1) goto L_1F9A498;
            if (this.state == 2) goto L_1F9A47C;
            if (this.state != 3) goto L_1F9A66C;
            if (this.UseRealTime == 0) goto L_1F9A540;
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            f0 = t1;
            goto L_1F9A548;
            L_1F9A47C:
            if (this.ShowExpiry == 0) goto L_1F9A66C;
            if (this.UseRealTime == 0) goto L_1F9A574;
            t2 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            f0 = t2;
            goto L_1F9A57C;
            L_1F9A498:
            if (this.UseRealTime == 0) goto L_1F9A4AC;
            t3 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            f0 = t3;
            goto L_1F9A4B4;
            L_1F9A4AC:
            t4 = UnityEngine.Time.get_timeAsDouble();
            f0 = t4;
            L_1F9A4B4:
            if (*(0x3B080D4) != 0) {
                f8 = (? / this.CharsPerSecond);
                f9 = ((int)((f0 - this.lastLetterPrint)));
                goto L_1F9A4EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B080D4) = 1;
            f8 = (? / this.CharsPerSecond);
            f9 = ((int)((f0 - this.lastLetterPrint)));
            L_1F9A4EC:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 / f8);
                goto L_1F9A508;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 / f8);
            L_1F9A508:
            if ((((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) < 1) goto L_1F9A66C;
            if (this.UseRealTime == 0) {
                x20 = (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
                goto L_1F9A5A0;
            }
            t5 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            f0 = t5;
            x20 = (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            goto L_1F9A5A8;
            L_1F9A540:
            t6 = UnityEngine.Time.get_timeAsDouble();
            f0 = t6;
            L_1F9A548:
            if (f0 <= this.curExpiryTime) goto L_1F9A560;
            goto L_1F9A590;
            L_1F9A560:
            if (this.UseRealTime == 0) goto L_1F9A67C;
            t7 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            f0 = t7;
            goto L_1F9A684;
            L_1F9A574:
            t8 = UnityEngine.Time.get_timeAsDouble();
            f0 = t8;
            L_1F9A57C:
            if (f0 <= this.curExpiryTime) goto L_1F9A66C;
            L_1F9A590:
            Pixelfactor.IP.UI.RollingTextUI.set_State(this, 3); // tail call
            return;
            L_1F9A5A0:
            t9 = UnityEngine.Time.get_timeAsDouble();
            f0 = t9;
            L_1F9A5A8:
            this.lastLetterPrint = f0;
            this.currentCharCount = (this.currentCharCount + x20);
            if (this.currentText == 0) goto L_1F9A6C0;
            if ((this.currentCharCount + x20) <= MEM32(this.currentText + 0x10)) {
                x0 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F9A5E0;
            }
            Pixelfactor.IP.UI.RollingTextUI.FinishBuilding(this);
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_1F9A5E4;
            L_1F9A5E0:
            Pixelfactor.IP.UI.RollingTextUI.SetLabelText(x0);
            L_1F9A5E4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.AudioClip;
                goto L_1F9A5F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.AudioClip;
            L_1F9A5F8:
            t10 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t10 & 1) == 0) goto L_1F9A628;
            return Pixelfactor.IP.AudioHelper.PlaySound(this.AudioClip, 0); // tail call
            L_1F9A628:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.AudioSource;
                goto L_1F9A63C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.AudioSource;
            L_1F9A63C:
            t11 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t11 & 1) == 0) goto L_1F9A66C;
            if (this.AudioSource == 0) {
                x0 = this.AudioSource;
                goto L_1F9A6C0;
            }
            UnityEngine.AudioSource.Play(this.AudioSource); // tail call
            return;
            L_1F9A66C:
            return;
            L_1F9A67C:
            t12 = UnityEngine.Time.get_timeAsDouble();
            f0 = t12;
            L_1F9A684:
            Pixelfactor.IP.UI.Extensions.GraphicExtensions.SetAlpha(this.Label, 0); // tail call
            return;
            L_1F9A6C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9A6C4 Offset: 0x1F9A6C4
        public void .ctor()
        {
            this.CharsPerSecond = 0x41a00000;
            this.FadeOutTime = 0x3f800000;
            this.ShowExpiry = 1;
            this.ShowTime = 0x4008000000000000;
            this.UseRealTime = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
