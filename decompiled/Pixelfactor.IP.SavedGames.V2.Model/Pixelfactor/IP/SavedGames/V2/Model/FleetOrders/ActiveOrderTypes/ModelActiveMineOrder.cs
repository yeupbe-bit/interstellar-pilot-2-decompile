// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
// TypeDefIndex: 10039
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
{
    public class ModelActiveMineOrder : ModelActiveFleetOrder
    {
        // ---- Fields ----
        private ModelUnit <MineTarget>k__BackingField; // 0x28
        private ActiveMineOrderState <State>k__BackingField; // 0x30
        private float <AngleFromAsteroid>k__BackingField; // 0x34
        private float <DistanceFromAsteroid>k__BackingField; // 0x38

        // ---- Methods ----

        // RVA: 0x1E5FADC Offset: 0x1E5FADC
        public ModelUnit get_MineTarget()
        {
            return this.<MineTarget>k__BackingField;
        }

        // RVA: 0x1E5FAE4 Offset: 0x1E5FAE4
        public void set_MineTarget(ModelUnit value)
        {
            this.<MineTarget>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5FAEC Offset: 0x1E5FAEC
        public ActiveMineOrderState get_State()
        {
            return this.<State>k__BackingField;
        }

        // RVA: 0x1E5FAF4 Offset: 0x1E5FAF4
        public void set_State(ActiveMineOrderState value)
        {
            this.<State>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5FAFC Offset: 0x1E5FAFC
        public float get_AngleFromAsteroid()
        {
            return this;
        }

        // RVA: 0x1E5FB04 Offset: 0x1E5FB04
        public void set_AngleFromAsteroid(float value)
        {
            this.<AngleFromAsteroid>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5FB0C Offset: 0x1E5FB0C
        public float get_DistanceFromAsteroid()
        {
            return this;
        }

        // RVA: 0x1E5FB14 Offset: 0x1E5FB14
        public void set_DistanceFromAsteroid(float value)
        {
            this.<DistanceFromAsteroid>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5E740 Offset: 0x1E5E740
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
