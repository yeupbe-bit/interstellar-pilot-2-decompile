// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 40
// ============================================================================
namespace Pixelfactor.IP
{
    public static class ScreenNames
    {
        // ---- Fields ----
        public static string BuySectorIntelConfirmScene; // 0x0
        public static string CargoPickerScene; // 0x8
        public static string SkirmishTeamSetupScene; // 0x10
        public static string LoadingSceneName; // 0x18
        public static string LoadGameScene; // 0x20
        public static string OptionsScene; // 0x28
        public static string FactionSettingsScene; // 0x30
        public static string TestScreenScene; // 0x38
        public static string UnitPickerScene; // 0x40
        public static string SectorPickerScreenScene; // 0x48
        public static string CargoTransferScene; // 0x50
        public static string TransationsScene; // 0x58
        public static string BuySectorIntelScene; // 0x60
        public static string BountyScene; // 0x68
        public static string ShipScanScene; // 0x70
        public static string MessageBoxScene; // 0x78
        public static string StoreScene; // 0x80
        public static string OrdersScene; // 0x88
        public static string NewFleetOrderScreenSceneName; // 0x90
        public static string RenameUnitScene; // 0x98
        public static string PropertyScene; // 0xA0
        public static string CargoPricesScene; // 0xA8
        public static string UniverseGameTypeScene; // 0xB0
        public static string UniverseSelectScene; // 0xB8
        public static string UniverseSandboxSettingsScene; // 0xC0
        public static string UnitComponentsScene; // 0xC8
        public static string UIScaleScreenName; // 0xD0
        public static string LandingSceneName; // 0xD8
        public static string MenuSceneName; // 0xE0
        public static string ScenarioSelectSceneName; // 0xE8
        public static string SkirmishSetupScene; // 0xF0
        public static string TutorialSelectScene; // 0xF8
        public static string BattlesScene; // 0x100
        public static string GameModeScene; // 0x108
        public static string CreditsScene; // 0x110
        public static string NewsScene; // 0x118
        public static string DockedScreenScene; // 0x120
        public static string HudScene; // 0x128
        public static string PlayerLogScene; // 0x130
        public static string DialogScene; // 0x138
        public static string IngameMenuScene; // 0x140
        public static string CinematicScene; // 0x148
        public static string EndGameScene; // 0x150
        public static string MissionsScene; // 0x158
        public static string MissionScene; // 0x160
        public static string MessagesScene; // 0x168
        public static string FleetsScene; // 0x170
        public static string MessageScene; // 0x178
        public static string UnitInfoScene; // 0x180
        public static string ComponentInfoScene; // 0x188
        public static string CargoTradeItemScene; // 0x190
        public static string CargoInfoScene; // 0x198
        public static string FactionsScene; // 0x1A0
        public static string ShipTradeScene; // 0x1A8
        public static string UnitRepairScene; // 0x1B0
        public static string JobBoardScene; // 0x1B8
        public static string CargoTradeScene; // 0x1C0
        public static string ShipTradeItemScene; // 0x1C8
        public static string PassengersScreenSceneName; // 0x1D0
        public static string SectorMapScene; // 0x1D8
        public static string UniverseMapScene; // 0x1E0
        public static string ShipCargoScene; // 0x1E8
        public static string DockedShipsScene; // 0x1F0
        public static string BuyShipScreen; // 0x1F8
        public static string SellShipScene; // 0x200
        public static string ComponentTradeScene; // 0x208
        public static string RequestTaxiScene; // 0x210
        public static readonly string EngineScene; // 0x218
        public static string AmmoTypesScene; // 0x220
        public static string ScratchcardScene; // 0x228
        public static string UniverseBlueprintMapScene; // 0x230
        public static string EnterNumberScreenScene; // 0x238
        public static string UIControllerScene; // 0x240
        public static string BuildModeScreenSceneName; // 0x248
        public static string BuildModePlacementScreenSceneName; // 0x250
        public static string FleetPickerScreenSceneName; // 0x258
        public static string PatrolOrderCreatorScreenName; // 0x260
        public static string UnitContextMenuScreenSceneName; // 0x268
        public static string TopPilotsScreenSceneName; // 0x270
        public static string AdjustSafeAreaScreenSceneName; // 0x278
        public static string FleetFormationStylePickerScreenSceneName; // 0x280
        public static string HypersleepScreenSceneName; // 0x288
        public static string EnterSliderIngameScreenScene; // 0x290
        public static string FleetSettingsScreenSceneName; // 0x298
        public static string FleetOrderSettingsScreenSceneName; // 0x2A0
        public static string ChangeSectorAppearanceScreenSceneName; // 0x2A8
        public static string SectorPositionContextScreenSceneName; // 0x2B0

        // ---- Methods ----

