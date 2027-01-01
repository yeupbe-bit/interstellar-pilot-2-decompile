// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 92
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class CheatButtonUI : MonoBehaviour
    {
        // ---- Fields ----
        private int clickCount; // 0x18
        public CheatMode Mode; // 0x1C
        private Button button; // 0x20
        private float lastClickTime; // 0x28

        // ---- Methods ----

        // RVA: 0x1E61FD4 Offset: 0x1E61FD4
        private void Awake()
        {
            if ((*(0x3B0A3E1) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_1E62050;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CheatButtonUI.OnClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT("Missing button component" /* string literal */);
            *(0x3B0A3E1) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_1E62050:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = (this + 0x20);
                x21 = MEM64((this + 0x20));
                goto L_1E62084;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = (this + 0x20);
            x21 = MEM64((this + 0x20));
            L_1E62084:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1E620F4;
            if (MEM64(x20) == 0) {
                x0 = t2;
                goto L_1E62130;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E62130;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CheatButtonUI.OnClick()));
            if (MEM64(MEM64(x20) + 0xF8) == 0) goto L_1E62130;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64(x20) + 0xF8), x0); // tail call
            return;
            L_1E620F4:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Missing button component" /* string literal */);
                goto L_1E62114;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Missing button component" /* string literal */);
            L_1E62114:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_1E62130:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E62134 Offset: 0x1E62134
        private void Update()
        {
            if (this.clickCount < 1) goto L_1E6216C;
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            if (t1 <= (this.lastClickTime + ?)) goto L_1E6216C;
            this.clickCount = 0;
            this.lastClickTime = 0;
            L_1E6216C:
            return;
        }

        // RVA: 0x1E62174 Offset: 0x1E62174
        private void ResetClicks()
        {
            this.clickCount = 0;
            this.lastClickTime = 0;
            return;
        }

        // RVA: 0x1E62180 Offset: 0x1E62180
        private void OnClick()
        {
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            this.lastClickTime = t1;
            this.clickCount = (this.clickCount + 1);
            if ((this.clickCount + 1) < 10) goto L_1E621B4;
            Pixelfactor.IP.UI.CheatButtonUI.ActivateCheat(this); // tail call
            return;
            L_1E621B4:
            return;
        }

        // RVA: 0x1E621BC Offset: 0x1E621BC
        private void ActivateCheat()
        {
            if ((*(0x3B0A3E2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typevar(Pixelfactor.IP.UI.CheatMode));
                x21 = &slot(typeof(System.Type));
                goto L_1E6227C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.CheatMode));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.CheatMode));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScenarioUI));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            IL2CPP_RUNTIME_CLASS_INIT("Activating Cheat: " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Scenario Prerequisites ignored" /* string literal */);
            *(0x3B0A3E2) = 1;
            x20 = &slot(typevar(Pixelfactor.IP.UI.CheatMode));
            x21 = &slot(typeof(System.Type));
            L_1E6227C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(x20);
                x21 = &slot(typeof(System.Enum));
                x24 = &slot(typeof(Pixelfactor.IP.UI.CheatMode));
                goto L_1E622A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(x20);
            x21 = &slot(typeof(System.Enum));
            x24 = &slot(typeof(Pixelfactor.IP.UI.CheatMode));
            L_1E622A0:
            t1 = System.Type.GetTypeFromHandle(x20);
            local_c = this.Mode;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                x21 = x0;
                x22 = &slot(typeof(UnityEngine.Debug));
                x23 = &slot("Activating Cheat: " /* string literal */);
                goto L_1E622EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            x21 = x0;
            x22 = &slot(typeof(UnityEngine.Debug));
            x23 = &slot("Activating Cheat: " /* string literal */);
            L_1E622EC:
            t2 = System.Enum.GetName(x20, x21);
            t3 = System.String.Concat(MEM64(x23), t2);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t3;
                goto L_1E62328;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t3;
            L_1E62328:
            UnityEngine.Debug.Log(x20);
            if (this.Mode == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E6241C;
            }
            if (this.Mode != 1) goto L_1E6255C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E62364;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E62364:
            if (*(0x3B067FB) != 0) goto L_1E62384;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E62384:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E62398;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E62398:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E623B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1E623B4:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1E6255C;
            if (x20 == 0) {
                x0 = t4;
                goto L_1E62594;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x4B0);
                goto L_1E623E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0x4B0);
            L_1E623E0:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1E6255C;
            Pixelfactor.IP.Engine.EngineASX.AddCreditsToPlayerFactionWithMsg(x20, 0x5f5, 6, 0, 0, 0);
            goto L_1E6255C;
            L_1E6241C:
            if (*(0x3B067FC) != 0) {
                x22 = 0x3b06000;
                goto L_1E6243C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x22 = 0x3b06000;
            L_1E6243C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E62594;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x23 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1E62490;
            }
            t6 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
            if (t6 == 0) {
                x23 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1E62490;
            }
            if (MEM8(MEM64(t6) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.UI.ScenarioUI) + 0x12C)) {
                x0 = t6;
                x10 = MEM8(typeof(Pixelfactor.IP.UI.ScenarioUI) + 0x12C);
                x23 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x8 = typeof(Pixelfactor.IP.UI.ScenarioUI);
                x9 = MEM64(t6);
                goto L_1E6257C;
            }
            x23 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1E62490:
            x20 = 0;
            L_1E62494:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1E624A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1E624A4:
            if (*(0x3B07B16) != 0) goto L_1E624C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1E624C4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1E624D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1E624D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E62594;
            MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x270) = 1;
            if (MEM8(x22 + 0x7FC) != 0) goto L_1E62504;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x22 + 0x7FC) = 1;
            L_1E62504:
            if (MEM64(MEM64(MEM64(x23) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8));
                goto L_1E62594;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(MEM64(x23) + 0xB8)), "Scenario Prerequisites ignored" /* string literal */);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E62538;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E62538:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1E6255C;
            if (x20 == 0) {
                x0 = t7;
                goto L_1E62594;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x20);
            L_1E6255C:
            this.clickCount = 0;
            this.lastClickTime = 0;
            return;
            L_1E6257C:
            x20 = (MEM64((MEM64(x9 + 0xC8) + x10) - 0x8) == x8 ? x0 : 0);
            goto L_1E62494;
            L_1E62594:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E62598 Offset: 0x1E62598
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
