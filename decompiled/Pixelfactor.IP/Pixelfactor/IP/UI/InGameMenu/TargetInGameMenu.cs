// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.InGameMenu
// TypeDefIndex: 888
// ============================================================================
namespace Pixelfactor.IP.UI.InGameMenu
{
    public class TargetInGameMenu : MonoBehaviour
    {
        // ---- Fields ----
        public UnitContextButton UnitContextMenuButton; // 0x18
        public ToggleWaypointButtonController ToggleWaypointButtonController; // 0x20
        public Button CargoTransferButton; // 0x28
        public Button ScanTargetButton; // 0x30
        public HudScreen Hud; // 0x38
        public Button ClearButton; // 0x40
        public Button TargetInfoButton; // 0x48
        private double nextUpdateScanButton; // 0x50

        // ---- Methods ----

        // RVA: 0x1EB3B80 Offset: 0x1EB3B80
        private void Awake()
        {
            if ((*(0x3B0A784) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EB3BD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.InGameMenu.TargetInGameMenu.CargoTransferButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.InGameMenu.TargetInGameMenu.ClearButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.InGameMenu.TargetInGameMenu.ScanTargetButtonOnClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A784) = 1;
            L_1EB3BD4:
            if (this.ScanTargetButton == 0) goto L_1EB3CC0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EB3CC0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.InGameMenu.TargetInGameMenu.ScanTargetButtonOnClick()));
            if (MEM64(this.ScanTargetButton + 0xF8) == 0) goto L_1EB3CC0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ScanTargetButton + 0xF8), x0);
            if (this.CargoTransferButton == 0) goto L_1EB3CC0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EB3CC0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.InGameMenu.TargetInGameMenu.CargoTransferButtonClick()));
            if (MEM64(this.CargoTransferButton + 0xF8) == 0) goto L_1EB3CC0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CargoTransferButton + 0xF8), x0);
            if (this.ClearButton == 0) goto L_1EB3CC0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EB3CC0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.InGameMenu.TargetInGameMenu.ClearButtonClick()));
            if (MEM64(this.ClearButton + 0xF8) == 0) goto L_1EB3CC0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ClearButton + 0xF8), x0); // tail call
            return;
            L_1EB3CC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB3CC4 Offset: 0x1EB3CC4
        private void Update()
        {
            if ((*(0x3B0A785) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB3D08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A785) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB3D08:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EB3D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EB3D1C:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EB3E1C;
            if (MEM32(x0 + 0xE0) != 0) goto L_1EB3D34;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1EB3D34:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1EB3D54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1EB3D54:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EB3D68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EB3D68:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EB3E40;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_1EB3E40;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_1EB3D98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            L_1EB3D98:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EB3E2C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EB3DBC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EB3DBC:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1EB3DD8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1EB3DD8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EB3DEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EB3DEC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EB3E40;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_1EB3E40;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x1B0) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x1B0);
                goto L_1EB3E40;
            }
            Pixelfactor.IP.UI.InGameMenuControllerUI.Close(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x1B0)); // tail call
            return;
            L_1EB3E1C:
            return;
            L_1EB3E2C:
            Pixelfactor.IP.UI.InGameMenu.TargetInGameMenu.RefreshVolatile(this); // tail call
            return;
            L_1EB3E40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB3FA4 Offset: 0x1EB3FA4
        public void Refresh()
        {
            if ((*(0x3B0A786) & 1) != 0) {
                x19 = this;
                goto L_1EB3FD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A786) = 1;
            L_1EB3FD4:
            if (this.TargetInfoButton == 0) {
                x0 = this.TargetInfoButton;
                goto L_1EB40A0;
            }
            t1 = UnityEngine.Component.get_gameObject(this.TargetInfoButton);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EB4004;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = t1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EB4004:
            if (*(0x3B07B16) != 0) goto L_1EB4024;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1EB4024:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EB4038;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EB4038:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EB40A0;
            if (x20 == 0) goto L_1EB40A0;
            UnityEngine.GameObject.SetActive(x20, (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x274) > *(0x2ADDD84) ? 1 : 0));
            if (this.Hud == 0) goto L_1EB40A0;
            if (this.UnitContextMenuButton == 0) {
                x0 = this.UnitContextMenuButton;
                goto L_1EB40A0;
            }
            Pixelfactor.IP.UI.UnitContextButton.SetUnit(this.UnitContextMenuButton, MEM64(this.Hud + 0x178));
            Pixelfactor.IP.UI.InGameMenu.TargetInGameMenu.RefreshScanButton(this);
            Pixelfactor.IP.UI.InGameMenu.TargetInGameMenu.RefreshVolatile(this); // tail call
            return;
            L_1EB40A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB3E44 Offset: 0x1EB3E44
        private void RefreshVolatile()
        {
            if ((*(0x3B0A787) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EB3E7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A787) = 1;
            L_1EB3E7C:
            if (this.Hud == 0) goto L_1EB3FA0;
            if (this.UnitContextMenuButton == 0) goto L_1EB3FA0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.Hud + 0x178);
                x21 = MEM64(this.UnitContextMenuButton + 0x40);
                goto L_1EB3EAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.Hud + 0x178);
            x21 = MEM64(this.UnitContextMenuButton + 0x40);
            L_1EB3EAC:
            t1 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1EB3EEC;
            }
            if (this.Hud == 0) {
                x0 = t1;
                goto L_1EB3FA0;
            }
            if (this.UnitContextMenuButton == 0) {
                x0 = this.UnitContextMenuButton;
                goto L_1EB3FA0;
            }
            MEM64(this.UnitContextMenuButton + 0x40) = MEM64(this.Hud + 0x178);
            IL2CPP_WRITE_BARRIER((this.UnitContextMenuButton + 0x40), MEM64(this.Hud + 0x178));
            if (this.UnitContextMenuButton == 0) {
                x0 = this.UnitContextMenuButton;
                goto L_1EB3FA0;
            }
            Pixelfactor.IP.UI.UnitContextButton.Refresh(this.UnitContextMenuButton);
            L_1EB3EEC:
            if (this.Hud == 0) goto L_1EB3FA0;
            if (this.ToggleWaypointButtonController == 0) {
                x0 = this.ToggleWaypointButtonController;
                goto L_1EB3FA0;
            }
            MEM64(this.ToggleWaypointButtonController + 0x20) = MEM64(this.Hud + 0x178);
            IL2CPP_WRITE_BARRIER((this.ToggleWaypointButtonController + 0x20), MEM64(this.Hud + 0x178));
            t2 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (t2 <= this.nextUpdateScanButton) goto L_1EB3F38;
            Pixelfactor.IP.UI.InGameMenu.TargetInGameMenu.RefreshScanButton(this);
            t3 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.nextUpdateScanButton = (t3 + ?);
            L_1EB3F38:
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_1EB3FA0;
            }
            t4 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (this.Hud == 0) {
                x0 = t4;
                goto L_1EB3FA0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x19 = t4;
                x20 = this.CargoTransferButton;
                x21 = MEM64(this.Hud + 0x178);
                goto L_1EB3F74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x19 = t4;
            x20 = this.CargoTransferButton;
            x21 = MEM64(this.Hud + 0x178);
            L_1EB3F74:
            t5 = Pixelfactor.IP.Engine.WorldHelper.CanTransferCargoToUnit(x19, x21);
            if (x20 == 0) {
                x0 = t5;
                goto L_1EB3FA0;
            }
            UnityEngine.UI.Selectable.set_interactable(x20, (t5 & 1)); // tail call
            return;
            L_1EB3FA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB40A4 Offset: 0x1EB40A4
        private void RefreshScanButton()
        {
            if ((*(0x3B0A788) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EB40D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A788) = 1;
            L_1EB40D0:
            local_8 = 0;
            if (this.Hud == 0) goto L_1EB412C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x19 = this.ScanTargetButton;
                x20 = MEM64(this.Hud + 0x178);
                goto L_1EB40FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x19 = this.ScanTargetButton;
            x20 = MEM64(this.Hud + 0x178);
            L_1EB40FC:
            t1 = Pixelfactor.IP.Engine.WorldHelper.CanPlayerScanUnit(x20, (sp + 8));
            if (x19 == 0) {
                x0 = t1;
                goto L_1EB412C;
            }
            UnityEngine.UI.Selectable.set_interactable(x19, (t1 & 1));
            return;
            L_1EB412C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB4130 Offset: 0x1EB4130
        private void CargoTransferButtonClick()
        {
            if ((*(0x3B0A789) & 1) != 0) {
                x19 = this;
                goto L_1EB415C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A789) = 1;
            L_1EB415C:
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_1EB4224;
            }
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (this.Hud == 0) {
                x0 = t1;
                goto L_1EB4224;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(this.Hud + 0x178);
                goto L_1EB4194;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x20 = t1;
            x21 = MEM64(this.Hud + 0x178);
            L_1EB4194:
            t2 = Pixelfactor.IP.Engine.WorldHelper.CanTransferCargoToUnit(x20, x21);
            if ((t2 & 1) == 0) goto L_1EB4218;
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                goto L_1EB41C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EB41C8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EB4224;
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_1EB4224;
            }
            t3 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (this.Hud == 0) {
                x0 = t3;
                goto L_1EB4224;
            }
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoTransferScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t3, MEM64(this.Hud + 0x178)); // tail call
            return;
            L_1EB4218:
            return;
            L_1EB4224:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB4228 Offset: 0x1EB4228
        private void ScanTargetButtonOnClick()
        {
            if ((*(0x3B0A78A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EB4260;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A78A) = 1;
            L_1EB4260:
            local_8 = 0;
            if (this.Hud == 0) goto L_1EB4310;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x19 = MEM64(this.Hud + 0x178);
                goto L_1EB4288;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x19 = MEM64(this.Hud + 0x178);
            L_1EB4288:
            t1 = Pixelfactor.IP.Engine.WorldHelper.CanPlayerScanUnit(x19, (sp + 8));
            if ((t1 & 1) == 0) goto L_1EB4304;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB42B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB42B4:
            if (*(0x3B067FB) != 0) goto L_1EB42D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EB42D4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EB42E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EB42E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EB4310;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_1EB4310;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.TryScanTarget(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            L_1EB4304:
            return;
            L_1EB4310:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB4314 Offset: 0x1EB4314
        private void ClearButtonClick()
        {
            if ((*(0x3B0A78B) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB4344;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A78B) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB4344:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EB4354;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EB4354:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_1EB4374;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_1EB4374:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EB4388;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EB4388:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EB4404;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_1EB4404;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.set_CurrentTarget(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480), 0);
            if (MEM8(x20 + 0x7FB) != 0) goto L_1EB43C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x20 + 0x7FB) = 1;
            L_1EB43C4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EB43D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EB43D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EB4404;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_1EB4404;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x1B0) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x1B0);
                goto L_1EB4404;
            }
            Pixelfactor.IP.UI.InGameMenuControllerUI.Close(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x1B0)); // tail call
            return;
            L_1EB4404:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB4408 Offset: 0x1EB4408
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
