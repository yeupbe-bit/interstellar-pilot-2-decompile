// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 263
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class SimpleFader : MonoBehaviour
    {
        // ---- Fields ----
        public bool DestroyOnComplete; // 0x18
        private float elapsedTime; // 0x1C
        public Color EndColor; // 0x20
        public float FadeDuration; // 0x30
        public bool PlayOnAwake; // 0x34
        public Color StartColor; // 0x38
        private SimpleFader.FadeState state; // 0x48
        public Texture2D Texture; // 0x50
        public bool UseRealTime; // 0x58
        public float WaitDuration; // 0x5C
        private SimpleFader.FadeCompleteHandler FadeComplete; // 0x60

        // ---- Methods ----

        // RVA: 0x20ADB70 Offset: 0x20ADB70
        public void add_FadeComplete(SimpleFader.FadeCompleteHandler value)
        {
            if ((*(0x3B0B97B) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_20ADBA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.SimpleFader.FadeCompleteHandler));
            *(0x3B0B97B) = 1;
            L_20ADBA4:
            x20 = (this + 0x60);
            x21 = this.FadeComplete;
            x22 = &slot(typeof(Pixelfactor.IP.UI.SimpleFader.FadeCompleteHandler));
            L_20ADBB0:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_20ADBD8;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_20ADC04;
            }
            x8 = t1;
            L_20ADBD8:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_20ADBB0;
            }
            return;
            L_20ADC04:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x20ADC0C Offset: 0x20ADC0C
        public void remove_FadeComplete(SimpleFader.FadeCompleteHandler value)
        {
            if ((*(0x3B0B97C) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_20ADC40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.SimpleFader.FadeCompleteHandler));
            *(0x3B0B97C) = 1;
            L_20ADC40:
            x20 = (this + 0x60);
            x21 = this.FadeComplete;
            x22 = &slot(typeof(Pixelfactor.IP.UI.SimpleFader.FadeCompleteHandler));
            L_20ADC4C:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_20ADC74;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_20ADCA0;
            }
            x8 = t1;
            L_20ADC74:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_20ADC4C;
            }
            return;
            L_20ADCA0:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x20ADCA8 Offset: 0x20ADCA8
        public SimpleFader.FadeState get_State()
        {
            return this.state;
        }

        // RVA: 0x20ADCB0 Offset: 0x20ADCB0
        public void set_State(SimpleFader.FadeState value)
        {
            this.state = value;
            this.elapsedTime = 0;
            return;
        }

        // RVA: 0x20ADCBC Offset: 0x20ADCBC
        public void StartFade()
        {
            this.state = 1;
            this.elapsedTime = 0;
            return;
        }

        // RVA: 0x20ADCCC Offset: 0x20ADCCC
        private void Awake()
        {
            if (this.PlayOnAwake == 0) goto L_20ADCE0;
            this.state = 1;
            this.elapsedTime = 0;
            L_20ADCE0:
            return;
        }

        // RVA: 0x20ADCE4 Offset: 0x20ADCE4
        private float GetDeltaTime()
        {
            if (this.UseRealTime == 0) goto L_20ADCF4;
            return RealTime.get_deltaTime(); // tail call
            L_20ADCF4:
            return UnityEngine.Time.get_deltaTime(); // tail call
        }

        // RVA: 0x20ADCFC Offset: 0x20ADCFC
        private void Update()
        {
            if (this.UseRealTime == 0) {
                f8 = this.elapsedTime;
                x0 = 0;
                x19 = this;
                goto L_20ADD20;
            }
            t1 = RealTime.get_deltaTime();
            f0 = t1;
            f8 = this.elapsedTime;
            goto L_20ADD24;
            L_20ADD20:
            t2 = UnityEngine.Time.get_deltaTime();
            f0 = t2;
            L_20ADD24:
            this.elapsedTime = (f8 + f0);
            if (this.state == 2) {
                f0 = (f8 + f0);
                goto L_20ADD5C;
            }
            if (this.state != 1) goto L_20ADD78;
            if ((f8 + f0) <= this.WaitDuration) goto L_20ADD78;
            this.state = 2;
            this.elapsedTime = 0;
            goto L_20ADD78;
            L_20ADD5C:
            if (f0 <= this.FadeDuration) goto L_20ADD78;
            Pixelfactor.IP.UI.SimpleFader.OnFadeComplete(this); // tail call
            return;
            L_20ADD78:
            return;
        }

        // RVA: 0x20ADD84 Offset: 0x20ADD84
        private void OnFadeComplete()
        {
            if ((*(0x3B0B97D) & 1) != 0) {
                x19 = this;
                goto L_20ADDB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B97D) = 1;
            L_20ADDB0:
            this.state = 3;
            this.elapsedTime = 0;
            if (this.FadeComplete == 0) goto L_20ADDD8;
            t1 = INDIRECT_CALL(MEM64(this.FadeComplete + 0x18))(MEM64(this.FadeComplete + 0x40), this, MEM64(this.FadeComplete + 0x28), x3, x4, x5, x6, x7);
            L_20ADDD8:
            if (this.DestroyOnComplete == 0) goto L_20ADE20;
            t2 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                goto L_20ADE0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            L_20ADE0C:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
            L_20ADE20:
            return;
        }

        // RVA: 0x20ADE2C Offset: 0x20ADE2C
        private void OnGUI()
        {
            if ((*(0x3B0B97E) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0b000;
                goto L_20ADE5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GUI));
            *(0x3B0B97E) = 1;
            x20 = 0x3b0b000;
            L_20ADE5C:
            if (this.state == 2) {
                x8 = &slot(typeof(UnityEngine.GUI));
                goto L_20ADE9C;
            }
            if (this.state != 1) goto L_20ADF60;
            if (MEM32(typeof(UnityEngine.GUI) + 0xE0) != 0) {
                f0 = this.StartColor;
                goto L_20ADE94;
            }
            local_0 = this.StartColor;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.GUI));
            f0 = this.StartColor;
            L_20ADE94:
            x20 = (sp + 0x20);
            goto L_20ADEEC;
            L_20ADE9C:
            if (MEM32(MEM64(x8) + 0xE0) != 0) {
                f0 = (this.StartColor + ((this.EndColor - this.StartColor) * ((this.elapsedTime / this.FadeDuration) >= 0 ? min((this.elapsedTime / this.FadeDuration), ?) : 0)));
                goto L_20ADEE8;
            }
            local_0 = (this.StartColor + ((this.EndColor - this.StartColor) * ((this.elapsedTime / this.FadeDuration) >= 0 ? min((this.elapsedTime / this.FadeDuration), ?) : 0)));
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            f0 = (this.StartColor + ((this.EndColor - this.StartColor) * ((this.elapsedTime / this.FadeDuration) >= 0 ? min((this.elapsedTime / this.FadeDuration), ?) : 0)));
            L_20ADEE8:
            x20 = (sp + 0x10);
            L_20ADEEC:
            UnityEngine.GUI.set_color(0);
            t1 = UnityEngine.Screen.get_width();
            t2 = UnityEngine.Screen.get_height();
            MEM64(x20) = 0;
            MEM64(x20 + 0x8) = 0;
            UnityEngine.Rect.ctor(x20, 0, x2, x3, x4);
            UnityEngine.GUI.DrawTexture(this.Texture, 0);
            UnityEngine.GUI.set_color(0);
            L_20ADF60:
            return;
        }

        // RVA: 0x20ADF70 Offset: 0x20ADF70
        public void .ctor()
        {
            this.FadeDuration = 0x40000000;
            this.StartColor = ?;
            this.UseRealTime = 1;
            this.EndColor = *(0x2B41810);
            this.WaitDuration = 0x40000000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
