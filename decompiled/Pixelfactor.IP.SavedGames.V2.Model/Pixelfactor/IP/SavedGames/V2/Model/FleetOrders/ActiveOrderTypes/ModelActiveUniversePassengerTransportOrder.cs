// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
// TypeDefIndex: 10055
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
{
    public class ModelActiveUniversePassengerTransportOrder : ModelActiveFleetOrder
    {
        // ---- Fields ----
        private ModelPassengerGroup <PassengerGroup>k__BackingField; // 0x28
        private double <EndBuySellTime>k__BackingField; // 0x30
        private double <LastStateChangeTime>k__BackingField; // 0x38
        private ActiveTransportPassengerOrderState <CurrentState>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5FC60 Offset: 0x1E5FC60
        public ModelPassengerGroup get_PassengerGroup()
        {
            return this.<PassengerGroup>k__BackingField;
        }

        // RVA: 0x1E5FC68 Offset: 0x1E5FC68
        public void set_PassengerGroup(ModelPassengerGroup value)
        {
            this.<PassengerGroup>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5FC70 Offset: 0x1E5FC70
        public double get_EndBuySellTime()
        {
            return this;
        }

        // RVA: 0x1E5FC78 Offset: 0x1E5FC78
        public void set_EndBuySellTime(double value)
        {
            this.<EndBuySellTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5FC80 Offset: 0x1E5FC80
        public double get_LastStateChangeTime()
        {
            return this;
        }

        // RVA: 0x1E5FC88 Offset: 0x1E5FC88
        public void set_LastStateChangeTime(double value)
        {
            this.<LastStateChangeTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5FC90 Offset: 0x1E5FC90
        public ActiveTransportPassengerOrderState get_CurrentState()
        {
            return this.<CurrentState>k__BackingField;
        }

        // RVA: 0x1E5FC98 Offset: 0x1E5FC98
        public void set_CurrentState(ActiveTransportPassengerOrderState value)
        {
            this.<CurrentState>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5E7C0 Offset: 0x1E5E7C0
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
