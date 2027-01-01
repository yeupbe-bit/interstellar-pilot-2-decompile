// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Common.dll
// Namespace: Pixelfactor.IP.Common.Factions
// TypeDefIndex: 11515
// ============================================================================
namespace Pixelfactor.IP.Common.Factions
{
    public enum FactionStrategy
    {
        // ---- Fields ----
        public int value__; // 0x0
        public const FactionStrategy Unspecified = 0;
        public const FactionStrategy Any = 65535;
        public const FactionStrategy War = 1;
        public const FactionStrategy Scout = 2;
        public const FactionStrategy Trade = 4;
        public const FactionStrategy Scavenge = 8;
        public const FactionStrategy Mine = 16;
        public const FactionStrategy BountyHunt = 32;
        public const FactionStrategy DealEquipment = 64;
        public const FactionStrategy PassengerTransport = 128;
        public const FactionStrategy Explore = 256;
        public const FactionStrategy Escort = 512;

    }
}
