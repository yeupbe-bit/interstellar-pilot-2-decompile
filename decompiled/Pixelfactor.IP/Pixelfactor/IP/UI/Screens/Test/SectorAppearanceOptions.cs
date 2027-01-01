// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 456
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class SectorAppearanceOptions : MonoBehaviour
    {
        // ---- Fields ----
        public TextMeshProUGUI SectorNameLabel; // 0x18
        public Button ChangeSectorAppearanceButton; // 0x20
        public Button RenameSectorButton; // 0x28

        // ---- Methods ----

        // RVA: 0x21A02F4 Offset: 0x21A02F4
        private void Awake()
        {
            if ((*(0x3B0C278) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21A033C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SectorAppearanceOptions.ChangeSectorAppearanceButtonClicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SectorAppearanceOptions.RenameSectorButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C278) = 1;
            L_21A033C:
            if (this.ChangeSectorAppearanceButton == 0) goto L_21A03E8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21A03E8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SectorAppearanceOptions.ChangeSectorAppearanceButtonClicked()));
            if (MEM64(this.ChangeSectorAppearanceButton + 0xF8) == 0) goto L_21A03E8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ChangeSectorAppearanceButton + 0xF8), x0);
            Pixelfactor.IP.UI.Screens.Test.SectorAppearanceOptions.RefreshSectorNameLabel(this);
            if (this.RenameSectorButton == 0) goto L_21A03E8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21A03E8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SectorAppearanceOptions.RenameSectorButtonClick()));
            if (MEM64(this.RenameSectorButton + 0xF8) == 0) goto L_21A03E8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RenameSectorButton + 0xF8), x0); // tail call
            return;
            L_21A03E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A03EC Offset: 0x21A03EC
        private void RefreshSectorNameLabel()
        {
            if ((*(0x3B0C279) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A043C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0C279) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A043C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21A044C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21A044C:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_21A046C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_21A046C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21A0480;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21A0480:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A055C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_21A04A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_21A04A8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x19 = this.SectorNameLabel;
                goto L_21A052C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.SectorNameLabel;
                goto L_21A04D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.SectorNameLabel;
            L_21A04D0:
            if (MEM8(x22 + 0x7FB) != 0) goto L_21A04EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_21A04EC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21A0500;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21A0500:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A055C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) goto L_21A055C;
            if (x19 == 0) goto L_21A055C;
            goto L_21A0548;
            L_21A052C:
            if (x19 == 0) goto L_21A055C;
            L_21A0548:
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
            L_21A055C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A0560 Offset: 0x21A0560
        private void RenameSectorButtonClick()
        {
            if ((*(0x3B0C27A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21A05A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SectorAppearanceOptions.RenameSectorButtonClickCallback()));
            *(0x3B0C27A) = 1;
            L_21A05A8:
            if (*(0x3B067FC) != 0) goto L_21A05C8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21A05C8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21A0690;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A05FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A05FC:
            if (*(0x3B067FB) != 0) goto L_21A061C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21A061C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21A0630;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21A0630:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A0690;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_21A0690;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SectorAppearanceOptions.RenameSectorButtonClickCallback()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameSectorScreen(x20, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8), x0); // tail call
            return;
            L_21A0690:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A0694 Offset: 0x21A0694
        private void RenameSectorButtonClickCallback(RenameUnitScreen handler, bool rename, string newName)
        {
            if ((*(0x3B0C27B) & 1) != 0) {
                x1 = handler;
                x19 = newName;
                x2 = rename;
                x20 = this;
                x21 = rename;
                x3 = newName;
                goto L_21A06CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C27B) = 1;
            L_21A06CC:
            if ((rename & 1) == 0) goto L_21A0750;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A06E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A06E8:
            if (*(0x3B067FB) != 0) goto L_21A0708;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21A0708:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21A071C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21A071C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A0760;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_21A0760;
            }
            MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) + 0xB0) = newName;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) + 0xB0), newName);
            Pixelfactor.IP.UI.Screens.Test.SectorAppearanceOptions.RefreshSectorNameLabel(this); // tail call
            return;
            L_21A0750:
            return;
            L_21A0760:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A0764 Offset: 0x21A0764
        private void ChangeSectorAppearanceButtonClicked()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_21A0788;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21A0788:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21A07B0;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowChangeSectorAppearanceScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_21A07B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A07B4 Offset: 0x21A07B4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
