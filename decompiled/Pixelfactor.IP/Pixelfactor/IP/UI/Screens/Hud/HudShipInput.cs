// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud
// TypeDefIndex: 702
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud
{
    public class HudShipInput : MonoBehaviour
    {
        // ---- Fields ----
        private InputActionReference turnShipLeftAction; // 0x18
        private InputActionReference turnShipRightAction; // 0x20
        private InputActionReference throttleUpAction; // 0x28
        private InputActionReference throttleDownAction; // 0x30
        private InputActionReference rotateCameraLeftAction; // 0x38
        private InputActionReference rotateCameraRightAction; // 0x40

        // ---- Methods ----

        // RVA: 0x21F9228 Offset: 0x21F9228
        public bool CanControlShipWithKeys()
        {
            if ((*(0x3B0C628) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F9258;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C628) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F9258:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21F9268;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21F9268:
            if (*(0x3B067FB) != 0) goto L_21F9288;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F9288:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21F929C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21F929C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F92B8;
            }
            return Pixelfactor.IP.Engine.EngineASX.get_IsPlayerPilotAndHudCurrentPanel(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            L_21F92B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F92BC Offset: 0x21F92BC
        public void Tick(HudScreen hudScreen)
        {
            if ((*(0x3B0C629) & 1) != 0) {
                x0 = this;
                x1 = hudScreen;
                x19 = this;
                x20 = hudScreen;
                goto L_21F9304;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C629) = 1;
            L_21F9304:
            if (hudScreen == 0) goto L_21F9828;
            if (MEM8(hudScreen + 0x141) == 0) goto L_21F93E0;
            if (this.turnShipLeftAction == 0) {
                x0 = this.turnShipLeftAction;
                goto L_21F9828;
            }
            t1 = UnityEngine.InputSystem.InputActionReference.get_action(this.turnShipLeftAction);
            if (t1 == 0) {
                x0 = t1;
                goto L_21F9828;
            }
            t2 = UnityEngine.InputSystem.InputAction.IsPressed(t1);
            if ((t2 & 1) == 0) goto L_21F9378;
            t3 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(hudScreen);
            if (t3 == 0) {
                x0 = t3;
                goto L_21F9828;
            }
            if (MEM64(t3 + 0x70) == 0) {
                x0 = t3;
                goto L_21F9828;
            }
            if (MEM64(MEM64(t3 + 0x70) + 0xC8) == 0) {
                x0 = t3;
                goto L_21F9828;
            }
            t4 = UnityEngine.Time.get_deltaTime();
            Pixelfactor.IP.Engine.ActiveUnitShip.set_DesiredTurn(MEM64(MEM64(t3 + 0x70) + 0xC8), 0);
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.ClearAutoTurnDesiredBearing(hudScreen);
            L_21F9378:
            if (this.turnShipRightAction == 0) {
                x0 = this.turnShipRightAction;
                goto L_21F9828;
            }
            t5 = UnityEngine.InputSystem.InputActionReference.get_action(this.turnShipRightAction);
            if (t5 == 0) {
                x0 = t5;
                goto L_21F9828;
            }
            t6 = UnityEngine.InputSystem.InputAction.IsPressed(t5);
            if ((t6 & 1) == 0) goto L_21F93E0;
            t7 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(hudScreen);
            if (t7 == 0) {
                x0 = t7;
                goto L_21F9828;
            }
            if (MEM64(t7 + 0x70) == 0) {
                x0 = t7;
                goto L_21F9828;
            }
            if (MEM64(MEM64(t7 + 0x70) + 0xC8) == 0) {
                x0 = t7;
                goto L_21F9828;
            }
            t8 = UnityEngine.Time.get_deltaTime();
            Pixelfactor.IP.Engine.ActiveUnitShip.set_DesiredTurn(MEM64(MEM64(t7 + 0x70) + 0xC8), 0);
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.ClearAutoTurnDesiredBearing(hudScreen);
            L_21F93E0:
            t9 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanUseThrottle(hudScreen);
            if ((t9 & 1) == 0) goto L_21F94B4;
            if (this.throttleUpAction == 0) {
                x0 = this.throttleUpAction;
                goto L_21F9828;
            }
            t10 = UnityEngine.InputSystem.InputActionReference.get_action(this.throttleUpAction);
            if (t10 == 0) {
                x0 = t10;
                goto L_21F9828;
            }
            t11 = UnityEngine.InputSystem.InputAction.IsPressed(t10);
            if ((t11 & 1) == 0) goto L_21F9450;
            t12 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(hudScreen);
            if (t12 == 0) {
                x0 = t12;
                goto L_21F9828;
            }
            if (MEM64(t12 + 0x88) == 0) {
                x0 = t12;
                goto L_21F9828;
            }
            t13 = Pixelfactor.IP.Engine.UnitComponentHolder.get_EngineThrottle(MEM64(t12 + 0x88));
            t14 = UnityEngine.Time.get_deltaTime();
            Pixelfactor.IP.Engine.UnitComponentHolder.set_EngineThrottle(MEM64(t12 + 0x88), 0);
            L_21F9450:
            if (this.throttleDownAction == 0) {
                x0 = this.throttleDownAction;
                goto L_21F9828;
            }
            t15 = UnityEngine.InputSystem.InputActionReference.get_action(this.throttleDownAction);
            if (t15 == 0) {
                x0 = t15;
                goto L_21F9828;
            }
            t16 = UnityEngine.InputSystem.InputAction.IsPressed(t15);
            if ((t16 & 1) == 0) goto L_21F94B4;
            t17 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(hudScreen);
            if (t17 == 0) {
                x0 = t17;
                goto L_21F9828;
            }
            if (MEM64(t17 + 0x88) == 0) {
                x0 = t17;
                goto L_21F9828;
            }
            t18 = Pixelfactor.IP.Engine.UnitComponentHolder.get_EngineThrottle(MEM64(t17 + 0x88));
            t19 = UnityEngine.Time.get_deltaTime();
            Pixelfactor.IP.Engine.UnitComponentHolder.set_EngineThrottle(MEM64(t17 + 0x88), 0);
            L_21F94B4:
            if (this.rotateCameraLeftAction == 0) {
                x0 = this.rotateCameraLeftAction;
                goto L_21F9828;
            }
            t20 = UnityEngine.InputSystem.InputActionReference.get_action(this.rotateCameraLeftAction);
            if (t20 == 0) {
                x0 = t20;
                goto L_21F9828;
            }
            t21 = UnityEngine.InputSystem.InputAction.IsPressed(t20);
            if ((t21 & 1) == 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x23 = 0x3b07000;
                x24 = 0x3b06000;
                goto L_21F9664;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x23 = 0x3b07000;
                x24 = 0x3b06000;
                goto L_21F94FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = 0x3b07000;
            x24 = 0x3b06000;
            L_21F94FC:
            if (MEM8(x24 + 0x7FB) != 0) goto L_21F9518;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_21F9518:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F952C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F952C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21F9828;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21F9828;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x1EC) == 2) goto L_21F9554;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x1EC) = 2;
            L_21F9554:
            if (MEM8(x24 + 0x7FB) != 0) goto L_21F9570;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x24 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_21F9570:
            if (MEM32(x0 + 0xE0) != 0) goto L_21F9580;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_21F9580:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F9828;
            }
            t22 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x24 + 0x7FB) != 0) {
                x21 = t22;
                goto L_21F95B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            x21 = t22;
            L_21F95B4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F95C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F95C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F9828;
            }
            t23 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t23 == 0) {
                x0 = t23;
                goto L_21F9828;
            }
            t24 = RealTime.get_deltaTime();
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f8 = t24;
                f9 = MEM32(t23 + 0x30);
                goto L_21F9600;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f8 = t24;
            f9 = MEM32(t23 + 0x30);
            L_21F9600:
            if (MEM8(x23 + 0xB16) != 0) goto L_21F961C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_21F961C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21F9630;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21F9630:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F9828;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40);
                goto L_21F9828;
            }
            t25 = Pixelfactor.IP.Engine.Core.PlayerOptions.GetHudCameraRotationRotate(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40));
            if (x21 == 0) goto L_21F9828;
            Pixelfactor.IP.Engine.HudCamera.SetCameraDesiredRotationY(x21, 0);
            L_21F9664:
            if (this.rotateCameraRightAction == 0) {
                x0 = this.rotateCameraRightAction;
                goto L_21F9828;
            }
            t26 = UnityEngine.InputSystem.InputActionReference.get_action(this.rotateCameraRightAction);
            if (t26 == 0) {
                x0 = t26;
                goto L_21F9828;
            }
            t27 = UnityEngine.InputSystem.InputAction.IsPressed(t26);
            if ((t27 & 1) == 0) goto L_21F9810;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21F9694;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21F9694:
            if (MEM8(x24 + 0x7FB) != 0) goto L_21F96B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_21F96B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F96C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F96C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21F9828;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21F9828;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x1EC) == 2) goto L_21F96EC;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x1EC) = 2;
            L_21F96EC:
            if (MEM8(x24 + 0x7FB) != 0) goto L_21F9708;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x24 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_21F9708:
            if (MEM32(x0 + 0xE0) != 0) goto L_21F9718;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_21F9718:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F9828;
            }
            t28 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x24 + 0x7FB) != 0) {
                x19 = t28;
                goto L_21F974C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            x19 = t28;
            L_21F974C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F9760;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F9760:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F9828;
            }
            t29 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t29 == 0) {
                x0 = t29;
                goto L_21F9828;
            }
            t30 = RealTime.get_deltaTime();
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f8 = t30;
                f9 = MEM32(t29 + 0x30);
                goto L_21F9798;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f8 = t30;
            f9 = MEM32(t29 + 0x30);
            L_21F9798:
            if (MEM8(x23 + 0xB16) != 0) goto L_21F97B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_21F97B4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21F97C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21F97C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F9828;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40);
                goto L_21F9828;
            }
            t31 = Pixelfactor.IP.Engine.Core.PlayerOptions.GetHudCameraRotationRotate(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40));
            if (x19 == 0) goto L_21F9828;
            Pixelfactor.IP.Engine.HudCamera.SetCameraDesiredRotationY(x19, 0); // tail call
            return;
            L_21F9810:
            return;
            L_21F9828:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F982C Offset: 0x21F982C
        public bool IsHudActive()
        {
            if ((*(0x3B0C62A) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F9868;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C62A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F9868:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F987C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F987C:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F9968;
            if (MEM32(x0 + 0xE0) != 0) goto L_21F9894;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_21F9894:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21F98B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21F98B4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F98C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F98C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21F9978;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21F98F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
            L_21F98F0:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_21F9968;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21F9914;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21F9914:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21F9930;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21F9930:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F9944;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F9944:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21F9978;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21F9978;
            }
            return Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480)); // tail call
            L_21F9968:
            return 0;
            L_21F9978:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F997C Offset: 0x21F997C
        public void OnClearTarget()
        {
            if ((*(0x3B0C62B) & 1) != 0) {
                x0 = this;
                goto L_21F99A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C62B) = 1;
            L_21F99A4:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudShipInput.IsHudActive(x0);
            if ((t1 & 1) == 0) goto L_21F9A1C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F99C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F99C4:
            if (*(0x3B067FB) != 0) goto L_21F99E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F99E4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21F99F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21F99F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21F9A28;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21F9A28;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.set_CurrentTarget(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480), 0); // tail call
            return;
            L_21F9A1C:
            return;
            L_21F9A28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F9A2C Offset: 0x21F9A2C
        public void OnToggleCameraMode()
        {
            if ((*(0x3B0C62C) & 1) != 0) {
                x0 = this;
                goto L_21F9A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C62C) = 1;
            L_21F9A54:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudShipInput.IsHudActive(x0);
            if ((t1 & 1) == 0) goto L_21F9AE4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F9A74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F9A74:
            if (*(0x3B067FB) != 0) goto L_21F9A94;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F9A94:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21F9AA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21F9AA8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21F9AF0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21F9AF0;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x1EC) == 2) {
                x8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21F9AE0;
            }
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x1EC) == 1) {
                x8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21F9AE0;
            }
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x1EC) != 0) goto L_21F9AE4;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x1EC) = 1;
            goto L_21F9AE4;
            L_21F9AE0:
            MEM32(x8 + 0x1EC) = 0;
            L_21F9AE4:
            return;
            L_21F9AF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F9AF4 Offset: 0x21F9AF4
        public void OnStop()
        {
            if ((*(0x3B0C62D) & 1) != 0) {
                x0 = this;
                goto L_21F9B2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C62D) = 1;
            L_21F9B2C:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudShipInput.IsHudActive(x0);
            if ((t1 & 1) == 0) goto L_21F9C48;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F9B4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F9B4C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21F9B6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21F9B6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F9B80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F9B80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F9C58;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = t2;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21F9BB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = t2;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21F9BB4:
            t3 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanPlayerOrderUnit(x19);
            if ((t3 & 1) == 0) goto L_21F9C48;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21F9BD4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21F9BD4:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21F9BF0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21F9BF0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F9C04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F9C04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F9C58;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t4;
                goto L_21F9C30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t4;
            L_21F9C30:
            Pixelfactor.IP.UI.Screens.OrdersHelper.StopUnitAndCancelAutoPilot(x19); // tail call
            return;
            L_21F9C48:
            return;
            L_21F9C58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F9C5C Offset: 0x21F9C5C
        public void OnFullThrottle()
        {
            if ((*(0x3B0C62E) & 1) != 0) {
                x0 = this;
                goto L_21F9C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C62E) = 1;
            L_21F9C84:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudShipInput.IsHudActive(x0);
            if ((t1 & 1) == 0) goto L_21F9D6C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F9CA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F9CA4:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_21F9CC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_21F9CC4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21F9CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21F9CD8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21F9D78;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21F9D78;
            }
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanUseThrottle(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if ((t2 & 1) == 0) goto L_21F9D6C;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21F9D04;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21F9D04:
            if (MEM8(x20 + 0x7FB) != 0) goto L_21F9D20;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x20 + 0x7FB) = 1;
            L_21F9D20:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21F9D34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21F9D34:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21F9D78;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21F9D78;
            }
            t3 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if (t3 == 0) {
                x0 = t3;
                goto L_21F9D78;
            }
            if (MEM64(t3 + 0x88) == 0) {
                x0 = MEM64(t3 + 0x88);
                goto L_21F9D78;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_EngineThrottle(MEM64(t3 + 0x88), 0); // tail call
            return;
            L_21F9D6C:
            return;
            L_21F9D78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F9D7C Offset: 0x21F9D7C
        public void OnFire()
        {
            if ((*(0x3B0C62F) & 1) != 0) {
                x0 = this;
                goto L_21F9DA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C62F) = 1;
            L_21F9DA4:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudShipInput.IsHudActive(x0);
            if ((t1 & 1) == 0) goto L_21F9E24;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F9DC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F9DC4:
            if (*(0x3B067FB) != 0) goto L_21F9DE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F9DE4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21F9DF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21F9DF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21F9E30;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21F9E30;
            }
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanUseWeapons(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if ((t2 & 1) == 0) goto L_21F9E24;
            return Pixelfactor.IP.UI.TurretGridUI.FireConventionalWeapons(); // tail call
            L_21F9E24:
            return;
            L_21F9E30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F9E34 Offset: 0x21F9E34
        public void OnFireAll()
        {
            if ((*(0x3B0C630) & 1) != 0) {
                x0 = this;
                goto L_21F9E5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C630) = 1;
            L_21F9E5C:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudShipInput.IsHudActive(x0);
            if ((t1 & 1) == 0) goto L_21F9EDC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F9E7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F9E7C:
            if (*(0x3B067FB) != 0) goto L_21F9E9C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F9E9C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21F9EB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21F9EB0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21F9EE8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21F9EE8;
            }
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanUseWeapons(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if ((t2 & 1) == 0) goto L_21F9EDC;
            return Pixelfactor.IP.UI.TurretGridUI.FireAllWeapons(); // tail call
            L_21F9EDC:
            return;
            L_21F9EE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F9EEC Offset: 0x21F9EEC
        public void OnFireMissiles()
        {
            if ((*(0x3B0C631) & 1) != 0) {
                x0 = this;
                goto L_21F9F14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C631) = 1;
            L_21F9F14:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudShipInput.IsHudActive(x0);
            if ((t1 & 1) == 0) goto L_21F9F94;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F9F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F9F34:
            if (*(0x3B067FB) != 0) goto L_21F9F54;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F9F54:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21F9F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21F9F68:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21F9FA0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21F9FA0;
            }
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanUseWeapons(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if ((t2 & 1) == 0) goto L_21F9F94;
            return Pixelfactor.IP.UI.TurretGridUI.FireMissiles(); // tail call
            L_21F9F94:
            return;
            L_21F9FA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F9FA4 Offset: 0x21F9FA4
        public void OnFireMines()
        {
            if ((*(0x3B0C632) & 1) != 0) {
                x0 = this;
                goto L_21F9FCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C632) = 1;
            L_21F9FCC:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudShipInput.IsHudActive(x0);
            if ((t1 & 1) == 0) goto L_21FA04C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F9FEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F9FEC:
            if (*(0x3B067FB) != 0) goto L_21FA00C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21FA00C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FA020;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FA020:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FA058;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21FA058;
            }
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanUseWeapons(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if ((t2 & 1) == 0) goto L_21FA04C;
            return Pixelfactor.IP.UI.TurretGridUI.FireMines(); // tail call
            L_21FA04C:
            return;
            L_21FA058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FA05C Offset: 0x21FA05C
        public void OnUseTractorBeam()
        {
            if ((*(0x3B0C633) & 1) != 0) {
                x0 = this;
                goto L_21FA084;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C633) = 1;
            L_21FA084:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudShipInput.IsHudActive(x0);
            if ((t1 & 1) == 0) goto L_21FA104;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FA0A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FA0A4:
            if (*(0x3B067FB) != 0) goto L_21FA0C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21FA0C4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FA0D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FA0D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FA110;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21FA110;
            }
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanUseWeapons(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if ((t2 & 1) == 0) goto L_21FA104;
            return Pixelfactor.IP.UI.TurretGridUI.ToggleTractorBeam(); // tail call
            L_21FA104:
            return;
            L_21FA110:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FA114 Offset: 0x21FA114
        public void OnAutoTractor()
        {
            if ((*(0x3B0C634) & 1) != 0) {
                x0 = this;
                goto L_21FA14C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C634) = 1;
            L_21FA14C:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudShipInput.IsHudActive(x0);
            if ((t1 & 1) == 0) goto L_21FA3B4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FA16C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FA16C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21FA18C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21FA18C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FA1A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FA1A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FA3C4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21FA3C4;
            }
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanUseWeapons(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if ((t2 & 1) == 0) goto L_21FA3B4;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21FA1CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21FA1CC:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21FA1E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21FA1E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FA1FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FA1FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FA3C4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FA3C4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x100) == 0) goto L_21FA3C4;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x100) + 0x20) == 0) goto L_21FA3C4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x100) + 0x20) + 0x28);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21FA23C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x100) + 0x20) + 0x28);
            x22 = &slot(typeof(UnityEngine.Object));
            L_21FA23C:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_21FA3B4;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21FA260;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21FA260:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21FA27C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21FA27C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FA290;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FA290:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21FA3C4;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t4;
                goto L_21FA2BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t4;
            L_21FA2BC:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_21FA3B4;
            if (x20 == 0) {
                x0 = t5;
                goto L_21FA3C4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x88);
                goto L_21FA2E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x20 + 0x88);
            L_21FA2E8:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_21FA3B4;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t6;
                goto L_21FA3C4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20 + 0x88) + 0x160);
                goto L_21FA318;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(x20 + 0x88) + 0x160);
            L_21FA318:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_21FA3B4;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t7;
                goto L_21FA3C4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20 + 0x88) + 0xC8);
                goto L_21FA348;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(x20 + 0x88) + 0xC8);
            L_21FA348:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) goto L_21FA3B4;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t8;
                goto L_21FA3C4;
            }
            if (x19 == 0) {
                x0 = t8;
                goto L_21FA3C4;
            }
            if (MEM64(MEM64(x20 + 0x88) + 0x160) == 0) {
                x0 = MEM64(MEM64(x20 + 0x88) + 0x160);
                goto L_21FA3C4;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x20 + 0x88) + 0x160)) + 0x2F8))(MEM64(MEM64(x20 + 0x88) + 0x160), MEM64(x19 + 0x40), 0, MEM64(MEM64(MEM64(MEM64(x20 + 0x88) + 0x160)) + 0x300), x4, x5, x6, x7);
            if ((t9 & 1) == 0) goto L_21FA3B4;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t9;
                goto L_21FA3C4;
            }
            if (MEM64(MEM64(x20 + 0x88) + 0x160) == 0) {
                x0 = MEM64(MEM64(x20 + 0x88) + 0x160);
                goto L_21FA3C4;
            }
            return Pixelfactor.IP.Engine.UnitComponents.TurretComponent.Fire(MEM64(MEM64(x20 + 0x88) + 0x160), MEM64(x19 + 0x40)); // tail call
            L_21FA3B4:
            return;
            L_21FA3C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FA3C8 Offset: 0x21FA3C8
        public void OnFireCountermeasures()
        {
            if ((*(0x3B0C635) & 1) != 0) {
                x0 = this;
                goto L_21FA3F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C635) = 1;
            L_21FA3F0:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudShipInput.IsHudActive(x0);
            if ((t1 & 1) == 0) goto L_21FA470;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FA410;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FA410:
            if (*(0x3B067FB) != 0) goto L_21FA430;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21FA430:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FA444;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FA444:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FA47C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21FA47C;
            }
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanUseWeapons(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if ((t2 & 1) == 0) goto L_21FA470;
            return Pixelfactor.IP.UI.TurretGridUI.FireFirstCountermeasure(); // tail call
            L_21FA470:
            return;
            L_21FA47C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FA480 Offset: 0x21FA480
        public void OnToggleCloak()
        {
            if ((*(0x3B0C636) & 1) != 0) {
                x0 = this;
                goto L_21FA4A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C636) = 1;
            L_21FA4A8:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudShipInput.IsHudActive(x0);
            if ((t1 & 1) == 0) goto L_21FA528;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FA4C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FA4C8:
            if (*(0x3B067FB) != 0) goto L_21FA4E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21FA4E8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FA4FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FA4FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FA534;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21FA534;
            }
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanUseWeapons(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if ((t2 & 1) == 0) goto L_21FA528;
            return Pixelfactor.IP.UI.TurretGridUI.ToggleCloak(); // tail call
            L_21FA528:
            return;
            L_21FA534:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FA538 Offset: 0x21FA538
        public void OnDockWithTarget()
        {
            if ((*(0x3B0C637) & 1) != 0) {
                x0 = this;
                goto L_21FA56C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C637) = 1;
            L_21FA56C:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudShipInput.IsHudActive(x0);
            if ((t1 & 1) == 0) goto L_21FA6BC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FA58C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FA58C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21FA5AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21FA5AC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FA5C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FA5C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21FA6C8;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_IsPlayerPilot(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if ((t2 & 1) == 0) goto L_21FA6BC;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21FA5E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21FA5E8:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21FA604;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21FA604:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FA618;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FA618:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FA6C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FA6C8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_21FA648;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            L_21FA648:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_21FA6BC;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21FA66C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21FA66C:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21FA688;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21FA688:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FA69C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FA69C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FA6C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21FA6C8;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.TryDockAtTarget(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480)); // tail call
            return;
            L_21FA6BC:
            return;
            L_21FA6C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FA6CC Offset: 0x21FA6CC
        public void OnToggleWaypoint()
        {
            if ((*(0x3B0C638) & 1) != 0) {
                x0 = this;
                goto L_21FA70C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0C638) = 1;
            L_21FA70C:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudShipInput.IsHudActive(x0);
            if ((t1 & 1) == 0) goto L_21FA928;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FA72C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FA72C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21FA74C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21FA74C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FA760;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FA760:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21FA934;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_IsPlayerPilot(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if ((t2 & 1) == 0) goto L_21FA928;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21FA788;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21FA788:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21FA7A4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21FA7A4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FA7B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FA7B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FA934;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FA934;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_21FA7E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            L_21FA7E8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21FA928;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21FA80C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21FA80C:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21FA828;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21FA828:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FA83C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FA83C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FA934;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FA934;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_21FA86C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            L_21FA86C:
            t4 = Pixelfactor.IP.Engine.WorldHelper.AllowToggleWaypoint(x20);
            if ((t4 & 1) == 0) goto L_21FA928;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21FA88C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21FA88C:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21FA8A8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21FA8A8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FA8BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FA8BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FA934;
            if (MEM8(x21 + 0x7FB) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_21FA8E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
            L_21FA8E8:
            if (MEM32(x0 + 0xE0) != 0) goto L_21FA8F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_21FA8F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FA934;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FA934;
            if (x20 == 0) goto L_21FA934;
            Pixelfactor.IP.Engine.GamePlayer.ToggleCustomWaypoint(x20, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178)); // tail call
            return;
            L_21FA928:
            return;
            L_21FA934:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FA938 Offset: 0x21FA938
        public void OnScanTarget()
        {
            if ((*(0x3B0C639) & 1) != 0) {
                x0 = this;
                goto L_21FA960;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C639) = 1;
            L_21FA960:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudShipInput.IsHudActive(x0);
            if ((t1 & 1) == 0) goto L_21FA9D4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FA980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FA980:
            if (*(0x3B067FB) != 0) goto L_21FA9A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21FA9A0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FA9B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FA9B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FA9E0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21FA9E0;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.TryScanTarget(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480)); // tail call
            return;
            L_21FA9D4:
            return;
            L_21FA9E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FA9E4 Offset: 0x21FA9E4
        public void OnTargetInView()
        {
            if ((*(0x3B0C63A) & 1) != 0) {
                x0 = this;
                goto L_21FAA0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C63A) = 1;
            L_21FAA0C:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudShipInput.IsHudActive(x0);
            if ((t1 & 1) == 0) goto L_21FAA88;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FAA2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FAA2C:
            if (*(0x3B067FB) != 0) goto L_21FAA4C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21FAA4C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21FAA60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21FAA60:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FAA94;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FAA94;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x130) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x130);
                goto L_21FAA94;
            }
            Pixelfactor.IP.UI.Screens.Hud.Targeting.TargetInViewSelector.SelectTargetInView(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x130)); // tail call
            return;
            L_21FAA88:
            return;
            L_21FAA94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FAB60 Offset: 0x21FAB60
        public void OnToggleScanner()
        {
            if ((*(0x3B0C63B) & 1) != 0) {
                x0 = this;
                goto L_21FAB88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C63B) = 1;
            L_21FAB88:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudShipInput.IsHudActive(x0);
            if ((t1 & 1) == 0) goto L_21FAC78;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FABA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FABA8:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21FABC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21FABC8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FABDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FABDC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FAC90;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FAC90;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x118) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x118);
                goto L_21FAC90;
            }
            t2 = Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.get_IsOpen(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x118));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t2;
                goto L_21FAC18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t2;
            L_21FAC18:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21FAC34;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21FAC34:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FAC48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FAC48:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21FAC90;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21FAC90;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x118) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x118);
                goto L_21FAC90;
            }
            if ((x19 & 1) == 0) goto L_21FAC84;
            Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.Close(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x118)); // tail call
            return;
            L_21FAC78:
            return;
            L_21FAC84:
            Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.Show(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x118)); // tail call
            return;
            L_21FAC90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FAC94 Offset: 0x21FAC94
        public void OnShipOrders()
        {
            if ((*(0x3B0C63C) & 1) != 0) {
                x0 = this;
                goto L_21FACD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<OrdersScreen>()));
            *(0x3B0C63C) = 1;
            L_21FACD8:
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudShipInput.IsHudActive(x0);
            if ((t1 & 1) != 0) goto L_21FACFC;
            t2 = Pixelfactor.IP.UI.Screens.Home.UIHotKeyController.CanUseNavigateHotKey<object>((sp + 8));
            if ((t2 & 1) == 0) goto L_21FAE28;
            L_21FACFC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FAD14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FAD14:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21FAD34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21FAD34:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FAD48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FAD48:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21FAE38;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen) + 0xE0) != 0) {
                x19 = t3;
                goto L_21FAD7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            x19 = t3;
            L_21FAD7C:
            t4 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanShowOrdersForUnit(x19);
            if ((t4 & 1) == 0) goto L_21FAE28;
            if (*(0x3B067FC) != 0) {
                x0 = t4;
                goto L_21FADA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21FADA8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21FAE38;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_21FADD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            L_21FADD4:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21FADF0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21FADF0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FAE04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FAE04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21FAE38;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowOrdersScreen(x19, t5);
            L_21FAE28:
            return;
            L_21FAE38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FAE3C Offset: 0x21FAE3C
        public void OnTargetOrders()
        {
            if ((*(0x3B0C63D) & 1) != 0) {
                x0 = this;
                goto L_21FAE7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C63D) = 1;
            L_21FAE7C:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudShipInput.IsHudActive(x0);
            if ((t1 & 1) == 0) goto L_21FB040;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21FAE9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21FAE9C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21FAEBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21FAEBC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FAED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FAED0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21FB04C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_HudTarget(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                goto L_21FAF04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            L_21FAF04:
            t3 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t3 & 1) != 0) goto L_21FB040;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21FAF28;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21FAF28:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21FAF44;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21FAF44:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FAF58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FAF58:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21FB04C;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_HudTarget(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen) + 0xE0) != 0) {
                x19 = t4;
                goto L_21FAF8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            x19 = t4;
            L_21FAF8C:
            t5 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.CanShowOrdersForUnit(x19);
            if ((t5 & 1) == 0) goto L_21FB040;
            if (*(0x3B067FC) != 0) {
                x0 = t5;
                goto L_21FAFB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21FAFB8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21FB04C;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_21FAFE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            L_21FAFE4:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21FB000;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21FB000:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FB014;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FB014:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21FB04C;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_HudTarget(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowOrdersScreen(x19, t6); // tail call
            return;
            L_21FB040:
            return;
            L_21FB04C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FB050 Offset: 0x21FB050
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
