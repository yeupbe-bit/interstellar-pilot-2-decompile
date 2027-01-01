// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Common.dll
// Namespace: Pixelfactor.IP.Common.FleetOrders
// TypeDefIndex: 11503
// ============================================================================
namespace Pixelfactor.IP.Common.FleetOrders
{
    public enum ActiveTransportPassengerOrderState
    {
        // ---- Fields ----
        public int value__; // 0x0
        public const ActiveTransportPassengerOrderState None = 0;
        public const ActiveTransportPassengerOrderState GoPickup = 1;
        public const ActiveTransportPassengerOrderState PickingUp = 2;
        public const ActiveTransportPassengerOrderState Transporting = 3;
        public const ActiveTransportPassengerOrderState Disembarking = 4;
        public const ActiveTransportPassengerOrderState PostDeliver = 5;
        public const ActiveTransportPassengerOrderState Embarking = 6;

    }
}
