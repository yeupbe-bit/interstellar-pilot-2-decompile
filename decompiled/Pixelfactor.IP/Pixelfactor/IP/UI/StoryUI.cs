// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 274
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class StoryUI : ScreenBase
    {
        // ---- Fields ----
        public MainMenuScreen MainMenuUI; // 0xA8
        public Button NextTextButton; // 0xB0
        public SimpleLabelCycler PageCycler; // 0xB8
        public Button PreviousTextButton; // 0xC0

        // ---- Methods ----

        // RVA: 0x20AF5F8 Offset: 0x20AF5F8
        protected override void awake()
        {
            if ((*(0x3B0B995) & 1) != 0) {
                x19 = this;
                goto L_20AF640;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StoryUI.NextText()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StoryUI.PreviousText()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0B995) = 1;
            L_20AF640:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.NextTextButton == 0) goto L_20AF6F0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_20AF6F0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.StoryUI.NextText()));
            if (MEM64(this.NextTextButton + 0xF8) == 0) goto L_20AF6F0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.NextTextButton + 0xF8), x0);
            if (this.PreviousTextButton == 0) goto L_20AF6F0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_20AF6F0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.StoryUI.PreviousText()));
            if (MEM64(this.PreviousTextButton + 0xF8) == 0) goto L_20AF6F0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PreviousTextButton + 0xF8), x0); // tail call
            return;
            L_20AF6F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AF6F4 Offset: 0x20AF6F4
        protected override void start()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.start(this);
        }

        // RVA: 0x20AF790 Offset: 0x20AF790
        private void PreviousText()
        {
            if (this.PageCycler == 0) {
                x0 = this.PageCycler;
                goto L_20AF7B4;
            }
            Pixelfactor.IP.UI.SimpleLabelCycler.CycleLabel(this.PageCycler, -1);
            Pixelfactor.IP.UI.StoryUI.UpdateCycleButtonStates(this); // tail call
            return;
            L_20AF7B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AF7B8 Offset: 0x20AF7B8
        private void NextText()
        {
            if (this.PageCycler == 0) {
                x0 = this.PageCycler;
                goto L_20AF7DC;
            }
            Pixelfactor.IP.UI.SimpleLabelCycler.CycleLabel(this.PageCycler, 1);
            Pixelfactor.IP.UI.StoryUI.UpdateCycleButtonStates(this); // tail call
            return;
            L_20AF7DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AF710 Offset: 0x20AF710
        private void UpdateCycleButtonStates()
        {
            if (this.NextTextButton == 0) {
                x0 = this.NextTextButton;
                goto L_20AF78C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.NextTextButton);
            if (this.PageCycler == 0) {
                x0 = t1;
                goto L_20AF78C;
            }
            if (MEM64(this.PageCycler + 0x20) == 0) {
                x0 = t1;
                goto L_20AF78C;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_20AF78C;
            }
            UnityEngine.GameObject.SetActive(t1, (MEM32(this.PageCycler + 0x18) < (MEM32(MEM64(this.PageCycler + 0x20) + 0x18) - 1) ? 1 : 0));
            if (this.PreviousTextButton == 0) {
                x0 = this.PreviousTextButton;
                goto L_20AF78C;
            }
            t2 = UnityEngine.Component.get_gameObject(this.PreviousTextButton);
            if (this.PageCycler == 0) {
                x0 = t2;
                goto L_20AF78C;
            }
            if (t2 == 0) {
                x0 = t2;
                goto L_20AF78C;
            }
            UnityEngine.GameObject.SetActive(t2, (MEM32(this.PageCycler + 0x18) > 0 ? 1 : 0)); // tail call
            return;
            L_20AF78C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AF7E0 Offset: 0x20AF7E0
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
