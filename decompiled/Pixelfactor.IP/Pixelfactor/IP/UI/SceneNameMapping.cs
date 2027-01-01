// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 218
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class SceneNameMapping : MonoBehaviour
    {
        // ---- Fields ----
        public ScreenNavigator ScreenNavigator; // 0x18
        public ScreenBase BuySectorIntelConfirmScene; // 0x20
        public ScreenBase CargoPickerScene; // 0x28
        public ScreenBase DialogScene; // 0x30
        public ScreenBase CinematicScene; // 0x38
        public ScreenBase ComponentInfoScene; // 0x40
        public ScreenBase CreditsScene; // 0x48
        public ScreenBase EndGameScene; // 0x50
        public ScreenBase LoadGameScene; // 0x58
        public ScreenBase MenuSceneName; // 0x60
        public ScreenBase MessageScene; // 0x68
        public ScreenBase OptionsScene; // 0x70
        public ScreenBase IngameMenuScene; // 0x78
        public ScreenBase ScenarioSelectSceneName; // 0x80
        public ScreenBase MissionScene; // 0x88
        public ScreenBase BountyScene; // 0x90
        public ScreenBase BuySectorIntelScene; // 0x98
        public ScreenBase CargoTransferScene; // 0xA0
        public ScreenBase AmmoTypesScene; // 0xA8
        public ScreenBase FactionSettingsScene; // 0xB0
        public ScreenBase TransationsScene; // 0xB8
        public ScreenBase HudScene; // 0xC0
        public ScreenBase MessageBoxScene; // 0xC8
        public ScreenBase OrdersScene; // 0xD0
        public ScreenBase NewFleetOrderScreenSceneName; // 0xD8
        public ScreenBase PropertyScene; // 0xE0
        public ScreenBase StoreScene; // 0xE8
        public ScreenBase RenameUnitScene; // 0xF0
        public ScreenBase SectorMapScene; // 0xF8
        public ScreenBase ShipCargoScene; // 0x100
        public ScreenBase UnitInfoScene; // 0x108
        public ScreenBase ShipScanScene; // 0x110
        public ScreenBase GodModeScreenScene; // 0x118
        public ScreenBase DockedScreenScene; // 0x120
        public ScreenBase UnitPickerScene; // 0x128
        public ScreenBase UniverseGameTypeScene; // 0x130
        public ScreenBase UniverseSelectScene; // 0x138
        public ScreenBase UniverseSandboxSettingsScene; // 0x140
        public ScreenBase SkirmishSetupScene; // 0x148
        public ScreenBase SkirmishTeamSetupScene; // 0x150
        public ScreenBase CargoInfoScene; // 0x158
        public ScreenBase CargoTradeItemScene; // 0x160
        public ScreenBase CargoPricesScene; // 0x168
        public ScreenBase FactionsScene; // 0x170
        public ScreenBase PlayerLogScene; // 0x178
        public ScreenBase MessagesScene; // 0x180
        public ScreenBase FleetsScene; // 0x188
        public ScreenBase JobBoardScene; // 0x190
        public ScreenBase PassengersScreenSceneName; // 0x198
        public ScreenBase UnitRepairScene; // 0x1A0
        public ScreenBase DockedShipsScene; // 0x1A8
        public ScreenBase MissionsScene; // 0x1B0
        public ScreenBase RequestTaxiScene; // 0x1B8
        public ScreenBase ShipTradeItemScene; // 0x1C0
        public ScreenBase CargoTradeScene; // 0x1C8
        public ScreenBase UniverseMapScene; // 0x1D0
        public ScreenBase UnitComponentsScene; // 0x1D8
        public ScreenBase ShipTradeScene; // 0x1E0
        public ScreenBase SellShipScene; // 0x1E8
        public ScreenBase ComponentTradeScene; // 0x1F0
        public ScreenBase GameModeScene; // 0x1F8
        public ScreenBase BattlesScene; // 0x200
        public ScreenBase SectorPickerScreenScene; // 0x208
        public ScreenBase ScratchcardScene; // 0x210
        public ScreenBase UniverseBlueprintMapScene; // 0x218
        public ScreenBase EnterNumberScreenScene; // 0x220
        public ScreenBase EnterValueScreenScene; // 0x228
        public ScreenBase BuildModeScreenSceneName; // 0x230
        public ScreenBase BuildModePlacementScreenSceneName; // 0x238
        public ScreenBase FleetPickerScreenSceneName; // 0x240
        public ScreenBase PatrolOrderCreatorScreenName; // 0x248
        public ScreenBase UnitContextMenuScreenSceneName; // 0x250
        public ScreenBase TopPilotsScreenSceneName; // 0x258
        public ScreenBase AdjustSafeAreaScreenSceneName; // 0x260
        public ScreenBase FleetFormationStylePickerScreenSceneName; // 0x268
        public ScreenBase HypersleepScreenSceneName; // 0x270
        public ScreenBase EnterSliderIngameScreenScene; // 0x278
        public ScreenBase FleetSettingsScreenSceneName; // 0x280
        public ScreenBase FleetOrderSettingsScreenSceneName; // 0x288
        public ScreenBase ChangeSectorAppearanceScreenSceneName; // 0x290
        public ScreenBase SectorPositionContextScreenSceneName; // 0x298
        public ScreenBase FleetCargoScreen; // 0x2A0
        public ScreenBase UnitClassPickerScreen; // 0x2A8
        public ScreenBase CreateUnitVariantScreen; // 0x2B0
        public ScreenBase CreateUnitVariantComponentsScreen; // 0x2B8
        public ScreenBase CreateUnitVariantCargoScreen; // 0x2C0
        public ScreenBase ManageCustomVariantsScreen; // 0x2C8
        public ScreenBase MultiCargoPickerScreen; // 0x2D0
        public ScreenBase ChangeUnitCargoScreen; // 0x2D8
        public ScreenBase KeyBindingsScreen; // 0x2E0
        public ScreenBase FactionPickerScreen; // 0x2E8
        public ScreenBase EditUnitScreen; // 0x2F0

        // ---- Methods ----

        // RVA: 0x1F9D878 Offset: 0x1F9D878
        private void Awake()
        {
            if ((*(0x3B0B0C3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F9D8AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B0C3) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F9D8AC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.ScreenNavigator;
                goto L_1F9D8C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.ScreenNavigator;
            L_1F9D8C0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F9D8E4;
            Pixelfactor.IP.UI.SceneNameMapping.CreateScreenNameMapping(this); // tail call
            return;
            L_1F9D8E4:
            return;
        }

        // RVA: 0x1F9D8F0 Offset: 0x1F9D8F0
        public void CreateScreenNameMapping()
        {
            if ((*(0x3B0B0C4) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F9DD6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.AdjustSafeArea.AdjustSafeAreaScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.Battles.BattlesScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.BuySectorIntelConfirm.BuySectorIntelConfirmScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.CargoInfoScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.CargoTradeItemScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.Engine.CinematicScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.CompatibleProjectilesScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.ComponentInfoUI));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.CreditsUI));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.Engine.DialogController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Type, ScreenBase>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(DockedScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.EndGameUI));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.FactionTransactions.FactionTransactionsScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.FactionsScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.FleetFormations.FleetFormationStylePickerScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.GameMode.GameModeScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.Test.GodModeScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.JobBoardScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.LogScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.MainMenuScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.MessageBoxScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.MessageUI));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.MessagesUI));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.ActiveMission.MissionScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.MissionsScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.OptionsScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.OrdersScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.PassengersScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.PauseMenuUI));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.PropertyScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.RepairUI));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.ScenariosUI));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.Scratchcard.UI.ScratchcardScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.SectorPositionContextMenu.SectorPositionContextScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.SellShip.SellShipScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.ShipBuyScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.ShipTradeScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.StoreScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.UnitComponentsScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.UniverseBlueprintMap.UniverseBlueprintMapScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.UniverseSelect.UniverseSelectScreen));
            *(0x3B0B0C4) = 1;
            L_1F9DD6C:
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x20 = MEM64(this.ScreenNavigator + 0x30);
                x21 = typevar(Pixelfactor.IP.UI.Screens.BuySectorIntelConfirm.BuySectorIntelConfirmScreen);
                goto L_1F9DD9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x20 = MEM64(this.ScreenNavigator + 0x30);
            x21 = typevar(Pixelfactor.IP.UI.Screens.BuySectorIntelConfirm.BuySectorIntelConfirmScreen);
            L_1F9DD9C:
            t1 = System.Type.GetTypeFromHandle(x21);
            if (x20 == 0) {
                x0 = t1;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(x20, t1, this.BuySectorIntelConfirmScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t2 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t2;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t2, this.CargoPickerScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t3 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.Engine.DialogController));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t3;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t3, this.DialogScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t4 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.Engine.CinematicScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t4;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t4, this.CinematicScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t5 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.ComponentInfoUI));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t5;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t5, this.ComponentInfoScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t6 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.CreditsUI));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t6;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t6, this.CreditsScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t7 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.EndGameUI));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t7;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t7, this.EndGameScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t8 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.LoadGame.LoadGameScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t8;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t8, this.LoadGameScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t9 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.MainMenuScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t9;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t9, this.MenuSceneName);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t10 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.MessageUI));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t10;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t10, this.MessageScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t11 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.OptionsScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t11;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t11, this.OptionsScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t12 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.PauseMenuUI));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t12;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t12, this.IngameMenuScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t13 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.ScenariosUI));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t13;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t13, this.ScenarioSelectSceneName);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t14 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.ActiveMission.MissionScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t14;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t14, this.MissionScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t15 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.Bounty.BountyScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t15;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t15, this.BountyScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t16 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t16;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t16, this.BuySectorIntelScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t17 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t17;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t17, this.CargoTransferScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t18 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.CompatibleProjectilesScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t18;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t18, this.AmmoTypesScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t19 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.FactionSettings.FactionSettingsScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t19;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t19, this.FactionSettingsScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t20 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.FactionTransactions.FactionTransactionsScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t20;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t20, this.TransationsScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t21 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t21;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t21, this.HudScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t22 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.MessageBoxScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t22;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t22, this.MessageBoxScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t23 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.OrdersScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t23;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t23, this.OrdersScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t24 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t24;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t24, this.NewFleetOrderScreenSceneName);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t25 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.PropertyScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t25;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t25, this.PropertyScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t26 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.StoreScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t26;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t26, this.StoreScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t27 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t27;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t27, this.RenameUnitScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t28 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t28;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t28, this.SectorMapScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t29 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t29;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t29, this.ShipCargoScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t30 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t30;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t30, this.UnitInfoScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t31 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.ShipScan.ShipScanScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t31;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t31, this.ShipScanScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t32 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.Test.GodModeScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t32;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t32, this.GodModeScreenScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t33 = System.Type.GetTypeFromHandle(typevar(DockedScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t33;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t33, this.DockedScreenScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t34 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t34;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t34, this.UnitPickerScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t35 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t35;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t35, this.UniverseGameTypeScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t36 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.UniverseSelect.UniverseSelectScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t36;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t36, this.UniverseSelectScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t37 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.UniverseSandboxSettings.UniverseSandboxSettingsScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t37;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t37, this.UniverseSandboxSettingsScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t38 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t38;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t38, this.SkirmishSetupScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t39 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t39;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t39, this.SkirmishTeamSetupScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t40 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.CargoInfoScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t40;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t40, this.CargoInfoScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t41 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.CargoTradeItemScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t41;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t41, this.CargoTradeItemScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t42 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.CargoPrices.CargoPricesScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t42;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t42, this.CargoPricesScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t43 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.FactionsScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t43;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t43, this.FactionsScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t44 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.LogScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t44;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t44, this.PlayerLogScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t45 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.MessagesUI));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t45;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t45, this.MessagesScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t46 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t46;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t46, this.FleetsScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t47 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.JobBoardScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t47;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t47, this.JobBoardScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t48 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.PassengersScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t48;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t48, this.PassengersScreenSceneName);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t49 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.RepairUI));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t49;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t49, this.UnitRepairScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t50 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t50;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t50, this.DockedShipsScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t51 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.MissionsScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t51;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t51, this.MissionsScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t52 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t52;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t52, this.RequestTaxiScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t53 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.ShipBuyScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t53;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t53, this.ShipTradeItemScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t54 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t54;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t54, this.CargoTradeScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t55 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t55;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t55, this.UniverseMapScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t56 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.UnitComponentsScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t56;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t56, this.UnitComponentsScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t57 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.ShipTradeScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t57;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t57, this.ShipTradeScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t58 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.SellShip.SellShipScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t58;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t58, this.SellShipScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t59 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t59;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t59, this.ComponentTradeScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t60 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.GameMode.GameModeScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t60;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t60, this.GameModeScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t61 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.Battles.BattlesScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t61;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t61, this.BattlesScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t62 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t62;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t62, this.SectorPickerScreenScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t63 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.Scratchcard.UI.ScratchcardScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t63;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t63, this.ScratchcardScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t64 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.UniverseBlueprintMap.UniverseBlueprintMapScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t64;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t64, this.UniverseBlueprintMapScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t65 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t65;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t65, this.EnterNumberScreenScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t66 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t66;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t66, this.EnterValueScreenScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t67 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t67;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t67, this.BuildModeScreenSceneName);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t68 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t68;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t68, this.BuildModePlacementScreenSceneName);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t69 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t69;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t69, this.FleetPickerScreenSceneName);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t70 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t70;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t70, this.PatrolOrderCreatorScreenName);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t71 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t71;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t71, this.UnitContextMenuScreenSceneName);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t72 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t72;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t72, this.TopPilotsScreenSceneName);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t73 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.AdjustSafeArea.AdjustSafeAreaScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t73;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t73, this.AdjustSafeAreaScreenSceneName);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t74 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.FleetFormations.FleetFormationStylePickerScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t74;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t74, this.FleetFormationStylePickerScreenSceneName);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t75 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t75;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t75, this.HypersleepScreenSceneName);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t76 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t76;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t76, this.EnterSliderIngameScreenScene);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t77 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t77;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t77, this.FleetSettingsScreenSceneName);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t78 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.FleetOrderSettings.FleetOrderSettingsScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t78;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t78, this.FleetOrderSettingsScreenSceneName);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t79 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t79;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t79, this.ChangeSectorAppearanceScreenSceneName);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t80 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.SectorPositionContextMenu.SectorPositionContextScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t80;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t80, this.SectorPositionContextScreenSceneName);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t81 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t81;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t81, this.FleetCargoScreen);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t82 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t82;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t82, this.UnitClassPickerScreen);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t83 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t83;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t83, this.CreateUnitVariantScreen);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t84 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t84;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t84, this.CreateUnitVariantComponentsScreen);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t85 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantCargoScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t85;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t85, this.CreateUnitVariantCargoScreen);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t86 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantsScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t86;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t86, this.ManageCustomVariantsScreen);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t87 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t87;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t87, this.MultiCargoPickerScreen);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t88 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.Test.ChangeUnitCargo.ChangeUnitCargoScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t88;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t88, this.ChangeUnitCargoScreen);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t89 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t89;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t89, this.KeyBindingsScreen);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t90 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t90;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t90, this.FactionPickerScreen);
            if (this.ScreenNavigator == 0) goto L_1F9F180;
            t91 = System.Type.GetTypeFromHandle(typevar(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen));
            if (MEM64(this.ScreenNavigator + 0x30) == 0) {
                x0 = t91;
                goto L_1F9F180;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(MEM64(this.ScreenNavigator + 0x30), t91, this.EditUnitScreen); // tail call
            return;
            L_1F9F180:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9F184 Offset: 0x1F9F184
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
