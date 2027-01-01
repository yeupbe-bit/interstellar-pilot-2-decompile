// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
// TypeDefIndex: 10052
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
{
    public class ModelActiveTradeOrder : ModelActiveFleetOrder
    {
        // ---- Fields ----
        private ModelCustomTradeRoute <TradeRoute>k__BackingField; // 0x28
        private double <EndBuySellTime>k__BackingField; // 0x30
        private double <LastStateChangeTime>k__BackingField; // 0x38
        private ActiveTradeOrderState <CurrentState>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5FC10 Offset: 0x1E5FC10
        public ModelCustomTradeRoute get_TradeRoute()
        {
            return this.<TradeRoute>k__BackingField;
        }

        // RVA: 0x1E5FC18 Offset: 0x1E5FC18
        public void set_TradeRoute(ModelCustomTradeRoute value)
        {
            this.<TradeRoute>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5FC20 Offset: 0x1E5FC20
        public double get_EndBuySellTime()
        {
            return this;
        }

        // RVA: 0x1E5FC28 Offset: 0x1E5FC28
        public void set_EndBuySellTime(double value)
        {
            this.<EndBuySellTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5FC30 Offset: 0x1E5FC30
        public double get_LastStateChangeTime()
        {
            return this;
        }

        // RVA: 0x1E5FC38 Offset: 0x1E5FC38
        public void set_LastStateChangeTime(double value)
        {
            this.<LastStateChangeTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5FC40 Offset: 0x1E5FC40
        public ActiveTradeOrderState get_CurrentState()
        {
            return this.<CurrentState>k__BackingField;
        }

        // RVA: 0x1E5FC48 Offset: 0x1E5FC48
        public void set_CurrentState(ActiveTradeOrderState value)
        {
            this.<CurrentState>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5E770 Offset: 0x1E5E770
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
