// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders
// TypeDefIndex: 9982
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders
{
    public class ModelActiveFleetOrder
    {
        // ---- Fields ----
        private double <TimeoutTime>k__BackingField; // 0x10
        private double <StartTime>k__BackingField; // 0x18
        private ModelFleetOrder <Order>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1E5F2E4 Offset: 0x1E5F2E4
        public double get_TimeoutTime()
        {
            return this;
        }

        // RVA: 0x1E5F2EC Offset: 0x1E5F2EC
        public void set_TimeoutTime(double value)
        {
            this.<TimeoutTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5F2F4 Offset: 0x1E5F2F4
        public double get_StartTime()
        {
            return this;
        }

        // RVA: 0x1E5F2FC Offset: 0x1E5F2FC
        public void set_StartTime(double value)
        {
            this.<StartTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5F304 Offset: 0x1E5F304
        public ModelFleetOrder get_Order()
        {
            return this.<Order>k__BackingField;
        }

        // RVA: 0x1E5F30C Offset: 0x1E5F30C
        public void set_Order(ModelFleetOrder value)
        {
            this.<Order>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5F314 Offset: 0x1E5F314
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
