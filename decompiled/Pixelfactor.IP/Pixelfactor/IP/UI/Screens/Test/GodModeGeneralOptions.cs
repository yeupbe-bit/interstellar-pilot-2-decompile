// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 446
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class GodModeGeneralOptions : MonoBehaviour
    {
        // ---- Fields ----
        public Button EditTargetUnitButton; // 0x18
        public Button EditLocalUnitButton; // 0x20
        public Button ForceEnterWormholeTargetButton; // 0x28
        public Button ForceTargetFactionToRetireButton; // 0x30
        public Button ForceShipsToUndockFromTargetButton; // 0x38
        public Button ForceEntryButton; // 0x40
        public Button ForceDockWithTargetButton; // 0x48
        public Button TakeControlOfFactionAbandonExisting; // 0x50
        public Button TakeControlOfFactionAutomateExisting; // 0x58
        public Button LeaveFactionButton; // 0x60
        public Button TakeControlOfAllSectorsButton; // 0x68
        public Button TakeControlOfAllUnclaimedSectorsButton; // 0x70
        public Button DisableGodModeButton; // 0x78

        // ---- Methods ----

        // RVA: 0x21990E8 Offset: 0x21990E8
        private void Awake()
        {
            if ((*(0x3B0C243) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21991C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.ForceDockWithTargetButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.ForceEnterWormholeTargetButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.ForceEntryButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.ForceShipsToUndockFromTargetButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.ForceTargetFactionToRetireButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.LeaveFactionButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.TakeControlOfAllSectorsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.TakeControlOfAllUnclaimedSectorsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<Awake>b__13_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<Awake>b__13_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c.<Awake>b__13_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c.<Awake>b__13_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c.<Awake>b__13_4()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C243) = 1;
            L_21991C4:
            if (this.ForceEntryButton == 0) goto L_2199670;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2199670;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.ForceEntryButtonClick()));
            if (MEM64(this.ForceEntryButton + 0xF8) == 0) goto L_2199670;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ForceEntryButton + 0xF8), x0);
            if (this.ForceDockWithTargetButton == 0) goto L_2199670;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2199670;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.ForceDockWithTargetButtonClick()));
            if (MEM64(this.ForceDockWithTargetButton + 0xF8) == 0) goto L_2199670;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ForceDockWithTargetButton + 0xF8), x0);
            if (this.TakeControlOfFactionAbandonExisting == 0) goto L_2199670;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2199670;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<Awake>b__13_0()));
            if (MEM64(this.TakeControlOfFactionAbandonExisting + 0xF8) == 0) goto L_2199670;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.TakeControlOfFactionAbandonExisting + 0xF8), x0);
            if (this.TakeControlOfFactionAutomateExisting == 0) goto L_2199670;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2199670;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<Awake>b__13_1()));
            if (MEM64(this.TakeControlOfFactionAutomateExisting + 0xF8) == 0) goto L_2199670;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.TakeControlOfFactionAutomateExisting + 0xF8), x0);
            if (this.LeaveFactionButton == 0) goto L_2199670;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2199670;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.LeaveFactionButtonClick()));
            if (MEM64(this.LeaveFactionButton + 0xF8) == 0) goto L_2199670;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.LeaveFactionButton + 0xF8), x0);
            if (this.ForceShipsToUndockFromTargetButton == 0) goto L_2199670;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2199670;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.ForceShipsToUndockFromTargetButtonClick()));
            if (MEM64(this.ForceShipsToUndockFromTargetButton + 0xF8) == 0) goto L_2199670;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ForceShipsToUndockFromTargetButton + 0xF8), x0);
            if (this.ForceTargetFactionToRetireButton == 0) goto L_2199670;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2199670;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.ForceTargetFactionToRetireButtonClick()));
            if (MEM64(this.ForceTargetFactionToRetireButton + 0xF8) == 0) goto L_2199670;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ForceTargetFactionToRetireButton + 0xF8), x0);
            if (this.ForceEnterWormholeTargetButton == 0) goto L_2199670;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2199670;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.ForceEnterWormholeTargetButtonClick()));
            if (MEM64(this.ForceEnterWormholeTargetButton + 0xF8) == 0) goto L_2199670;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ForceEnterWormholeTargetButton + 0xF8), x0);
            if (this.TakeControlOfAllSectorsButton == 0) goto L_2199670;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2199670;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.TakeControlOfAllSectorsButtonClick()));
            if (MEM64(this.TakeControlOfAllSectorsButton + 0xF8) == 0) goto L_2199670;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.TakeControlOfAllSectorsButton + 0xF8), x0);
            if (this.TakeControlOfAllUnclaimedSectorsButton == 0) goto L_2199670;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2199670;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.TakeControlOfAllUnclaimedSectorsButtonClick()));
            if (MEM64(this.TakeControlOfAllUnclaimedSectorsButton + 0xF8) == 0) goto L_2199670;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.TakeControlOfAllUnclaimedSectorsButton + 0xF8), x0);
            if (this.DisableGodModeButton == 0) goto L_2199670;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c);
                x20 = MEM64(this.DisableGodModeButton + 0xF8);
                x23 = &slot(typeof(UnityEngine.Events.UnityAction));
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c));
                goto L_21994C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c);
            x20 = MEM64(this.DisableGodModeButton + 0xF8);
            x23 = &slot(typeof(UnityEngine.Events.UnityAction));
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c));
            L_21994C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2199524;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_21994E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            L_21994E0:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_2199670;
            UnityEngine.Events.UnityAction.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c.<Awake>b__13_2()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_2199524:
            if (x20 == 0) goto L_2199670;
            UnityEngine.Events.UnityEvent.AddListener(x20, x21);
            if (this.EditTargetUnitButton == 0) goto L_2199670;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x20 = MEM64(this.EditTargetUnitButton + 0xF8);
                goto L_2199558;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            x20 = MEM64(this.EditTargetUnitButton + 0xF8);
            L_2199558:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_21995B8;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_2199574;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            L_2199574:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_2199670;
            UnityEngine.Events.UnityAction.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c.<Awake>b__13_3()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_21995B8:
            if (x20 == 0) goto L_2199670;
            UnityEngine.Events.UnityEvent.AddListener(x20, x21);
            if (this.EditLocalUnitButton == 0) goto L_2199670;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x19 = MEM64(this.EditLocalUnitButton + 0xF8);
                goto L_21995EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            x19 = MEM64(this.EditLocalUnitButton + 0xF8);
            L_21995EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_219964C;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_2199608;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            L_2199608:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_2199670;
            UnityEngine.Events.UnityAction.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c.<Awake>b__13_4()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x20), x0);
            x20 = x0;
            L_219964C:
            if (x19 == 0) goto L_2199670;
            UnityEngine.Events.UnityEvent.AddListener(x19, x20); // tail call
            return;
            L_2199670:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2199674 Offset: 0x2199674
        private void OnEnable()
        {
        }

        // RVA: 0x2199678 Offset: 0x2199678
        public void Refresh()
        {
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.RefreshEditTargetUnitButton(this);
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.RefreshEditLocalUnitButton(this);
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.RefreshForceEnterWormholeTargetButton(this);
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.RefreshForceDockWithTarget(this);
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.RefreshForceTargetFactionRetireButton(this);
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.RefreshTaskControlOfFactionAbandonExistingButton(this);
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.RefreshTakeControlOfFactionAutomateExisting(this);
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.RefreshForceEntryButton(this);
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.RefreshForceShipsToUndockButton(this);
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.RefreshLeaveFactionButton(this); // tail call
            return;
        }

        // RVA: 0x219B030 Offset: 0x219B030
        private void RefreshLeaveFactionButton()
        {
            if ((*(0x3B0C244) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_219B074;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT("Leave faction [" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("]" /* string literal */);
            *(0x3B0C244) = 1;
            L_219B074:
            t1 = Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.CanLeaveCurrentFaction(x0);
            if (this.LeaveFactionButton == 0) {
                x0 = t1;
                goto L_219B160;
            }
            t2 = UnityEngine.Component.get_gameObject(this.LeaveFactionButton);
            if (t2 == 0) {
                x0 = t2;
                goto L_219B160;
            }
            UnityEngine.GameObject.SetActive(t2, (t1 & 1));
            if ((t1 & 1) == 0) goto L_219B154;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = this.LeaveFactionButton;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219B0C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = this.LeaveFactionButton;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219B0C0:
            if (*(0x3B067FB) != 0) goto L_219B0E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_219B0E0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_219B0F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_219B0F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219B160;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t4 = Pixelfactor.IP.UnityRichTextHelper.GetColoredFriendlyNameForLocalFaction(t3, 1);
            t5 = System.String.Concat("Leave faction [" /* string literal */, t4, "]" /* string literal */);
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(x19, t5); // tail call
            return;
            L_219B154:
            return;
            L_219B160:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219A81C Offset: 0x219A81C
        private void RefreshTakeControlOfFactionAutomateExisting()
        {
            if ((*(0x3B0C245) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219A878;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Take control of faction [" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("] (automate existing)" /* string literal */);
            *(0x3B0C245) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219A878:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_219A888;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_219A888:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_219A8A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_219A8A8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219A8BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219A8BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219AB40;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_219AB40;
            }
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_CurrentTargetFaction(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_219A8F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_219A8F8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_219AA60;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_219A91C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_219A91C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_219A938;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_219A938:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219A94C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219A94C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219AB40;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_219A978;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_219A978:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_219AA60;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_219A99C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_219A99C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_219A9B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_219A9B8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219A9CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219A9CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219AB40;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_219AB40;
            }
            t5 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_CurrentTargetFaction(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if (MEM8(x23 + 0x7FB) != 0) {
                x20 = t5;
                goto L_219AA08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x20 = t5;
            L_219AA08:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219AA1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219AA1C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219AB40;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t6;
                goto L_219AA48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t6;
            L_219AA48:
            t7 = UnityEngine.Object.op_Inequality(x20, x21);
            x20 = t7;
            goto L_219AA64;
            L_219AA60:
            x20 = 0;
            L_219AA64:
            if (this.TakeControlOfFactionAutomateExisting == 0) {
                x0 = this.TakeControlOfFactionAutomateExisting;
                goto L_219AB40;
            }
            t8 = UnityEngine.Component.get_gameObject(this.TakeControlOfFactionAutomateExisting);
            if (t8 == 0) {
                x0 = t8;
                goto L_219AB40;
            }
            UnityEngine.GameObject.SetActive(t8, (x20 & 1));
            if ((x20 & 1) == 0) goto L_219AB30;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = this.TakeControlOfFactionAutomateExisting;
                goto L_219AA9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = this.TakeControlOfFactionAutomateExisting;
            L_219AA9C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_219AAB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_219AAB8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219AACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219AACC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219AB40;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_HudTargetFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t10 = Pixelfactor.IP.UnityRichTextHelper.GetColoredFriendlyNameForLocalFaction(t9, 1);
            t11 = System.String.Concat("Take control of faction [" /* string literal */, t10, "] (automate existing)" /* string literal */);
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(x19, t11); // tail call
            return;
            L_219AB30:
            return;
            L_219AB40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219A4F4 Offset: 0x219A4F4
        private void RefreshTaskControlOfFactionAbandonExistingButton()
        {
            if ((*(0x3B0C246) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219A550;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("] (abandon existing)" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Take control of faction [" /* string literal */);
            *(0x3B0C246) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219A550:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_219A560;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_219A560:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_219A580;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_219A580:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219A594;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219A594:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219A818;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_219A818;
            }
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_CurrentTargetFaction(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_219A5D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_219A5D0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_219A738;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_219A5F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_219A5F4:
            if (MEM8(x23 + 0x7FB) != 0) goto L_219A610;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_219A610:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219A624;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219A624:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219A818;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_219A650;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_219A650:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_219A738;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_219A674;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_219A674:
            if (MEM8(x23 + 0x7FB) != 0) goto L_219A690;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_219A690:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219A6A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219A6A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219A818;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_219A818;
            }
            t5 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_CurrentTargetFaction(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if (MEM8(x23 + 0x7FB) != 0) {
                x20 = t5;
                goto L_219A6E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x20 = t5;
            L_219A6E0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219A6F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219A6F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219A818;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t6;
                goto L_219A720;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t6;
            L_219A720:
            t7 = UnityEngine.Object.op_Inequality(x20, x21);
            x20 = t7;
            goto L_219A73C;
            L_219A738:
            x20 = 0;
            L_219A73C:
            if (this.TakeControlOfFactionAbandonExisting == 0) {
                x0 = this.TakeControlOfFactionAbandonExisting;
                goto L_219A818;
            }
            t8 = UnityEngine.Component.get_gameObject(this.TakeControlOfFactionAbandonExisting);
            if (t8 == 0) {
                x0 = t8;
                goto L_219A818;
            }
            UnityEngine.GameObject.SetActive(t8, (x20 & 1));
            if ((x20 & 1) == 0) goto L_219A808;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = this.TakeControlOfFactionAbandonExisting;
                goto L_219A774;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = this.TakeControlOfFactionAbandonExisting;
            L_219A774:
            if (MEM8(x23 + 0x7FB) != 0) goto L_219A790;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_219A790:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219A7A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219A7A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219A818;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_HudTargetFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t10 = Pixelfactor.IP.UnityRichTextHelper.GetColoredFriendlyNameForLocalFaction(t9, 1);
            t11 = System.String.Concat("Take control of faction [" /* string literal */, t10, "] (abandon existing)" /* string literal */);
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(x19, t11); // tail call
            return;
            L_219A808:
            return;
            L_219A818:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219ADFC Offset: 0x219ADFC
        private void RefreshForceShipsToUndockButton()
        {
            if ((*(0x3B0C247) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219AE58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Undock ships from [" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("]" /* string literal */);
            *(0x3B0C247) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219AE58:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_219AE68;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_219AE68:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_219AE88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_219AE88:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_219AE9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_219AE9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219B02C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219B02C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_219AECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            L_219AECC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_219AF4C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_219AEF0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_219AEF0:
            if (MEM8(x22 + 0x7FB) != 0) goto L_219AF0C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_219AF0C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_219AF20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_219AF20:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219B02C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219B02C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_219B02C;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDockable(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            x20 = t2;
            goto L_219AF50;
            L_219AF4C:
            x20 = 0;
            L_219AF50:
            if (this.ForceShipsToUndockFromTargetButton == 0) {
                x0 = this.ForceShipsToUndockFromTargetButton;
                goto L_219B02C;
            }
            t3 = UnityEngine.Component.get_gameObject(this.ForceShipsToUndockFromTargetButton);
            if (t3 == 0) {
                x0 = t3;
                goto L_219B02C;
            }
            UnityEngine.GameObject.SetActive(t3, (x20 & 1));
            if ((x20 & 1) == 0) goto L_219B01C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.ForceShipsToUndockFromTargetButton;
                goto L_219AF88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.ForceShipsToUndockFromTargetButton;
            L_219AF88:
            if (MEM8(x22 + 0x7FB) != 0) goto L_219AFA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_219AFA4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_219AFB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_219AFB8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219B02C;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_HudTarget(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t5 = Pixelfactor.IP.UnityRichTextHelper.GetColoredFriendlyNameForLocalFaction(t4, 1);
            t6 = System.String.Concat("Undock ships from [" /* string literal */, t5, "]" /* string literal */);
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(x19, t6); // tail call
            return;
            L_219B01C:
            return;
            L_219B02C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219AB44 Offset: 0x219AB44
        private void RefreshForceEntryButton()
        {
            if ((*(0x3B0C248) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219ABA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Force enter [" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("]" /* string literal */);
            *(0x3B0C248) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219ABA0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_219ABB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_219ABB0:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_219ABD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_219ABD0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_219ABE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_219ABE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219ADF8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219ADF8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_219AC14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            x23 = &slot(typeof(UnityEngine.Object));
            L_219AC14:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_219AD18;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_219AC38;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_219AC38:
            if (MEM8(x22 + 0x7FB) != 0) goto L_219AC54;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_219AC54:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_219AC68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_219AC68:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219ADF8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219ADF8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) == 0) goto L_219ADF8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) + 0x88);
                goto L_219AC98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) + 0x88);
            L_219AC98:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_219AD18;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_219ACBC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_219ACBC:
            if (MEM8(x22 + 0x7FB) != 0) goto L_219ACD8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_219ACD8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_219ACEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_219ACEC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219ADF8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219ADF8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_219ADF8;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            x20 = (t3 ^ 1);
            goto L_219AD1C;
            L_219AD18:
            x20 = 0;
            L_219AD1C:
            if (this.ForceEntryButton == 0) {
                x0 = this.ForceEntryButton;
                goto L_219ADF8;
            }
            t4 = UnityEngine.Component.get_gameObject(this.ForceEntryButton);
            if (t4 == 0) {
                x0 = t4;
                goto L_219ADF8;
            }
            UnityEngine.GameObject.SetActive(t4, (x20 & 1));
            if ((x20 & 1) == 0) goto L_219ADE8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.ForceEntryButton;
                goto L_219AD54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.ForceEntryButton;
            L_219AD54:
            if (MEM8(x22 + 0x7FB) != 0) goto L_219AD70;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_219AD70:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_219AD84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_219AD84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219ADF8;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_HudTarget(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t6 = Pixelfactor.IP.UnityRichTextHelper.GetColoredFriendlyNameForLocalFaction(t5, 1);
            t7 = System.String.Concat("Force enter [" /* string literal */, t6, "]" /* string literal */);
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(x19, t7); // tail call
            return;
            L_219ADE8:
            return;
            L_219ADF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219A2B0 Offset: 0x219A2B0
        private void RefreshForceTargetFactionRetireButton()
        {
            if ((*(0x3B0C249) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219A30C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Force retire faction [" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("]" /* string literal */);
            *(0x3B0C249) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219A30C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_219A31C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_219A31C:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_219A33C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_219A33C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_219A350;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_219A350:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219A4F0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_219A4F0;
            }
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_CurrentTargetFaction(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_219A38C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_219A38C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_219A410;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_219A3B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_219A3B0:
            if (MEM8(x22 + 0x7FB) != 0) goto L_219A3CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_219A3CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_219A3E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_219A3E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219A4F0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_219A4F0;
            }
            t3 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_CurrentTargetFaction(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if (t3 == 0) {
                x0 = t3;
                goto L_219A4F0;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(t3);
            x20 = (t4 ^ 1);
            goto L_219A414;
            L_219A410:
            x20 = 0;
            L_219A414:
            if (this.ForceTargetFactionToRetireButton == 0) {
                x0 = this.ForceTargetFactionToRetireButton;
                goto L_219A4F0;
            }
            t5 = UnityEngine.Component.get_gameObject(this.ForceTargetFactionToRetireButton);
            if (t5 == 0) {
                x0 = t5;
                goto L_219A4F0;
            }
            UnityEngine.GameObject.SetActive(t5, (x20 & 1));
            if ((x20 & 1) == 0) goto L_219A4E0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.ForceTargetFactionToRetireButton;
                goto L_219A44C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.ForceTargetFactionToRetireButton;
            L_219A44C:
            if (MEM8(x22 + 0x7FB) != 0) goto L_219A468;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_219A468:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_219A47C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_219A47C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219A4F0;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_HudTargetFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t7 = Pixelfactor.IP.UnityRichTextHelper.GetColoredFriendlyNameForLocalFaction(t6, 1);
            t8 = System.String.Concat("Force retire faction [" /* string literal */, t7, "]" /* string literal */);
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(x19, t8); // tail call
            return;
            L_219A4E0:
            return;
            L_219A4F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2199FA0 Offset: 0x2199FA0
        private void RefreshForceDockWithTarget()
        {
            if ((*(0x3B0C24A) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2199FFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Force dock at [" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("]" /* string literal */);
            *(0x3B0C24A) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2199FFC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_219A00C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_219A00C:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_219A02C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_219A02C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219A040;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219A040:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219A2AC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219A2AC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_219A070;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            x21 = &slot(typeof(UnityEngine.Object));
            L_219A070:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_219A1C8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_219A094;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_219A094:
            if (MEM8(x23 + 0x7FB) != 0) goto L_219A0B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_219A0B0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219A0C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219A0C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219A2AC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219A2AC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_219A2AC;
            }
            t2 = Pixelfactor.IP.Engine.Unit.GetRootUnit(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            if (MEM8(x23 + 0x7FB) != 0) {
                x20 = t2;
                goto L_219A108;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x20 = t2;
            L_219A108:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219A11C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219A11C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219A2AC;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_PlayerRootUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t3;
                goto L_219A148;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t3;
            L_219A148:
            t4 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t4 & 1) == 0) goto L_219A1C8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_219A16C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_219A16C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_219A188;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_219A188:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219A19C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219A19C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219A2AC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219A2AC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_219A2AC;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_IsDockable(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            x20 = t5;
            goto L_219A1CC;
            L_219A1C8:
            x20 = 0;
            L_219A1CC:
            if (this.ForceDockWithTargetButton == 0) {
                x0 = this.ForceDockWithTargetButton;
                goto L_219A2AC;
            }
            t6 = UnityEngine.Component.get_gameObject(this.ForceDockWithTargetButton);
            if (t6 == 0) {
                x0 = t6;
                goto L_219A2AC;
            }
            UnityEngine.GameObject.SetActive(t6, (x20 & 1));
            if ((x20 & 1) == 0) goto L_219A29C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = this.ForceDockWithTargetButton;
                goto L_219A204;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = this.ForceDockWithTargetButton;
            L_219A204:
            if (MEM8(x23 + 0x7FB) != 0) goto L_219A220;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_219A220:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219A234;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219A234:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219A2AC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219A2AC;
            t7 = Pixelfactor.IP.UnityRichTextHelper.GetColoredFriendlyNameForLocalFaction(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178), 1);
            t8 = System.String.Concat("Force dock at [" /* string literal */, t7, "]" /* string literal */);
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(x19, t8); // tail call
            return;
            L_219A29C:
            return;
            L_219A2AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2199CE4 Offset: 0x2199CE4
        private void RefreshForceEnterWormholeTargetButton()
        {
            if ((*(0x3B0C24B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2199D4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Enter [" /* string literal */);
            *(0x3B0C24B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2199D4C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2199D5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2199D5C:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_2199D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_2199D7C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2199D90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2199D90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2199F9C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_2199F9C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_2199DC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            L_2199DC0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2199E44;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2199DE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2199DE4:
            if (MEM8(x22 + 0x7FB) != 0) goto L_2199E00;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_2199E00:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2199E14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2199E14:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2199F9C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_2199F9C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_2199F9C;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            x20 = (t2 == 8 ? 1 : 0);
            goto L_2199E48;
            L_2199E44:
            x20 = 0;
            L_2199E48:
            if (this.ForceEnterWormholeTargetButton == 0) {
                x0 = this.ForceEnterWormholeTargetButton;
                goto L_2199F9C;
            }
            t3 = UnityEngine.Component.get_gameObject(this.ForceEnterWormholeTargetButton);
            if (t3 == 0) {
                x0 = t3;
                goto L_2199F9C;
            }
            UnityEngine.GameObject.SetActive(t3, x20);
            if (x20 == 0) goto L_2199F8C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2199E7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2199E7C:
            if (MEM8(x22 + 0x7FB) != 0) goto L_2199E98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_2199E98:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2199EAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2199EAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2199F9C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_2199F9C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_2199EDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            L_2199EDC:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyNameForLocalFaction(x20, 0);
            if (MEM8(x22 + 0x7FB) != 0) {
                x19 = this.ForceEnterWormholeTargetButton;
                x20 = t4;
                goto L_2199F10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            x19 = this.ForceEnterWormholeTargetButton;
            x20 = t4;
            L_2199F10:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2199F24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2199F24:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2199F9C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_2199F9C;
            t5 = Pixelfactor.IP.UnityRichTextHelper.ColorFromOpinionOfLocal(x20, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            t6 = System.String.Concat("Enter [" /* string literal */, t5, "]" /* string literal */);
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(x19, t6); // tail call
            return;
            L_2199F8C:
            return;
            L_2199F9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21996D0 Offset: 0x21996D0
        private void RefreshEditTargetUnitButton()
        {
            if ((*(0x3B0C24C) & 1) != 0) {
                x19 = this;
                goto L_2199734;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Edit [" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("]" /* string literal */);
            *(0x3B0C24C) = 1;
            L_2199734:
            if (this.EditTargetUnitButton == 0) {
                x0 = this.EditTargetUnitButton;
                goto L_2199A18;
            }
            t1 = UnityEngine.Component.get_gameObject(this.EditTargetUnitButton);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2199764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2199764:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_2199784;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_2199784:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2199798;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2199798:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2199A18;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_HudTarget(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t2;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_21997CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t2;
            x24 = &slot(typeof(UnityEngine.Object));
            L_21997CC:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_219984C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21997F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21997F0:
            if (MEM8(x23 + 0x7FB) != 0) goto L_219980C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_219980C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2199820;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2199820:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2199A18;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_HudTarget(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_2199A18;
            }
            if (x20 != 0) {
                x1 = (MEM8(t4 + 0x30) != 0 ? 1 : 0);
                goto L_2199854;
            }
            x0 = t4;
            x1 = (MEM8(t4 + 0x30) != 0 ? 1 : 0);
            goto L_2199A18;
            L_219984C:
            if (x20 == 0) {
                x1 = 0;
                goto L_2199A18;
            }
            x1 = 0;
            L_2199854:
            UnityEngine.GameObject.SetActive(x20, x1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2199870;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2199870:
            if (MEM8(x23 + 0x7FB) != 0) goto L_219988C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_219988C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21998A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21998A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2199A18;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_HudTarget(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t5;
                goto L_21998CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t5;
            L_21998CC:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_2199A04;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21998F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21998F0:
            if (MEM8(x23 + 0x7FB) != 0) goto L_219990C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_219990C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2199920;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2199920:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2199A18;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_2199A18;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_2199950;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            L_2199950:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyNameForLocalFaction(x20, 0);
            if (MEM8(x23 + 0x7FB) != 0) {
                x19 = this.EditTargetUnitButton;
                x20 = t7;
                goto L_2199984;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x19 = this.EditTargetUnitButton;
            x20 = t7;
            L_2199984:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2199998;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2199998:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2199A18;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_HudTarget(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t9 = Pixelfactor.IP.UnityRichTextHelper.ColorFromOpinionOfLocal(x20, t8);
            t10 = System.String.Concat("Edit [" /* string literal */, t9, "]" /* string literal */);
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(x19, t10); // tail call
            return;
            L_2199A04:
            return;
            L_2199A18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2199A1C Offset: 0x2199A1C
        private void RefreshEditLocalUnitButton()
        {
            if ((*(0x3B0C24D) & 1) != 0) {
                x19 = this;
                goto L_2199A74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Edit [" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("]" /* string literal */);
            *(0x3B0C24D) = 1;
            L_2199A74:
            if (this.EditLocalUnitButton == 0) {
                x0 = this.EditLocalUnitButton;
                goto L_2199CE0;
            }
            t1 = UnityEngine.Component.get_gameObject(this.EditLocalUnitButton);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2199AA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2199AA4:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_2199AC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_2199AC4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2199AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2199AD8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2199CE0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t2;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_2199B0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t2;
            x24 = &slot(typeof(UnityEngine.Object));
            L_2199B0C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2199B8C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2199B30;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2199B30:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2199B4C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_2199B4C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2199B60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2199B60:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2199CE0;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_2199CE0;
            }
            if (x20 != 0) {
                x1 = (MEM8(t4 + 0x30) != 0 ? 1 : 0);
                goto L_2199B94;
            }
            x0 = t4;
            x1 = (MEM8(t4 + 0x30) != 0 ? 1 : 0);
            goto L_2199CE0;
            L_2199B8C:
            if (x20 == 0) {
                x1 = 0;
                goto L_2199CE0;
            }
            x1 = 0;
            L_2199B94:
            UnityEngine.GameObject.SetActive(x20, x1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2199BB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2199BB0:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2199BCC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_2199BCC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2199BE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2199BE0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2199CE0;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t5;
                goto L_2199C0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t5;
            L_2199C0C:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_2199CCC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = this.EditLocalUnitButton;
                goto L_2199C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = this.EditLocalUnitButton;
            L_2199C34:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2199C50;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_2199C50:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2199C64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2199C64:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2199CE0;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t8 = Pixelfactor.IP.UnityRichTextHelper.GetColoredFriendlyNameForLocalFaction(t7, 0);
            t9 = System.String.Concat("Edit [" /* string literal */, t8, "]" /* string literal */);
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(x19, t9); // tail call
            return;
            L_2199CCC:
            return;
            L_2199CE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219B2AC Offset: 0x219B2AC
        private void ForceEnterWormholeTargetButtonClick()
        {
            if ((*(0x3B0C24E) & 1) != 0) {
                x0 = this;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219B2E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT("Failed to enter target wormhole" /* string literal */);
            *(0x3B0C24E) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219B2E8:
            Pixelfactor.IP.UI.Screens.Test.GodModeUtils.TryResetPauseState();
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_219B2FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_219B2FC:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_219B31C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_219B31C:
            if (MEM32(MEM64(x19) + 0xE0) == 0) {
                x0 = MEM64(x19);
                goto L_219B334;
            }
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
            goto L_219B360;
            L_219B334:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x21 + 0x7FB) != 0) {
                x0 = MEM64(x19);
                x20 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
                goto L_219B360;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
            L_219B360:
            if (MEM32(x0 + 0xE0) != 0) goto L_219B370;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_219B370:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219B418;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219B418;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) == 0) goto L_219B418;
            if (x20 == 0) goto L_219B418;
            t1 = Pixelfactor.IP.Engine.EngineASX.TryEnterWormhole(x20, MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) + 0xB8));
            if ((t1 & 1) == 0) goto L_219B3B0;
            return;
            L_219B3B0:
            if (*(0x3B067FC) != 0) goto L_219B3D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_219B3D0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_219B418;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Failed to enter target wormhole" /* string literal */, 1, 0, 2, 0, 0x202); // tail call
            return;
            L_219B418:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219B508 Offset: 0x219B508
        private void ForceTargetFactionToRetireButtonClick()
        {
            if ((*(0x3B0C24F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219B548;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT("Faction was retired" /* string literal */);
            *(0x3B0C24F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219B548:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_219B558;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_219B558:
            if (*(0x3B067FB) != 0) goto L_219B578;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_219B578:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_219B58C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_219B58C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219B6DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_219B6DC;
            }
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_CurrentTargetFaction(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            Pixelfactor.IP.Engine.Factions.FactionRetirer.RetireFaction(t1);
            if (*(0x3B067FC) != 0) goto L_219B5D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_219B5D0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_219B620;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Faction was retired" /* string literal */, 1, 0, 3, 0, 0x202);
            L_219B610:
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.TryRefresh(this); // tail call
            return;
            L_219B620:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219B628:
            if (x1 != 1) {
                x20 = x0;
                goto L_219B708;
            }
            t2 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(object));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x20 = t2;
                goto L_219B6E0;
            }
            t3 = __cxa_end_catch(x0);
            if (*(0x3B067FC) != 0) {
                x0 = t3;
                goto L_219B680;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_219B680:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_219B6DC;
            }
            il2cpp_helper_0xB0E95C("An error occured executing action" /* string literal */);
            il2cpp_helper_0xB0E95C("Retire faction" /* string literal */);
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x0, 1, 0, 2, x0, 0x202);
            goto L_219B610;
            L_219B6DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219B6E0:
            t4 = __cxa_allocate_exception(8);
            MEM64(t4) = MEM64(x20);
            t5 = __cxa_throw(t4);
            __cxa_end_catch(t5);
            x20 = t5;
            L_219B708:
            t6 = _Unwind_Resume(x20);
            il2cpp_helper_0x8B290C(t6);
        }

        // RVA: 0x219B7BC Offset: 0x219B7BC
        private void ForceShipsToUndockFromTargetButtonClick()
        {
            if ((*(0x3B0C250) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219B824;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0} ship(s) were undocked" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("No docked ships were found" /* string literal */);
            *(0x3B0C250) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219B824:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_219B834;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_219B834:
            if (*(0x3B067FB) != 0) goto L_219B854;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_219B854:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_219B868;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_219B868:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219B984;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219B984;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_219B898;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            L_219B898:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_219B96C;
            if (x20 == 0) {
                x0 = t1;
                goto L_219B984;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDockable(x20);
            if ((t2 & 1) == 0) goto L_219B96C;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = MEM64(x20 + 0x88);
                goto L_219B984;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.UndockAllDockedUnits(MEM64(x20 + 0x88));
            if (*(0x3B067FC) != 0) {
                x0 = t3;
                x21 = t3;
                goto L_219B8F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = t3;
            L_219B8F4:
            if (x21 < 1) {
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_219B950;
            }
            local_c = x21;
            il2cpp_helper_0xB0EA88(typeof(int));
            t4 = System.String.Format("{0} ship(s) were undocked" /* string literal */, x0);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t4;
                goto L_219B984;
            }
            x1 = t4;
            x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            goto L_219B960;
            L_219B950:
            if (x20 == 0) goto L_219B984;
            x1 = "No docked ships were found" /* string literal */;
            L_219B960:
            Pixelfactor.IP.UI.UIController.ShowMessageBox(x20, x1);
            L_219B96C:
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.TryRefresh(this);
            return;
            L_219B984:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219B988 Offset: 0x219B988
        private void ForceEntryButtonClick()
        {
            if ((*(0x3B0C251) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219B9C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C251) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219B9C8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_219B9D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_219B9D8:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_219B9F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_219B9F8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_219BA0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_219BA0C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219BC20;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219BC20;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_219BA3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            x21 = &slot(typeof(UnityEngine.Object));
            L_219BA3C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_219BB5C;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_219BA60;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_219BA60:
            if (MEM8(x22 + 0x7FB) != 0) goto L_219BA7C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_219BA7C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_219BA90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_219BA90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219BC20;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219BC20;
            if (MEM8(x22 + 0x7FB) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_219BAC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            L_219BAC4:
            if (MEM32(x0 + 0xE0) != 0) goto L_219BAD4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_219BAD4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219BC20;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t2;
                goto L_219BB00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t2;
            L_219BB00:
            t3 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t3 & 1) == 0) goto L_219BB5C;
            Pixelfactor.IP.UI.Screens.Test.GodModeUtils.TryResetPauseState();
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_219BB28;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_219BB28:
            if (MEM8(x22 + 0x7FB) != 0) goto L_219BB44;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_219BB44:
            if (MEM32(MEM64(x19) + 0xE0) == 0) {
                x0 = MEM64(x19);
                goto L_219BB6C;
            }
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
            goto L_219BB98;
            L_219BB5C:
            return;
            L_219BB6C:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x22 + 0x7FB) != 0) {
                x0 = MEM64(x19);
                x20 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
                goto L_219BB98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
            L_219BB98:
            if (MEM32(x0 + 0xE0) != 0) goto L_219BBA8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_219BBA8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219BC20;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219BC20;
            if (x20 == 0) goto L_219BC20;
            Pixelfactor.IP.Engine.EngineASX.ChangePlayerUnit(x20, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            if (MEM8(x22 + 0x7FB) != 0) goto L_219BBEC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_219BBEC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_219BC00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_219BC00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219BC20;
            }
            Pixelfactor.IP.Engine.EngineASX.PlayChangeShipAudio(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
            L_219BC20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219BC24 Offset: 0x219BC24
        private void ForceDockWithTargetButtonClick()
        {
            if ((*(0x3B0C252) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219BC88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Unable to find free docking bay at target" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Current ship is not capable of docking" /* string literal */);
            *(0x3B0C252) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219BC88:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_219BC98;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_219BC98:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_219BCB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_219BCB8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_219BCCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_219BCCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219C080;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_219C080;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_CanDock(t1);
            if ((t2 & 1) == 0) goto L_219BFD4;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_219BD00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_219BD00:
            if (MEM8(x22 + 0x7FB) != 0) goto L_219BD1C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_219BD1C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_219BD30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_219BD30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219C080;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219C080;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_219BD60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            x23 = &slot(typeof(UnityEngine.Object));
            L_219BD60:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_219C02C;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_219BD84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_219BD84:
            if (MEM8(x22 + 0x7FB) != 0) goto L_219BDA0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_219BDA0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_219BDB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_219BDB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219C080;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219C080;
            if (MEM8(x22 + 0x7FB) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_219BDE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            L_219BDE8:
            if (MEM32(x0 + 0xE0) != 0) goto L_219BDF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_219BDF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219C080;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t4;
                goto L_219BE24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t4;
            L_219BE24:
            t5 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t5 & 1) == 0) goto L_219C02C;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_219BE48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_219BE48:
            if (MEM8(x22 + 0x7FB) != 0) goto L_219BE64;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_219BE64:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_219BE78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_219BE78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219C080;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219C080;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_219C080;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_IsDockable(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            if ((t6 & 1) == 0) goto L_219C02C;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_219BEB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_219BEB0:
            if (MEM8(x22 + 0x7FB) != 0) goto L_219BECC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_219BECC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_219BEE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_219BEE0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219C080;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219C080;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_219BF10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            L_219BF10:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.GetHangar(x20);
            if (t7 == 0) {
                x0 = t7;
                goto L_219C080;
            }
            t8 = Pixelfactor.IP.Engine.UnitHangar.GetBestUnoccupiedBay(t7, 2);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t8;
                goto L_219BF44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t8;
            L_219BF44:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_219C03C;
            Pixelfactor.IP.UI.Screens.Test.GodModeUtils.TryResetPauseState();
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_219BF6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_219BF6C:
            if (MEM8(x22 + 0x7FB) != 0) goto L_219BF88;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_219BF88:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_219BF9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_219BF9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219C080;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t10 == 0) {
                x0 = t10;
                goto L_219C080;
            }
            if (MEM64(t10 + 0x88) == 0) {
                x0 = MEM64(t10 + 0x88);
                goto L_219C080;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_DockedInHangarBay(MEM64(t10 + 0x88), x20); // tail call
            return;
            L_219BFD4:
            if (*(0x3B067FC) != 0) goto L_219BFF4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_219BFF4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_219C080;
            }
            x8 = &slot("Current ship is not capable of docking" /* string literal */);
            L_219C014:
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), MEM64(x8)); // tail call
            return;
            L_219C02C:
            return;
            L_219C03C:
            if (*(0x3B067FC) != 0) goto L_219C05C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_219C05C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_219C080;
            }
            x8 = &slot("Unable to find free docking bay at target" /* string literal */);
            goto L_219C014;
            L_219C080:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219C084 Offset: 0x219C084
        private void TakeControlOfFactionClick(bool abandonExisting)
        {
            if ((*(0x3B0C253) & 1) != 0) {
                x1 = abandonExisting;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = abandonExisting;
                goto L_219C0F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Switched control to " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot switch control to current faction. Select a different target in the HUD." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("No target faction found. Select a target in the HUD first." /* string literal */);
            *(0x3B0C253) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219C0F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_219C108;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_219C108:
            if (*(0x3B067FB) != 0) {
                x26 = 0x3b06000;
                goto L_219C128;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x26 = 0x3b06000;
            L_219C128:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_219C13C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_219C13C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219C620;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219C620;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_219C16C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            x23 = &slot(typeof(UnityEngine.Object));
            L_219C16C:
            t1 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t1 & 1) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                x25 = 0x3b06000;
                goto L_219C210;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                x25 = 0x3b06000;
                goto L_219C19C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x24 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            x25 = 0x3b06000;
            L_219C19C:
            if (MEM8(x26 + 0x7FB) != 0) goto L_219C1B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_219C1B8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_219C1CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_219C1CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219C620;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219C620;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) == 0) goto L_219C620;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) + 0xA8);
                goto L_219C1FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) + 0xA8);
            L_219C1FC:
            t2 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t2 & 1) == 0) goto L_219C264;
            L_219C210:
            if (MEM8(x25 + 0x7FC) != 0) goto L_219C22C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x25 + 0x7FC) = 1;
            L_219C22C:
            if (MEM64(MEM64(MEM64(x24) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x24) + 0xB8));
                goto L_219C620;
            }
            x8 = &slot("No target faction found. Select a target in the HUD first." /* string literal */);
            L_219C244:
            Pixelfactor.IP.UI.UIController.ShowError(MEM64(MEM64(MEM64(x24) + 0xB8)), MEM64(x8)); // tail call
            return;
            L_219C264:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_219C274;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_219C274:
            if (MEM8(x26 + 0x7FB) != 0) goto L_219C290;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_219C290:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_219C2A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_219C2A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219C620;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219C620;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) == 0) goto L_219C620;
            if (MEM8(x26 + 0x7FB) != 0) {
                x22 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) + 0xA8);
                goto L_219C2E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x26 + 0x7FB) = 1;
            x0 = MEM64(x20);
            x22 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) + 0xA8);
            L_219C2E0:
            if (MEM32(x0 + 0xE0) != 0) goto L_219C2F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_219C2F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219C620;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x23 = t3;
                goto L_219C31C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x23 = t3;
            L_219C31C:
            t4 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t4 & 1) == 0) goto L_219C368;
            if (MEM8(x25 + 0x7FC) != 0) goto L_219C34C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x25 + 0x7FC) = 1;
            L_219C34C:
            if (MEM64(MEM64(MEM64(x24) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x24) + 0xB8));
                goto L_219C620;
            }
            x8 = &slot("Cannot switch control to current faction. Select a different target in the HUD." /* string literal */);
            goto L_219C244;
            L_219C368:
            if ((abandonExisting & 1) == 0) {
                x0 = MEM64(x20);
                x8 = MEM32(MEM64(x20) + 0xE0);
                goto L_219C3D8;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_219C37C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_219C37C:
            if (MEM8(x26 + 0x7FB) != 0) goto L_219C398;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_219C398:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_219C3AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_219C3AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219C528;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219C52C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) == 0) goto L_219C530;
            Pixelfactor.IP.Testing.FactionControl.FactionControlUtil.SwitchLocalPlayerFactionToAndDestroyExisting(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) + 0xA8));
            goto L_219C438;
            L_219C3D8:
            if (x8 != 0) goto L_219C3E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_219C3E0:
            if (MEM8(x26 + 0x7FB) != 0) goto L_219C3FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_219C3FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_219C410;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_219C410:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219C534;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219C538;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) == 0) goto L_219C53C;
            Pixelfactor.IP.Testing.FactionControl.FactionControlUtil.SwitchLocalPlayerFactionToAndAutomateExisting(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) + 0xA8));
            L_219C438:
            if (MEM8(x25 + 0x7FC) != 0) goto L_219C454;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x25 + 0x7FC) = 1;
            L_219C454:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x24) + 0xB8));
                goto L_219C470;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = MEM64(MEM64(MEM64(x24) + 0xB8));
            L_219C470:
            if (MEM8(x26 + 0x7FB) != 0) goto L_219C48C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_219C48C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_219C4A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_219C4A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219C51C;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_219C520;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(t5);
            t7 = System.String.Concat("Switched control to " /* string literal */, t6);
            if (x21 == 0) {
                x0 = t7;
                x1 = t7;
                goto L_219C524;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(x21, t7, 1, 0, 3, 0, 0x202);
            L_219C500:
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.TryRefresh(this); // tail call
            return;
            L_219C51C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219C520:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219C524:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219C528:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219C52C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219C530:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219C534:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219C538:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219C53C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_219C574;
            L_219C574:
            if (x1 != 1) {
                x20 = x0;
                goto L_219C64C;
            }
            t8 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x20 = t8;
                goto L_219C624;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = MEM64(t8);
                goto L_219C5C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x20 = MEM64(t8);
            L_219C5C8:
            UnityEngine.Debug.LogError(x20);
            if (MEM8(x25 + 0x7FC) != 0) goto L_219C5F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x25 + 0x7FC) = 1;
            L_219C5F0:
            if (MEM64(MEM64(MEM64(x24) + 0xB8)) == 0) {
                x20 = MEM64(MEM64(MEM64(x24) + 0xB8));
                goto L_219C620;
            }
            il2cpp_helper_0xB0E95C("An error occured taking control of the target faction." /* string literal */);
            Pixelfactor.IP.UI.UIController.ShowError(MEM64(MEM64(MEM64(x24) + 0xB8)), x0);
            goto L_219C500;
            L_219C620:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219C624:
            t9 = __cxa_allocate_exception(8);
            MEM64(t9) = MEM64(x20);
            t10 = __cxa_throw(t9);
            __cxa_end_catch(t10);
            x20 = t10;
            L_219C64C:
            t11 = _Unwind_Resume(x20);
            il2cpp_helper_0x8B290C(t11);
        }

        // RVA: 0x219B164 Offset: 0x219B164
        private bool CanLeaveCurrentFaction()
        {
            if ((*(0x3B0C254) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219B1A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C254) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219B1A0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_219B1B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_219B1B0:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_219B1D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_219B1D0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_219B1E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_219B1E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219B2A8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_219B218;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_219B218:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_219B298;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_219B23C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_219B23C:
            if (MEM8(x21 + 0x7FB) != 0) goto L_219B258;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_219B258:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_219B26C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_219B26C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219B2A8;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_219B2A8;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetValidShipAndStationCount(t3);
            x0 = (t4 > 1 ? 1 : 0);
            goto L_219B29C;
            L_219B298:
            x0 = 0;
            L_219B29C:
            return x0;
            L_219B2A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219C658 Offset: 0x219C658
        private void LeaveFactionButtonClick()
        {
            if ((*(0x3B0C255) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_219C6A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.LeaveFactionConfirm()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT("Leaving a faction requires more than one item of property" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Leave your current faction?" /* string literal */);
            *(0x3B0C255) = 1;
            L_219C6A8:
            t1 = Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.CanLeaveCurrentFaction(x0);
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                x21 = t1;
                goto L_219C6D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = t1;
            L_219C6D0:
            if ((x21 & 1) == 0) {
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_219C740;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            if (x0 == 0) goto L_219C778;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.LeaveFactionConfirm()));
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_219C778;
            goto L_219C764;
            L_219C740:
            if (x20 == 0) goto L_219C778;
            L_219C764:
            Pixelfactor.IP.UI.UIController.ShowMessageBox(x20, "Leaving a faction requires more than one item of property" /* string literal */, 1, 0, 1, 0, 0x202); // tail call
            return;
            L_219C778:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219C77C Offset: 0x219C77C
        private void LeaveFactionConfirm(MessageBoxScreen sender, MessageBoxResult result)
        {
            if ((*(0x3B0C256) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = result;
                goto L_219C7BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Successfully left faction. Old faction is now known as \"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\"" /* string literal */);
            *(0x3B0C256) = 1;
            L_219C7BC:
            local_0 = 0;
            local_8 = 0;
            if (result != 1) goto L_219C870;
            Pixelfactor.IP.Testing.FactionControl.FactionControlUtil.LeaveCurrentPlayerFactionAndAutomate((sp + 8), sp);
            if (*(0x3B067FC) != 0) goto L_219C7F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_219C7F8:
            if (0 == 0) {
                x0 = 0;
                goto L_219C880;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(0);
            t2 = System.String.Concat("Successfully left faction. Old faction is now known as \"" /* string literal */, t1, "\"" /* string literal */);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t2;
                x1 = t2;
                goto L_219C884;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t2, 1, 0, 3, 0, 0x202);
            L_219C868:
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.TryRefresh(this);
            L_219C870:
            return;
            L_219C880:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219C884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_219C898;
            L_219C898:
            if (x1 != 1) {
                x20 = x0;
                goto L_219C97C;
            }
            t3 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x20 = t3;
                goto L_219C950;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = MEM64(t3);
                goto L_219C8EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x20 = MEM64(t3);
            L_219C8EC:
            UnityEngine.Debug.LogError(x20);
            if (*(0x3B067FC) != 0) goto L_219C918;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_219C918:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_219C970;
            il2cpp_helper_0xB0E95C("An error occured attempting to leave the current faction." /* string literal */);
            Pixelfactor.IP.UI.UIController.ShowError(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x0);
            goto L_219C868;
            L_219C950:
            t4 = __cxa_allocate_exception(8);
            MEM64(t4) = MEM64(x20);
            t5 = __cxa_throw(t4);
            x0 = t5;
            L_219C970:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            __cxa_end_catch(x0);
            x20 = x0;
            L_219C97C:
            t6 = _Unwind_Resume(x20);
            il2cpp_helper_0x8B290C(t6);
        }

        // RVA: 0x219C988 Offset: 0x219C988
        private void TakeControlOfAllSectorsButtonClick()
        {
            if ((*(0x3B0C257) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c));
                goto L_219C9E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c.<TakeControlOfAllSectorsButtonClick>b__35_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c));
            *(0x3B0C257) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c));
            L_219C9E4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219C9F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219C9F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x28) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x28);
                goto L_219CA60;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Sector, bool>));
                goto L_219CA1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<Sector, bool>));
            L_219CA1C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_219CAE4;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c.<TakeControlOfAllSectorsButtonClick>b__35_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x28), x0);
            x20 = x0;
            L_219CA60:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219CA78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219CA78:
            if (*(0x3B067FB) != 0) goto L_219CA98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_219CA98:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_219CAAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_219CAAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219CAE4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (this == 0) {
                x0 = t1;
                goto L_219CAE4;
            }
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.TakeControlOfSectors(t1, x20, t1);
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.TryRefresh(this); // tail call
            return;
            L_219CAE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219CDC0 Offset: 0x219CDC0
        private void TakeControlOfAllUnclaimedSectorsButtonClick()
        {
            if ((*(0x3B0C258) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c));
                goto L_219CE1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c.<TakeControlOfAllUnclaimedSectorsButtonClick>b__36_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c));
            *(0x3B0C258) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c));
            L_219CE1C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219CE30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219CE30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x30) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x30);
                goto L_219CE98;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Sector, bool>));
                goto L_219CE54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<Sector, bool>));
            L_219CE54:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_219CF1C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.<>c.<TakeControlOfAllUnclaimedSectorsButtonClick>b__36_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x30), x0);
            x20 = x0;
            L_219CE98:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219CEB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219CEB0:
            if (*(0x3B067FB) != 0) goto L_219CED0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_219CED0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_219CEE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_219CEE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219CF1C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (this == 0) {
                x0 = t1;
                goto L_219CF1C;
            }
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.TakeControlOfSectors(t1, x20, t1);
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.TryRefresh(this); // tail call
            return;
            L_219CF1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219CAE8 Offset: 0x219CAE8
        private int TakeControlOfSectors(Func<Sector, bool> predicate, Faction faction)
        {
            if ((*(0x3B0C259) & 1) != 0) {
                x1 = predicate;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x2 = faction;
                x20 = faction;
                x21 = predicate;
                goto L_219CB84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT("No sectors found to claim" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} sector(s) were claimed" /* string literal */);
            *(0x3B0C259) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219CB84:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_219CB9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_219CB9C:
            if (*(0x3B067FB) != 0) goto L_219CBBC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_219CBBC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_219CBD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_219CBD0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219CD44;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_219CD44;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = 0;
            x23 = &slot("{0} sector(s) were claimed" /* string literal */);
            x24 = &slot(typeof(int));
            x25 = &slot("No sectors found to claim" /* string literal */);
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            L_219CC34:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_219CC78;
            }
            if (predicate == 0) {
                x0 = t2;
                goto L_219CD40;
            }
            t3 = INDIRECT_CALL(MEM64(predicate + 0x18))(MEM64(predicate + 0x40), 0x3b06000, MEM64(predicate + 0x28), x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_219CC34;
            }
            Pixelfactor.IP.UI.Screens.Test.SectorControlUtils.ForceControlOfSector(0x3b06000, faction);
            x19 = (x19 + 1);
            goto L_219CC34;
            L_219CC78:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_219CC84:
            if (*(0x3B067FC) != 0) goto L_219CCA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_219CCA4:
            if (x19 < 1) {
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_219CCF8;
            }
            local_8 = x19;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t4 = System.String.Format(MEM64(x23), x0);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t4;
                goto L_219CD44;
            }
            x1 = t4;
            x2 = 1;
            x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            x4 = 3;
            goto L_219CD08;
            L_219CCF8:
            if (x20 == 0) goto L_219CD44;
            x1 = MEM64(x25);
            x2 = 1;
            x4 = 1;
            L_219CD08:
            Pixelfactor.IP.UI.UIController.ShowMessageBox(x20, x1, x2, 0, x4, 0, 0x202);
            return x19;
            L_219CD40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219CD44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x19 = 0;
            x20 = x0;
            goto L_219CD60;
            L_219CD60:
            if (x1 != 1) goto L_219CD90;
            t5 = __cxa_begin_catch(x20);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_219CC84;
            il2cpp_helper_0xAF5570(MEM64(t5));
            L_219CD90:
            x21 = 0;
            goto L_219CD9C;
            L_219CD9C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_219CDB4;
            _Unwind_Resume(x20);
            L_219CDB4:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x219B714 Offset: 0x219B714
        private void TryRefresh()
        {
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.Refresh(this);
            return;
        }

        // RVA: 0x219D08C Offset: 0x219D08C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x219D094 Offset: 0x219D094
        private void <Awake>b__13_0()
        {
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.TakeControlOfFactionClick(this, 1); // tail call
            return;
        }

        // RVA: 0x219D09C Offset: 0x219D09C
        private void <Awake>b__13_1()
        {
            Pixelfactor.IP.UI.Screens.Test.GodModeGeneralOptions.TakeControlOfFactionClick(this, 0); // tail call
            return;
        }
    }
}
