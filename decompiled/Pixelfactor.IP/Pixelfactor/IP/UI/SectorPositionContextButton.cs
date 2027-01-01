// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 102
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class SectorPositionContextButton : MonoBehaviour
    {
        // ---- Fields ----
        public bool HideWhenNoTarget; // 0x18
        public Button Button; // 0x20
        public SectorTarget SectorTarget; // 0x28
        public bool Interactable; // 0x30
        public TextMeshProUGUI Label; // 0x38
        public bool ShortName; // 0x40
        public bool HandleClick; // 0x41

        // ---- Methods ----

        // RVA: 0x1E64220 Offset: 0x1E64220
        private void Awake()
        {
            if ((*(0x3B0A3F8) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E64258;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.SectorPositionContextButton.ButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A3F8) = 1;
            L_1E64258:
            if (this.Button == 0) goto L_1E642E4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E642E4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.SectorPositionContextButton.ButtonClick()));
            if (MEM64(this.Button + 0xF8) == 0) goto L_1E642E4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.Button + 0xF8), x0);
            if (this.HideWhenNoTarget == 0) goto L_1E642D8;
            if (this.Button == 0) {
                x0 = this.Button;
                goto L_1E642E4;
            }
            t1 = UnityEngine.Component.get_gameObject(this.Button);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E642E4;
            }
            UnityEngine.GameObject.SetActive(t1, 0); // tail call
            return;
            L_1E642D8:
            return;
            L_1E642E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E642E8 Offset: 0x1E642E8
        public void RefreshIsInteractable()
        {
            if (this.Button == 0) {
                x0 = this.Button;
                goto L_1E64348;
            }
            t1 = UnityEngine.Component.get_gameObject(this.Button);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E64348;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(t1);
            if ((t2 & 1) == 0) goto L_1E64338;
            if (this.Interactable == 0) {
                x0 = this.Button;
                goto L_1E64340;
            }
            if (this.Button == 0) {
                x0 = this.Button;
                x1 = (this.SectorTarget != 0 ? 1 : 0);
                goto L_1E64348;
            }
            L_1E6432C:
            UnityEngine.UI.Selectable.set_interactable(this.Button, (this.SectorTarget != 0 ? 1 : 0)); // tail call
            return;
            L_1E64338:
            return;
            L_1E64340:
            if (x0 != 0) goto L_1E6432C;
            x1 = 0;
            L_1E64348:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6434C Offset: 0x1E6434C
        public void Refresh()
        {
            if ((*(0x3B0A3F9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E643AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Missing button" /* string literal */);
            *(0x3B0A3F9) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E643AC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Button;
                goto L_1E643C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Button;
            L_1E643C0:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E64414;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Missing button" /* string literal */);
                goto L_1E643F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Missing button" /* string literal */);
            L_1E643F4:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_1E64414:
            if (this.SectorTarget == 0) goto L_1E644C4;
            if (this.Button == 0) {
                x0 = this.Button;
                goto L_1E64504;
            }
            t2 = UnityEngine.Component.get_gameObject(this.Button);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E64504;
            }
            UnityEngine.GameObject.SetActive(t2, 1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Label;
                goto L_1E64450;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Label;
            L_1E64450:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1E644EC;
            if (this.SectorTarget == 0) {
                x0 = t3;
                goto L_1E64504;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                f10 = MEM32(this.SectorTarget + 0x14);
                f8 = MEM32(this.SectorTarget + 0x18);
                f9 = MEM32(this.SectorTarget + 0x1C);
                x20 = this.Label;
                goto L_1E64490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            f10 = MEM32(this.SectorTarget + 0x14);
            f8 = MEM32(this.SectorTarget + 0x18);
            f9 = MEM32(this.SectorTarget + 0x1C);
            x20 = this.Label;
            L_1E64490:
            t4 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatSectorPosition(0);
            if (x20 == 0) {
                x0 = t4;
                goto L_1E64504;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x558))(x20, t4, MEM64(MEM64(x20) + 0x560), x3, x4, x5, x6, x7);
            goto L_1E644EC;
            L_1E644C4:
            if (this.HideWhenNoTarget == 0) goto L_1E644EC;
            if (this.Button == 0) {
                x0 = this.Button;
                goto L_1E64504;
            }
            t6 = UnityEngine.Component.get_gameObject(this.Button);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E64504;
            }
            UnityEngine.GameObject.SetActive(t6, 0);
            L_1E644EC:
            Pixelfactor.IP.UI.SectorPositionContextButton.RefreshIsInteractable(this); // tail call
            return;
            L_1E64504:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E64508 Offset: 0x1E64508
        public void SetTarget(SectorTarget sectorTarget)
        {
            this.SectorTarget = sectorTarget;
            IL2CPP_WRITE_BARRIER((this + 0x28), sectorTarget);
            Pixelfactor.IP.UI.SectorPositionContextButton.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1E64524 Offset: 0x1E64524
        private void ButtonClick()
        {
            if (this.HandleClick == 0) goto L_1E64588;
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E64558;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E64558:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E64594;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorPositionContextMenuScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.SectorTarget); // tail call
            return;
            L_1E64588:
            return;
            L_1E64594:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E64598 Offset: 0x1E64598
        public void .ctor()
        {
            this.HideWhenNoTarget = 1;
            this.Interactable = 1;
            this.ShortName = 0x101;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
