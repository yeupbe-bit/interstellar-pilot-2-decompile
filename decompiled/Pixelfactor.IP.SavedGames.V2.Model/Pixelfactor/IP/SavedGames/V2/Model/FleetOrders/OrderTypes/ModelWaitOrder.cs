// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 10021
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelWaitOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private float <WaitTime>k__BackingField; // 0x3C

        // ---- Methods ----

        // RVA: 0x1E5F9A0 Offset: 0x1E5F9A0
        public float get_WaitTime()
        {
            return this;
        }

        // RVA: 0x1E5F9A8 Offset: 0x1E5F9A8
        public void set_WaitTime(float value)
        {
            this.<WaitTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5F9B0 Offset: 0x1E5F9B0
        public override FleetOrderType get_OrderType()
        {
            return 7;
        }

        // RVA: 0x1E5F094 Offset: 0x1E5F094
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