        // RVA: 0x1D6BC78 Offset: 0x1D6BC78
        private static void .cctor()
        {
            if ((*(0x3B09CD7) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.ScreenNames));
                x21 = &slot("UnitPickerScreenScene" /* string literal */);
                x22 = &slot("GodModeScreenScene" /* string literal */);
                x23 = &slot("SkirmishTeamSetupScreenScene" /* string literal */);
                x24 = &slot("FactionSettingsScreenScene" /* string literal */);
                x25 = &slot("OptionsScreenScene" /* string literal */);
                x26 = &slot("LoadGameScreenScene" /* string literal */);
                x27 = &slot("LoadingScene" /* string literal */);
                x28 = &slot("CargoPickerScreenScene" /* string literal */);
                goto L_1D6C108;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ScreenNames));
            IL2CPP_RUNTIME_CLASS_INIT("FleetPickerScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("FleetsScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("UnitPickerScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("MissionsScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("CargoPricesScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("FleetSettingsScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("RenameUnitScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("SkirmishSetupScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("OptionsScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("LoadingScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("BuildModePlacementScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("HudScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("GodModeScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("UniverseBlueprintMapScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("FleetOrderSettingsScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("JobBoardScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("PassengersScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("CargoTransferScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("EndGameScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ComponentAmmoScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("UnitComponentsScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ChangeSectorAppearanceScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("SectorPickerScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("BuySectorIntelConfirmScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("EnterSliderIngameScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("BuildModeScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("UnitContextMenuScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("DialogScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("UIScaleScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("CargoInfoScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ShipTradeScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("PatrolOrderCreatorScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ShipScanScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("MenuScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("FleetOrdersScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("SectorPositionContextScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("UnitInfoScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("RepairScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("BuySectorIntelScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("UniverseGameTypeScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("HypersleepScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("TutorialsScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("MessagesScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ShipBuyScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("DockedShipsScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("BountyScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("NewsScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("StoreScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("EnterNumberScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("MissionScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("CinematicScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("LoadGameScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ScratchcardScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("PlayerLogScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("FactionsScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("RequestTaxiScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("FactionSettingsScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("UniverseSelectScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("FleetFormationStylePickerScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("UniverseSandboxSettingsScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("GameModeScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("MessageBoxScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ComponentTradeScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("SkirmishTeamSetupScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("AdjustSafeAreaScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("PropertyScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ComponentInfoScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("CreditsScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("MessageScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("BattlesScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("UniverseMapScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ShipCargoScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("CargoTradeItemScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("CargoPickerScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("UIControllerScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ShipSellScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("InGameMenuScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("EngineScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("CargoTradeScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ScenarioSelectScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("DockedScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("LandingScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("TopPilotsScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("SectorMapScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("TransactionsScreenScene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("NewFleetOrderScreenScene" /* string literal */);
            *(0x3B09CD7) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.ScreenNames));
            x21 = &slot("UnitPickerScreenScene" /* string literal */);
            x22 = &slot("GodModeScreenScene" /* string literal */);
            x23 = &slot("SkirmishTeamSetupScreenScene" /* string literal */);
            x24 = &slot("FactionSettingsScreenScene" /* string literal */);
            x25 = &slot("OptionsScreenScene" /* string literal */);
            x26 = &slot("LoadGameScreenScene" /* string literal */);
            x27 = &slot("LoadingScene" /* string literal */);
            x28 = &slot("CargoPickerScreenScene" /* string literal */);
            L_1D6C108:
            MEM64(MEM64(MEM64(x19) + 0xB8)) = local_b0;
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x19) + 0xB8), local_b0);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x8) = MEM64(x28);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x8), MEM64(x28));
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10) = MEM64(x23);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x10), MEM64(x23));
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x18) = MEM64(x27);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x18), MEM64(x27));
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x20) = MEM64(x26);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x20), MEM64(x26));
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x28) = MEM64(x25);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x28), MEM64(x25));
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x30) = MEM64(x24);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x30), MEM64(x24));
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x38) = MEM64(x22);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x38), MEM64(x22));
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x40) = MEM64(x21);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x40), MEM64(x21));
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x48) = "SectorPickerScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x48), "SectorPickerScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x50) = "CargoTransferScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x50), "CargoTransferScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x58) = "TransactionsScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x58), "TransactionsScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x60) = "BuySectorIntelScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x60), "BuySectorIntelScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x68) = "BountyScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x68), "BountyScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x70) = "ShipScanScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x70), "ShipScanScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x78) = "MessageBoxScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x78), "MessageBoxScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x80) = "StoreScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x80), "StoreScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x88) = "FleetOrdersScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x88), "FleetOrdersScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x90) = "NewFleetOrderScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x90), "NewFleetOrderScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x98) = "RenameUnitScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x98), "RenameUnitScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0xA0) = "PropertyScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0xA0), "PropertyScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0xA8) = "CargoPricesScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0xA8), "CargoPricesScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0xB0) = "UniverseGameTypeScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0xB0), "UniverseGameTypeScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0xB8) = "UniverseSelectScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0xB8), "UniverseSelectScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0xC0) = "UniverseSandboxSettingsScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0xC0), "UniverseSandboxSettingsScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0xC8) = "UnitComponentsScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0xC8), "UnitComponentsScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0xD0) = "UIScaleScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0xD0), "UIScaleScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0xD8) = "LandingScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0xD8), "LandingScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0xE0) = "MenuScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0xE0), "MenuScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0xE8) = "ScenarioSelectScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0xE8), "ScenarioSelectScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0xF0) = "SkirmishSetupScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0xF0), "SkirmishSetupScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0xF8) = "TutorialsScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0xF8), "TutorialsScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x100) = "BattlesScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x100), "BattlesScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x108) = "GameModeScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x108), "GameModeScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x110) = "CreditsScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x110), "CreditsScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x118) = "NewsScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x118), "NewsScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x120) = "DockedScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x120), "DockedScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x128) = "HudScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x128), "HudScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x130) = "PlayerLogScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x130), "PlayerLogScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x138) = "DialogScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x138), "DialogScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x140) = "InGameMenuScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x140), "InGameMenuScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x148) = "CinematicScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x148), "CinematicScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x150) = "EndGameScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x150), "EndGameScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x158) = "MissionsScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x158), "MissionsScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x160) = "MissionScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x160), "MissionScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x168) = "MessagesScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x168), "MessagesScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x170) = "FleetsScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x170), "FleetsScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x178) = "MessageScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x178), "MessageScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x180) = "UnitInfoScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x180), "UnitInfoScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x188) = "ComponentInfoScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x188), "ComponentInfoScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x190) = "CargoTradeItemScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x190), "CargoTradeItemScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x198) = "CargoInfoScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x198), "CargoInfoScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x1A0) = "FactionsScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x1a0), "FactionsScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x1A8) = "ShipTradeScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x1a8), "ShipTradeScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x1B0) = "RepairScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x1b0), "RepairScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x1B8) = "JobBoardScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x1b8), "JobBoardScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x1C0) = "CargoTradeScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x1c0), "CargoTradeScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x1C8) = "ShipBuyScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x1c8), "ShipBuyScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x1D0) = "PassengersScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x1d0), "PassengersScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x1D8) = "SectorMapScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x1d8), "SectorMapScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x1E0) = "UniverseMapScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x1e0), "UniverseMapScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x1E8) = "ShipCargoScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x1e8), "ShipCargoScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x1F0) = "DockedShipsScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x1f0), "DockedShipsScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x1F8) = "ShipBuyScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x1f8), "ShipBuyScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x200) = "ShipSellScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x200), "ShipSellScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x208) = "ComponentTradeScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x208), "ComponentTradeScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x210) = "RequestTaxiScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x210), "RequestTaxiScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x218) = "EngineScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x218), "EngineScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x220) = "ComponentAmmoScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x220), "ComponentAmmoScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x228) = "ScratchcardScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x228), "ScratchcardScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x230) = "UniverseBlueprintMapScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x230), "UniverseBlueprintMapScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x238) = "EnterNumberScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x238), "EnterNumberScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x240) = "UIControllerScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x240), "UIControllerScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x248) = "BuildModeScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x248), "BuildModeScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x250) = "BuildModePlacementScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x250), "BuildModePlacementScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x258) = "FleetPickerScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x258), "FleetPickerScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x260) = "PatrolOrderCreatorScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x260), "PatrolOrderCreatorScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x268) = "UnitContextMenuScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x268), "UnitContextMenuScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x270) = "TopPilotsScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x270), "TopPilotsScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x278) = "AdjustSafeAreaScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x278), "AdjustSafeAreaScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x280) = "FleetFormationStylePickerScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x280), "FleetFormationStylePickerScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x288) = "HypersleepScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x288), "HypersleepScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x290) = "EnterSliderIngameScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x290), "EnterSliderIngameScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x298) = "FleetSettingsScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x298), "FleetSettingsScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x2A0) = "FleetOrderSettingsScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x2a0), "FleetOrderSettingsScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x2A8) = "ChangeSectorAppearanceScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x2a8), "ChangeSectorAppearanceScreenScene" /* string literal */);
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x2B0) = "SectorPositionContextScreenScene" /* string literal */;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x2b0), "SectorPositionContextScreenScene" /* string literal */); // tail call
            return;
        }
    }
}
