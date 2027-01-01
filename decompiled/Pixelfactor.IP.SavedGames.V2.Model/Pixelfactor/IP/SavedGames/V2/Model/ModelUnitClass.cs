// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9922
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public enum ModelUnitClass
    {
        // ---- Fields ----
        public int value__; // 0x0
        public const ModelUnitClass None = -1;
        public const ModelUnitClass Projectile_45mmAP = 30100;
        public const ModelUnitClass Projectile_72mmAP = 30200;
        public const ModelUnitClass Projectile_72mmHE = 30300;
        public const ModelUnitClass Projectile_95mmAP = 30400;
        public const ModelUnitClass Projectile_128mmAP = 30500;
        public const ModelUnitClass Projectile_Achilles = 29100;
        public const ModelUnitClass Station_AdvancedShipyard = 44103;
        public const ModelUnitClass Ship_Ares = 50;
        public const ModelUnitClass Ship_AresA = 0;
        public const ModelUnitClass Ship_AresX = 100;
        public const ModelUnitClass AsteroidCluster_TypeB = 200000;
        public const ModelUnitClass AsteroidCluster_TypeH = 200010;
        public const ModelUnitClass Asteroid_TypeB = 2000;
        public const ModelUnitClass Asteroid_TypeH = 1000;
        public const ModelUnitClass Station_BlackSailOutpost = 3000;
        public const ModelUnitClass Station_Brewery = 4000;
        public const ModelUnitClass Cargo_Container = 5000;
        public const ModelUnitClass Cargo_Ice = 6000;
        public const ModelUnitClass Cargo_Rock = 7000;
        public const ModelUnitClass Ship_Creon = 8001;
        public const ModelUnitClass Ship_CreonML = 9000;
        public const ModelUnitClass Ship_CreonA = 8000;
        public const ModelUnitClass Ship_CreonX = 8010;
        public const ModelUnitClass Ship_Drake = 38000;
        public const ModelUnitClass Ship_DrakeA = 39000;
        public const ModelUnitClass Ship_DrakeX = 39100;
        public const ModelUnitClass Projectile_ECM1 = 30600;
        public const ModelUnitClass Projectile_ECM2 = 30600;
        public const ModelUnitClass Station_Farm = 10000;
        public const ModelUnitClass Ship_Flyer = 11000;
        public const ModelUnitClass Ship_FlyerA = 12000;
        public const ModelUnitClass Ship_FlyerX = 13000;
        public const ModelUnitClass Ship_Hauler = 15010;
        public const ModelUnitClass Ship_HaulerP = 14000;
        public const ModelUnitClass Ship_HaulerA = 15000;
        public const ModelUnitClass Ship_HaulerH = 15100;
        public const ModelUnitClass Ship_HaulerM = 16000;
        public const ModelUnitClass Ship_Hornet = 40000;
        public const ModelUnitClass Ship_HornetA = 41000;
        public const ModelUnitClass Ship_HornetX = 41003;
        public const ModelUnitClass Station_Hospital = 17000;
        public const ModelUnitClass Station_HypersleepPodFactory = 18000;
        public const ModelUnitClass Projectile_Interceptor = 29200;
        public const ModelUnitClass Station_JewelleryFactory = 19000;
        public const ModelUnitClass Wormhole_Default = 20000;
        public const ModelUnitClass Wormhole_Unstable = 20010;
        public const ModelUnitClass Station_Laboratory = 37055;
        public const ModelUnitClass Projectile_Lancer = 29300;
        public const ModelUnitClass Station_LightWeaponsPlatform = 37206;
        public const ModelUnitClass Station_MediumWeaponsPlatform = 37205;
        public const ModelUnitClass Station_LightArmsFactory = 21000;
        public const ModelUnitClass Projectile_LS1Test = 29350;
        public const ModelUnitClass Ship_Magnus = 22010;
        public const ModelUnitClass Ship_MagnusA = 22000;
        public const ModelUnitClass Ship_MagnusEQ = 22050;
        public const ModelUnitClass Ship_MagnusX = 22005;
        public const ModelUnitClass Ship_MagnusXB = 22006;
        public const ModelUnitClass Station_EquipmentShop = 23000;
        public const ModelUnitClass Projectile_Mine1 = 30800;
        public const ModelUnitClass Projectile_Mine2 = 30820;
        public const ModelUnitClass Planet_Moon1 = 100136;
        public const ModelUnitClass Planet_Moon2 = 100137;
        public const ModelUnitClass Planet_Moon3 = 100138;
        public const ModelUnitClass Planet_Moon4 = 100139;
        public const ModelUnitClass Misc_Navbuoy = 24000;
        public const ModelUnitClass Ship_Orion = 55010;
        public const ModelUnitClass Ship_OrionA = 55000;
        public const ModelUnitClass Ship_OrionX = 55005;
        public const ModelUnitClass Ship_Overlord = 25010;
        public const ModelUnitClass Ship_OverlordA = 25000;
        public const ModelUnitClass Ship_OverlordX = 25003;
        public const ModelUnitClass Projectile_PhotonBurst1 = 30840;
        public const ModelUnitClass Projectile_PhotonBurst2 = 30860;
        public const ModelUnitClass Projectile_PhotonBurst3 = 30880;
        public const ModelUnitClass Ship_Pioneer = 26000;
        public const ModelUnitClass Ship_PioneerP = 27000;
        public const ModelUnitClass Ship_PioneerA = 28000;
        public const ModelUnitClass Ship_PioneerX = 28100;
        public const ModelUnitClass Planet_AlienOrange = 100070;
        public const ModelUnitClass Planet_AlienPurple = 100080;
        public const ModelUnitClass Planet_DevoidOfLife = 100060;
        public const ModelUnitClass Planet_Earth = 100040;
        public const ModelUnitClass Planet_EarthLike = 100041;
        public const ModelUnitClass Planet_FrozenTundra = 100020;
        public const ModelUnitClass Planet_JupitersCousin = 100030;
        public const ModelUnitClass Planet_OrangeWithImpacts = 100050;
        public const ModelUnitClass Planet_Volcanica = 100000;
        public const ModelUnitClass Planet_WinterWorld = 100010;
        public const ModelUnitClass Projectile_PlasmaPulse1 = 30900;
        public const ModelUnitClass Projectile_PlasmaPulse2 = 30920;
        public const ModelUnitClass Projectile_PlasmaPulse3 = 30940;
        public const ModelUnitClass Ship_Ranger = 600;
        public const ModelUnitClass Ship_RangerA = 620;
        public const ModelUnitClass Ship_RangerH = 625;
        public const ModelUnitClass Ship_RangerM = 630;
        public const ModelUnitClass Ship_RangerX = 635;
        public const ModelUnitClass Ship_Raptor = 800;
        public const ModelUnitClass Ship_RaptorA = 820;
        public const ModelUnitClass Ship_RaptorX = 825;
        public const ModelUnitClass Ship_Shuttle = 35000;
        public const ModelUnitClass Ship_ShuttleA = 36000;
        public const ModelUnitClass Ship_ShuttleP = 36100;
        public const ModelUnitClass Ship_ShuttleX = 36200;
        public const ModelUnitClass Ship_TesterSpeedy = 45000;
        public const ModelUnitClass Ship_Thunder = 55505;
        public const ModelUnitClass Ship_ThunderA = 55500;
        public const ModelUnitClass Ship_ThunderX = 55510;
        public const ModelUnitClass Ship_Venture = 700;
        public const ModelUnitClass Ship_VentureA = 710;
        public const ModelUnitClass Ship_VentureP = 720;
        public const ModelUnitClass Ship_VentureH = 730;
        public const ModelUnitClass Ship_VentureX = 712;
        public const ModelUnitClass Misc_StorageLocker = 38900;
        public const ModelUnitClass Ship_Debris = 34000;
        public const ModelUnitClass Misc_RequisitionPoints = 33000;
        public const ModelUnitClass Station_RepairShop = 37050;
        public const ModelUnitClass Station_Refinery = 32000;
        public const ModelUnitClass Station_VehiclePlant = 46000;
        public const ModelUnitClass Station_TradeStationTEF = 44000;
        public const ModelUnitClass Station_TradeStationLambda = 43000;
        public const ModelUnitClass Station_TradeStationDynamic = 44220;
        public const ModelUnitClass Station_TradeStationAlGhat = 42000;
        public const ModelUnitClass Station_TradeStation = 44200;
        public const ModelUnitClass Station_SectorHQ = 37000;
        public const ModelUnitClass Station_SmallOutpost = 37100;
        public const ModelUnitClass Station_Shipyard = 44100;
        public const ModelUnitClass Station_RationsFactory = 31000;
        public const ModelUnitClass Station_SmallSatellite = 60000;
        public const ModelUnitClass Station_Bar1 = 4100;
        public const ModelUnitClass Station_Scrapyard = 31015;
        public const ModelUnitClass GasCloud_Grey = 300300;
        public const ModelUnitClass GasCloud_ExtremeDark = 300200;
        public const ModelUnitClass GasCloud_CoolBlue = 300100;

    }
}
