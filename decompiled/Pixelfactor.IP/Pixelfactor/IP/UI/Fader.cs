// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 133
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class Fader : MonoBehaviour
    {
        // ---- Fields ----
        public Color EndColor; // 0x18
        public float FadeDuration; // 0x28
        public Color InitialColor; // 0x2C
        public bool StartAnimOnInitialise; // 0x3C
        private Fader.SplashState state; // 0x40
        private float stateChangeTime; // 0x44
        public Fader.TextureStretchMode StretchMode; // 0x48
        public Texture2D Texture; // 0x50
        public float WaitTime; // 0x58
        private Fader.FinishedHandler Finished; // 0x60

        // ---- Methods ----

        // RVA: 0x1E6FB9C Offset: 0x1E6FB9C
        public void add_Finished(Fader.FinishedHandler value)
        {
            if ((*(0x3B0A477) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1E6FBD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Fader.FinishedHandler));
            *(0x3B0A477) = 1;
            L_1E6FBD0:
            x20 = (this + 0x60);
            x21 = this.Finished;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Fader.FinishedHandler));
            L_1E6FBDC:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1E6FC04;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1E6FC30;
            }
            x8 = t1;
            L_1E6FC04:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1E6FBDC;
            }
            return;
            L_1E6FC30:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1E6FC38 Offset: 0x1E6FC38
        public void remove_Finished(Fader.FinishedHandler value)
        {
            if ((*(0x3B0A478) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1E6FC6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Fader.FinishedHandler));
            *(0x3B0A478) = 1;
            L_1E6FC6C:
            x20 = (this + 0x60);
            x21 = this.Finished;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Fader.FinishedHandler));
            L_1E6FC78:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1E6FCA0;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1E6FCCC;
            }
            x8 = t1;
            L_1E6FCA0:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1E6FC78;
            }
            return;
            L_1E6FCCC:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1E6FCD4 Offset: 0x1E6FCD4
        public Fader.SplashState get_State()
        {
            return this.state;
        }

        // RVA: 0x1E6FCDC Offset: 0x1E6FCDC
        public void FinishAnimation()
        {
        }

        // RVA: 0x1E6FD40 Offset: 0x1E6FD40
        public void StartAnimation()
        {
            Pixelfactor.IP.UI.Fader.SetState(this, 1); // tail call
            return;
        }

        // RVA: 0x1E6FCE4 Offset: 0x1E6FCE4
        public void SetState(Fader.SplashState newState)
        {
            this.state = newState;
            t1 = UnityEngine.Time.get_time();
            this.stateChangeTime = t1;
            if (this.state != 2) goto L_1E6FD38;
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x198))(this, MEM64(MEM64(this) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (this.Finished == 0) goto L_1E6FD38;
            goto MEM64(this.Finished + 0x18); // indirect jump / switch
            L_1E6FD38:
            return;
        }

        // RVA: 0x1E6FD48 Offset: 0x1E6FD48
        protected virtual void OnStarted()
        {
            return;
        }

        // RVA: 0x1E6FD4C Offset: 0x1E6FD4C
        protected virtual void OnUpdating()
        {
            return;
        }

        // RVA: 0x1E6FD50 Offset: 0x1E6FD50
        protected virtual void OnFinished()
        {
            return;
        }

        // RVA: 0x1E6FD54 Offset: 0x1E6FD54
        private void Start()
        {
            if (this.StartAnimOnInitialise == 0) {
                x19 = this;
                goto L_1E6FD70;
            }
            Pixelfactor.IP.UI.Fader.SetState(this, 1);
            L_1E6FD70:
            goto MEM64(MEM64(this) + 0x178); // indirect jump / switch
        }

        // RVA: 0x1E6FD84 Offset: 0x1E6FD84
        private void Update()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x188))(this, MEM64(MEM64(this) + 0x190), x2, x3, x4, x5, x6, x7);
            if (this.state != 1) goto L_1E6FDD8;
            t2 = UnityEngine.Time.get_time();
            if ((t2 - this.stateChangeTime) <= (this.FadeDuration + this.WaitTime)) goto L_1E6FDD8;
            Pixelfactor.IP.UI.Fader.SetState(this, 2); // tail call
            return;
            L_1E6FDD8:
            return;
        }

        // RVA: 0x1E6FDE0 Offset: 0x1E6FDE0
        private void OnGUI()
        {
            if ((*(0x3B0A479) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E6FE28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GUI));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A479) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E6FE28:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Texture;
                goto L_1E6FE3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Texture;
            L_1E6FE3C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E6FEEC;
            if (this.state != 1) goto L_1E6FEEC;
            t2 = UnityEngine.Time.get_time();
            Pixelfactor.IP.UI.Fader.SetDrawColor(this, x1);
            Pixelfactor.IP.UI.Fader.GetDrawPosition(this);
            if (MEM32(typeof(UnityEngine.GUI) + 0xE0) != 0) {
                f10 = f2;
                f11 = f3;
                f8 = f0;
                f9 = f1;
                x19 = this.Texture;
                goto L_1E6FEA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.GUI));
            f10 = f2;
            f11 = f3;
            f8 = f0;
            f9 = f1;
            x19 = this.Texture;
            L_1E6FEA8:
            UnityEngine.GUI.DrawTexture(x19, 0);
            UnityEngine.GUI.set_color(0); // tail call
            return;
            L_1E6FEEC:
            return;
        }

        // RVA: 0x1E6FFCC Offset: 0x1E6FFCC
        private Rect GetDrawPosition()
        {
            local_0 = 0;
            local_8 = 0;
            if (this.StretchMode == 1) goto L_1E700B4;
            if (this.StretchMode != 0) {
                x0 = this;
                goto L_1E700E4;
            }
            t1 = UnityEngine.Screen.get_width();
            if (this.Texture == 0) {
                x0 = t1;
                goto L_1E70100;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.Texture) + 0x178))(this.Texture, MEM64(MEM64(this.Texture) + 0x180), x2, x3, x4, x5, x6, x7);
            t3 = UnityEngine.Screen.get_height();
            if (this.Texture == 0) {
                x0 = t3;
                goto L_1E70100;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.Texture) + 0x198))(this.Texture, MEM64(MEM64(this.Texture) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (this.Texture == 0) {
                x0 = t4;
                goto L_1E70100;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.Texture) + 0x178))(this.Texture, MEM64(MEM64(this.Texture) + 0x180), x2, x3, x4, x5, x6, x7);
            if (this.Texture == 0) {
                x0 = t5;
                goto L_1E70100;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.Texture) + 0x198))(this.Texture, MEM64(MEM64(this.Texture) + 0x1A0), x2, x3, x4, x5, x6, x7);
            x0 = sp;
            goto L_1E700DC;
            L_1E700B4:
            t7 = UnityEngine.Screen.get_width();
            t8 = UnityEngine.Screen.get_height();
            x0 = sp;
            L_1E700DC:
            UnityEngine.Rect.ctor(x0, 0, x2, x3, x4);
            L_1E700E4:
            return x0;
            L_1E70100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6FF00 Offset: 0x1E6FF00
        private void SetDrawColor(float elapsedTime)
        {
            if ((*(0x3B0A47A) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = this;
                goto L_1E6FF38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GUI));
            *(0x3B0A47A) = 1;
            f8 = f0;
            L_1E6FF38:
            if (this.state == 2) {
                f0 = ?;
                f1 = ?;
                x8 = &slot(typeof(UnityEngine.GUI));
                goto L_1E6FF6C;
            }
            if ((f8 / this.FadeDuration) <= ?) {
                f0 = ?;
                f1 = (f8 / this.FadeDuration);
                x8 = &slot(typeof(UnityEngine.GUI));
                goto L_1E6FF6C;
            }
            f0 = ?;
            f1 = ?;
            x8 = &slot(typeof(UnityEngine.GUI));
            L_1E6FF6C:
            if (MEM32(MEM64(x8) + 0xE0) != 0) {
                f0 = (this.InitialColor + ((this.EndColor - this.InitialColor) * (f1 >= 0 ? min(f1, f0) : 0)));
                goto L_1E6FFA8;
            }
            local_0 = (this.InitialColor + ((this.EndColor - this.InitialColor) * (f1 >= 0 ? min(f1, f0) : 0)));
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            f0 = (this.InitialColor + ((this.EndColor - this.InitialColor) * (f1 >= 0 ? min(f1, f0) : 0)));
            L_1E6FFA8:
            UnityEngine.GUI.set_color(0); // tail call
            return;
        }

        // RVA: 0x1E70104 Offset: 0x1E70104
        public void .ctor()
        {
            MEM32(this + 0x38) = 0;
            this.EndColor = ?;
            this.FadeDuration = ?;
            this.StartAnimOnInitialise = 1;
            this.WaitTime = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
