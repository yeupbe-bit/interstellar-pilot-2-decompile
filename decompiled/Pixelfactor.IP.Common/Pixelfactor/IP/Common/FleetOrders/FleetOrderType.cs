// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Common.dll
// Namespace: Pixelfactor.IP.Common.FleetOrders
// TypeDefIndex: 11510
// ============================================================================
namespace Pixelfactor.IP.Common.FleetOrders
{
    public enum FleetOrderType
    {
        // ---- Fields ----
        public int value__; // 0x0
        public const FleetOrderType None = 0;
        public const FleetOrderType CollectCargo = 1;
        public const FleetOrderType Dock = 2;
        public const FleetOrderType Patrol = 3;
        public const FleetOrderType PatrolPath = 4;
        public const FleetOrderType RTB = 5;
        public const FleetOrderType Scavenge = 6;
        public const FleetOrderType Wait = 7;
        public const FleetOrderType AttackTarget = 8;
        public const FleetOrderType AttackGroup = 9;
        public const FleetOrderType AutonomousTrade = 10;
        public const FleetOrderType ManualTrade = 11;
        public const FleetOrderType Mine = 12;
        public const FleetOrderType MoveTo = 13;
        public const FleetOrderType SellCargo = 14;
        public const FleetOrderType Trade = 15;
        public const FleetOrderType JoinFleet = 16;
        public const FleetOrderType DisposeCargo = 17;
        public const FleetOrderType Protect = 18;
        public const FleetOrderType AutonomousTransportPassengers = 19;
        public const FleetOrderType AutonomousRoamLocationsObjective = 20;
        public const FleetOrderType AutonomousBountyHunterObjective = 21;
        public const FleetOrderType ManualRepair = 22;
        public const FleetOrderType Explore = 23;
        public const FleetOrderType RepairAtNearest = 24;
        public const FleetOrderType MoveToNearestFriendlyStation = 25;
        public const FleetOrderType EnterWormhole = 26;
        public const FleetOrderType ExploreSector = 27;
        public const FleetOrderType Undock = 28;
        public const FleetOrderType MoveToSector = 29;
        public const FleetOrderType WaitForAutoRepair = 30;
        public const FleetOrderType Rearm = 31;
        public const FleetOrderType ManualRearm = 32;
        public const FleetOrderType RearmAtNearest = 33;
        public const FleetOrderType BuildStation = 34;
        public const FleetOrderType ClaimUnit = 35;
        public const FleetOrderType SellShipAtNearest = 36;
        public const FleetOrderType ManualSellShip = 37;
        public const FleetOrderType Tow = 38;

    }
}
