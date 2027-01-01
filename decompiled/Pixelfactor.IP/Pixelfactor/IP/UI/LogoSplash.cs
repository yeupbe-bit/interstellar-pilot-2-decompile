// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 166
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class LogoSplash : Fader
    {
        // ---- Fields ----
        public bool SkipWithMouse; // 0x68
        public float StartDelay; // 0x6C
        private float startTime; // 0x70
        public string TargetSceneName; // 0x78

        // ---- Methods ----

        // RVA: 0x1F876F8 Offset: 0x1F876F8
        protected override void OnFinished()
        {
            if ((*(0x3B0AFE3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.SceneManagement.SceneManager));
                goto L_1F8772C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.SceneManagement.SceneManager));
            *(0x3B0AFE3) = 1;
            x20 = &slot(typeof(UnityEngine.SceneManagement.SceneManager));
            L_1F8772C:
            Pixelfactor.IP.UI.Fader.OnFinished(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.TargetSceneName;
                goto L_1F8774C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.TargetSceneName;
            L_1F8774C:
            UnityEngine.SceneManagement.SceneManager.LoadScene(x19, 0); // tail call
            return;
        }

        // RVA: 0x1F87764 Offset: 0x1F87764
        protected override void OnStarted()
        {
            Pixelfactor.IP.UI.Fader.OnStarted(this);
            t1 = UnityEngine.Time.get_time();
            this.startTime = t1;
            return;
        }

        // RVA: 0x1F87788 Offset: 0x1F87788
        protected override void OnUpdating()
        {
            Pixelfactor.IP.UI.Fader.OnUpdating(this);
            if (MEM32(this + 0x40) != 0) {
                x19 = this;
                x8 = MEM32(this + 0x40);
                goto L_1F877CC;
            }
            t1 = UnityEngine.Time.get_time();
            if ((t1 - this.startTime) <= this.StartDelay) goto L_1F877C8;
            Pixelfactor.IP.UI.Fader.StartAnimation(this); // tail call
            return;
            L_1F877C8:
            x8 = MEM32(this + 0x40);
            L_1F877CC:
            if (x8 != 1) goto L_1F877FC;
            if (this.SkipWithMouse == 0) goto L_1F877FC;
            t2 = UnityEngine.Input.GetMouseButton(0);
            if ((t2 & 1) == 0) goto L_1F877FC;
            Pixelfactor.IP.UI.Fader.FinishAnimation(this); // tail call
            return;
            L_1F877FC:
            return;
        }

        // RVA: 0x1F87804 Offset: 0x1F87804
        public void .ctor()
        {
            this.SkipWithMouse = 1;
            this.StartDelay = 0x3f800000;
            Pixelfactor.IP.UI.Fader.ctor(this); // tail call
            return;
        }
    }
}
