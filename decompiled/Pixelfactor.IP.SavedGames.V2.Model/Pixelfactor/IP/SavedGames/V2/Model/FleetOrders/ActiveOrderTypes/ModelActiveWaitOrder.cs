// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
// TypeDefIndex: 10059
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
{
    public class ModelActiveWaitOrder : ModelActiveFleetOrder
    {
        // ---- Fields ----
        private double <WaitExpiryTime>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x1E5FCC8 Offset: 0x1E5FCC8
        public double get_WaitExpiryTime()
        {
            return this;
        }

        // RVA: 0x1E5FCD0 Offset: 0x1E5FCD0
        public void set_WaitExpiryTime(double value)
        {
            this.<WaitExpiryTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5E778 Offset: 0x1E5E778
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
