// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Home
// TypeDefIndex: 725
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Home
{
    public class UIHotKeyController : MonoBehaviour
    {
        // ---- Fields ----
        private HudShipInput hudShipInput; // 0x18
        public InputActionReference MultiSelectInputAction; // 0x20

        // ---- Methods ----

        // RVA: 0x1E7BA5C Offset: 0x1E7BA5C
        public static bool AlwaysAllowNavigationAwayFromScreen(ScreenBase screenBase)
        {
            if ((*(0x3B0A4EF) & 1) != 0) {
                x19 = screenBase;
                goto L_1E7BA94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            *(0x3B0A4EF) = 1;
            L_1E7BA94:
            if (screenBase == 0) goto L_1E7BAE4;
            if (MEM8(MEM64(screenBase) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen) + 0x12C)) {
                x8 = MEM64(screenBase);
                x9 = MEM8(MEM64(screenBase) + 0x12C);
                goto L_1E7BACC;
            }
            if (MEM64((MEM64(MEM64(screenBase) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen)) goto L_1E7BB04;
            x8 = MEM64(screenBase);
            x9 = MEM8(MEM64(screenBase) + 0x12C);
            L_1E7BACC:
            if (x9 >= MEM8(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeScreen) + 0x12C)) {
                x10 = typeof(Pixelfactor.IP.UI.Screens.Test.GodModeScreen);
                x11 = MEM8(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeScreen) + 0x12C);
                goto L_1E7BAEC;
            }
            L_1E7BAE4:
            x0 = 0;
            goto L_1E7BB08;
            L_1E7BAEC:
            x0 = (MEM64((MEM64(x8 + 0xC8) + x11) - 0x8) == x10 ? 1 : 0);
            goto L_1E7BB08;
            L_1E7BB04:
            x0 = 1;
            L_1E7BB08:
            return x0;
        }

        // RVA: 0x1E7BB14 Offset: 0x1E7BB14
        private void Update()
        {
            if ((*(0x3B0A4F0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E7BB48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A4F0) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E7BB48:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E7BB5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E7BB5C:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E7BC2C;
            if (MEM32(x0 + 0xE0) != 0) goto L_1E7BB74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1E7BB74:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1E7BB94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1E7BB94:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E7BBA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E7BBA8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E7BC38;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_IsPlayerPilotAndHudCurrentPanel(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if ((t1 & 1) == 0) goto L_1E7BC2C;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.hudShipInput;
                goto L_1E7BBD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.hudShipInput;
            L_1E7BBD4:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1E7BBF0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1E7BBF0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E7BC04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E7BC04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E7BC38;
            if (x19 == 0) goto L_1E7BC38;
            Pixelfactor.IP.UI.Screens.Hud.HudShipInput.Tick(x19, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480)); // tail call
            return;
            L_1E7BC2C:
            return;
            L_1E7BC38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7BC3C Offset: 0x1E7BC3C
        public void OnTogglePause()
        {
            if ((*(0x3B0A4F1) & 1) != 0) {
                x0 = this;
                goto L_1E7BC7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.EngineScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4F1) = 1;
            L_1E7BC7C:
            if (*(0x3B067FC) != 0) goto L_1E7BC9C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E7BC9C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E7BDC8;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1E7BDC8;
            }
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_1E7BCE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_1E7BCE4:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1E7BD04;
            if (x19 == 0) {
                x0 = t2;
                goto L_1E7BDC8;
            }
            if (MEM32(x19 + 0x54) == 0) goto L_1E7BD10;
            L_1E7BD04:
            return;
            L_1E7BD10:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.EngineScreen) + 0x12C)) goto L_1E7BD58;
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.EngineScreen) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.UI.EngineScreen)) goto L_1E7BD58;
            t3 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x298))(x19, MEM64(MEM64(x19) + 0x2A0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) != 0) goto L_1E7BD60;
            L_1E7BD58:
            if (MEM8(x19 + 0x88) == 0) goto L_1E7BD04;
            L_1E7BD60:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E7BD78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E7BD78:
            if (*(0x3B067FB) != 0) goto L_1E7BD98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E7BD98:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1E7BDAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1E7BDAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E7BDC8;
            }
            Pixelfactor.IP.Engine.EngineASX.TogglePause(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
            L_1E7BDC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7BDCC Offset: 0x1E7BDCC
        public void OnNavigateBack()
        {
            if ((*(0x3B0A4F2) & 1) != 0) goto L_1E7BDF8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4F2) = 1;
            L_1E7BDF8:
            if (*(0x3B067FC) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                x21 = 0x3b06000;
                goto L_1E7BE20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x21 = 0x3b06000;
            L_1E7BE20:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_1E7BE44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            L_1E7BE44:
            t1 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t1 & 1) != 0) goto L_1E7BF04;
            if (MEM8(x21 + 0x7FC) != 0) {
                x0 = t1;
                goto L_1E7BE74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x21 + 0x7FC) = 1;
            L_1E7BE74:
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) goto L_1E7BF14;
            if (MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x58);
                goto L_1E7BF14;
            }
            t2 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x58));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t2;
                goto L_1E7BEAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t2;
            L_1E7BEAC:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_1E7BF04;
            if (x19 == 0) {
                x0 = t3;
                goto L_1E7BF14;
            }
            if (MEM32(x19 + 0x54) != 0) goto L_1E7BF04;
            t4 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x248))(x19, MEM64(MEM64(x19) + 0x250), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) goto L_1E7BF04;
            goto MEM64(MEM64(x19) + 0x278); // indirect jump / switch
            L_1E7BF04:
            return;
            L_1E7BF14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7BF18 Offset: 0x1E7BF18
        public void OnAccept()
        {
            if ((*(0x3B0A4F3) & 1) != 0) goto L_1E7BF44;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4F3) = 1;
            L_1E7BF44:
            if (*(0x3B067FC) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                x21 = 0x3b06000;
                goto L_1E7BF6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x21 = 0x3b06000;
            L_1E7BF6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_1E7BF90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            L_1E7BF90:
            t1 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t1 & 1) != 0) goto L_1E7C064;
            if (MEM8(x21 + 0x7FC) != 0) {
                x0 = t1;
                goto L_1E7BFC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x21 + 0x7FC) = 1;
            L_1E7BFC0:
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) goto L_1E7C074;
            if (MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x58);
                goto L_1E7C074;
            }
            t2 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x58));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t2;
                goto L_1E7BFF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t2;
            L_1E7BFF8:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_1E7C064;
            if (x19 == 0) {
                x0 = t3;
                goto L_1E7C074;
            }
            if (MEM32(x19 + 0x54) != 0) goto L_1E7C064;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0xA0);
                goto L_1E7C02C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(x19 + 0xA0);
            L_1E7C02C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1E7C064;
            if (MEM64(x19 + 0xA0) == 0) {
                x0 = t4;
                goto L_1E7C074;
            }
            if (MEM64(MEM64(x19 + 0xA0) + 0xF8) == 0) {
                x0 = MEM64(MEM64(x19 + 0xA0) + 0xF8);
                goto L_1E7C074;
            }
            UnityEngine.Events.UnityEvent.Invoke(MEM64(MEM64(x19 + 0xA0) + 0xF8)); // tail call
            return;
            L_1E7C064:
            return;
            L_1E7C074:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static bool CanUseNavigateHotKey<T>(out ScreenBase currentScreen) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: UIHotKeyController.CanUseNavigateHotKey<object>
        // RVA: 0xDDFCFC Offset: 0xDDFCFC
        public static bool CanUseNavigateHotKey<T>(out ScreenBase currentScreen)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x20 = currentScreen;
                goto L_DDFD58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.EventSystems.EventSystem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<TMP_InputField>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                goto L_DDFD58;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            L_DDFD58:
            MEM64(currentScreen) = 0;
            IL2CPP_WRITE_BARRIER(currentScreen, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_DDFD84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_DDFD84:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_DDFF68;
            if (MEM32(x0 + 0xE0) != 0) goto L_DDFD9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_DDFD9C:
            if (*(0x3B067FB) != 0) goto L_DDFDBC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_DDFDBC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_DDFDD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_DDFDD0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_DE0014;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_DDFDF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
            x22 = &slot(typeof(UnityEngine.Object));
            L_DDFDF8:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) != 0) goto L_DDFF68;
            if (MEM32(typeof(UnityEngine.EventSystems.EventSystem) + 0xE0) != 0) {
                x23 = &slot(typeof(UnityEngine.EventSystems.EventSystem));
                goto L_DDFE24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.EventSystems.EventSystem));
            x23 = &slot(typeof(UnityEngine.EventSystems.EventSystem));
            L_DDFE24:
            t2 = UnityEngine.EventSystems.EventSystem.get_current();
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t2;
                goto L_DDFE44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t2;
            L_DDFE44:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_DDFF00;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_DDFE68;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_DDFE68:
            t4 = UnityEngine.EventSystems.EventSystem.get_current();
            if (t4 == 0) {
                x0 = t4;
                goto L_DE0014;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(t4 + 0x38);
                goto L_DDFE8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(t4 + 0x38);
            L_DDFE8C:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_DDFF00;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_DDFEB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_DDFEB0:
            t6 = UnityEngine.EventSystems.EventSystem.get_current();
            if (t6 == 0) {
                x0 = t6;
                goto L_DE0014;
            }
            if (MEM64(t6 + 0x38) == 0) {
                x0 = MEM64(t6 + 0x38);
                goto L_DE0014;
            }
            t7 = UnityEngine.GameObject.GetComponent<object>(MEM64(t6 + 0x38));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t7;
                goto L_DDFEEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t7;
            L_DDFEEC:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) != 0) goto L_DDFF68;
            x0 = t8;
            L_DDFF00:
            if (*(0x3B067FC) != 0) {
                x21 = 0x3b06000;
                goto L_DDFF20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = 0x3b06000;
            L_DDFF20:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_DE0014;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_DE0014;
            }
            t9 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
            MEM64(currentScreen) = t9;
            IL2CPP_WRITE_BARRIER(currentScreen, t9);
            if (MEM64(currentScreen) == 0) {
                x0 = MEM64(currentScreen);
                goto L_DE0014;
            }
            if (MEM32(MEM64(currentScreen) + 0x54) == 0) {
                x0 = MEM64(currentScreen);
                x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_DDFF7C;
            }
            L_DDFF68:
            return 0;
            L_DDFF7C:
            t10 = Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.AlwaysAllowNavigationAwayFromScreen(x0);
            if ((t10 & 1) != 0) {
                x0 = t10;
                goto L_DDFFD4;
            }
            if (MEM8(x21 + 0x7FC) != 0) {
                x0 = t10;
                goto L_DDFFA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x21 + 0x7FC) = 1;
            L_DDFFA4:
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) goto L_DE0014;
            if (MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x30) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x30);
                goto L_DE0014;
            }
            t11 = UnityEngine.Component.get_gameObject(MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x30));
            if (t11 == 0) {
                x0 = t11;
                goto L_DE0014;
            }
            t12 = UnityEngine.GameObject.get_activeInHierarchy(t11);
            if ((t12 & 1) == 0) goto L_DDFF68;
            x0 = t12;
            L_DDFFD4:
            if (MEM64(currentScreen) == 0) goto L_DE0014;
            il2cpp_helper_0xB0EA7C(MEM64((MEM64(MEM64(currentScreen)) + MEM16(MEM64(MEM64(x19 + 0x38)) + 0x50)) + 0x140));
            goto MEM64(x0 + 0x8); // indirect jump / switch
            L_DE0014:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7C078 Offset: 0x1E7C078
        public void OnShowProperty()
        {
            if ((*(0x3B0A4F4) & 1) != 0) {
                x0 = this;
                x19 = &slot(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<PropertyScreen>()));
                goto L_1E7C0A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<PropertyScreen>()));
            *(0x3B0A4F4) = 1;
            x19 = &slot(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<PropertyScreen>()));
            L_1E7C0A8:
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<object>((sp + 8));
            if ((t1 & 1) == 0) goto L_1E7C100;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1E7C0DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E7C0DC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E7C10C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.TogglePropertyScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
            L_1E7C100:
            return;
            L_1E7C10C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7C110 Offset: 0x1E7C110
        public void OnShowGodMode()
        {
            if ((*(0x3B0A4F5) & 1) != 0) {
                x0 = this;
                x19 = &slot(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<GodModeScreen>()));
                goto L_1E7C140;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<GodModeScreen>()));
            *(0x3B0A4F5) = 1;
            x19 = &slot(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<GodModeScreen>()));
            L_1E7C140:
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<object>((sp + 8));
            if ((t1 & 1) == 0) goto L_1E7C198;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1E7C174;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E7C174:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E7C1A4;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ToggleGodModeScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
            L_1E7C198:
            return;
            L_1E7C1A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7C1A8 Offset: 0x1E7C1A8
        public void OnShowFleets()
        {
            if ((*(0x3B0A4F6) & 1) != 0) {
                x0 = this;
                x19 = &slot(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<FleetsScreen>()));
                goto L_1E7C1D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<FleetsScreen>()));
            *(0x3B0A4F6) = 1;
            x19 = &slot(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<FleetsScreen>()));
            L_1E7C1D8:
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<object>((sp + 8));
            if ((t1 & 1) == 0) goto L_1E7C230;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1E7C20C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E7C20C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E7C23C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ToggleFleetsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
            L_1E7C230:
            return;
            L_1E7C23C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7C240 Offset: 0x1E7C240
        public void OnShowLog()
        {
            if ((*(0x3B0A4F7) & 1) != 0) {
                x0 = this;
                x19 = &slot(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<LogScreen>()));
                goto L_1E7C270;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<LogScreen>()));
            *(0x3B0A4F7) = 1;
            x19 = &slot(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<LogScreen>()));
            L_1E7C270:
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<object>((sp + 8));
            if ((t1 & 1) == 0) goto L_1E7C2C8;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1E7C2A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E7C2A4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E7C2D4;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ToggleLogScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
            L_1E7C2C8:
            return;
            L_1E7C2D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7C2D8 Offset: 0x1E7C2D8
        public void OnUniverseMap()
        {
            if ((*(0x3B0A4F8) & 1) != 0) {
                x0 = this;
                x19 = &slot(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<UniverseMapScreen>()));
                goto L_1E7C314;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.DockUIHeader));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<UniverseMapScreen>()));
            *(0x3B0A4F8) = 1;
            x19 = &slot(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<UniverseMapScreen>()));
            L_1E7C314:
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<object>((sp + 8));
            if ((t1 & 1) == 0) goto L_1E7C348;
            if (MEM32(typeof(Pixelfactor.IP.UI.DockUIHeader) + 0xE0) != 0) goto L_1E7C340;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.DockUIHeader));
            L_1E7C340:
            Pixelfactor.IP.UI.DockUIHeader.ToggleUniverseMap();
            L_1E7C348:
            return;
        }

        // RVA: 0x1E7C354 Offset: 0x1E7C354
        public void OnSectorMap()
        {
            if ((*(0x3B0A4F9) & 1) != 0) {
                x0 = this;
                x19 = &slot(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<SectorMapScreen>()));
                goto L_1E7C384;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<SectorMapScreen>()));
            *(0x3B0A4F9) = 1;
            x19 = &slot(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<SectorMapScreen>()));
            L_1E7C384:
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<object>((sp + 8));
            if ((t1 & 1) == 0) goto L_1E7C3DC;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1E7C3B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E7C3B8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E7C3E8;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ToggleSectorMapScreenWhenPilotting(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
            L_1E7C3DC:
            return;
            L_1E7C3E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7C3EC Offset: 0x1E7C3EC
        public void OnShowMessages()
        {
            if ((*(0x3B0A4FA) & 1) != 0) {
                x0 = this;
                x19 = &slot(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<MessagesUI>()));
                goto L_1E7C41C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<MessagesUI>()));
            *(0x3B0A4FA) = 1;
            x19 = &slot(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<MessagesUI>()));
            L_1E7C41C:
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<object>((sp + 8));
            if ((t1 & 1) == 0) goto L_1E7C474;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1E7C450;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E7C450:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E7C480;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ToggleMessagesScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
            L_1E7C474:
            return;
            L_1E7C480:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7C484 Offset: 0x1E7C484
        public void OnShowBuildMode()
        {
            if ((*(0x3B0A4FB) & 1) != 0) {
                x0 = this;
                x19 = &slot(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<BuildModeScreen>()));
                goto L_1E7C4B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<BuildModeScreen>()));
            *(0x3B0A4FB) = 1;
            x19 = &slot(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<BuildModeScreen>()));
            L_1E7C4B4:
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<object>((sp + 8));
            if ((t1 & 1) == 0) goto L_1E7C50C;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1E7C4E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E7C4E8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E7C518;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowBuildModeScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58));
            L_1E7C50C:
            return;
            L_1E7C518:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7C51C Offset: 0x1E7C51C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
