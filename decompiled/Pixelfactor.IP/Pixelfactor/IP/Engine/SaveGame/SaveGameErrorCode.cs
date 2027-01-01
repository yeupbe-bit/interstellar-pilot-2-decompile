// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.SaveGame
// TypeDefIndex: 1697
// ============================================================================
namespace Pixelfactor.IP.Engine.SaveGame
{
    public enum SaveGameErrorCode
    {
        // ---- Fields ----
        public int value__; // 0x0
        public const SaveGameErrorCode Unknown = -1;
        public const SaveGameErrorCode None = 0;
        public const SaveGameErrorCode Export_Sectors = 100000;
        public const SaveGameErrorCode Export_Factions = 100100;
        public const SaveGameErrorCode Export_PatrolPaths = 100200;
        public const SaveGameErrorCode Export_FactionRelations = 100300;
        public const SaveGameErrorCode Export_FactionOpinions = 100400;
        public const SaveGameErrorCode Export_Units = 100500;
        public const SaveGameErrorCode Export_UnitComponents = 100600;
        public const SaveGameErrorCode Export_FactionIntel = 100700;
        public const SaveGameErrorCode Export_PassengerGroups = 100800;
        public const SaveGameErrorCode Export_Wormholes = 100900;
        public const SaveGameErrorCode Export_DockedUnits = 101000;
        public const SaveGameErrorCode Export_Fleets = 101100;
        public const SaveGameErrorCode Export_Dialog = 101200;
        public const SaveGameErrorCode Export_People = 101300;
        public const SaveGameErrorCode Export_DialogOwners = 101350;
        public const SaveGameErrorCode Export_FleetOrders = 101400;
        public const SaveGameErrorCode Export_Jobs = 101500;
        public const SaveGameErrorCode Export_FactionAI = 101600;
        public const SaveGameErrorCode Export_BountyBoards = 101700;
        public const SaveGameErrorCode Export_FleetSpawners = 101800;
        public const SaveGameErrorCode Export_Missions = 101900;
        public const SaveGameErrorCode Export_Player = 102000;
        public const SaveGameErrorCode Export_FactionTransactions = 102100;
        public const SaveGameErrorCode Export_ScenarioData = 102200;
        public const SaveGameErrorCode Export_Moons = 102300;
        public const SaveGameErrorCode Export_SeedOptions = 102400;
        public const SaveGameErrorCode Export_TriggerGroups = 102500;
        public const SaveGameErrorCode Export_EngineData = 102600;
        public const SaveGameErrorCode Export_DitchedUnits = 102700;
        public const SaveGameErrorCode Export_PlayerUnitFleetSettings = 102800;
        public const SaveGameErrorCode Export_PlayerDefaultFleetSettings = 102900;
        public const SaveGameErrorCode Export_TractoringUnits = 103000;
        public const SaveGameErrorCode Export_Claims = 103100;
        public const SaveGameErrorCode Export_Header = 109000;

    }
}
