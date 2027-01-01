// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
// TypeDefIndex: 10049
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
{
    public class ModelActiveSellCargoOrder : ModelActiveFleetOrder
    {
        // ---- Fields ----
        private double <SellExpireTime>k__BackingField; // 0x28
        private ModelCargoClass <SellCargoClass>k__BackingField; // 0x30
        private ActiveSellCargoOrderState <State>k__BackingField; // 0x34
        private ModelUnit <TraderTargetUnit>k__BackingField; // 0x38

        // ---- Methods ----

        // RVA: 0x1E5FBB0 Offset: 0x1E5FBB0
        public double get_SellExpireTime()
        {
            return this;
        }

        // RVA: 0x1E5FBB8 Offset: 0x1E5FBB8
        public void set_SellExpireTime(double value)
        {
            this.<SellExpireTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5FBC0 Offset: 0x1E5FBC0
        public ModelCargoClass get_SellCargoClass()
        {
            return this.<SellCargoClass>k__BackingField;
        }

        // RVA: 0x1E5FBC8 Offset: 0x1E5FBC8
        public void set_SellCargoClass(ModelCargoClass value)
        {
            this.<SellCargoClass>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5FBD0 Offset: 0x1E5FBD0
        public ActiveSellCargoOrderState get_State()
        {
            return this.<State>k__BackingField;
        }

        // RVA: 0x1E5FBD8 Offset: 0x1E5FBD8
        public void set_State(ActiveSellCargoOrderState value)
        {
            this.<State>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5FBE0 Offset: 0x1E5FBE0
        public ModelUnit get_TraderTargetUnit()
        {
            return this.<TraderTargetUnit>k__BackingField;
        }

        // RVA: 0x1E5FBE8 Offset: 0x1E5FBE8
        public void set_TraderTargetUnit(ModelUnit value)
        {
            this.<TraderTargetUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x38), value); // tail call
            return;
        }

        // RVA: 0x1E5E768 Offset: 0x1E5E768
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
