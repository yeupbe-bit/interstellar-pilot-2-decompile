// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
// TypeDefIndex: 10056
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
{
    public class ModelActiveUniverseRoamOrder : ModelActiveFleetOrder
    {
        // ---- Fields ----
        private ModelSector <CurrentTargetSector>k__BackingField; // 0x28
        private Vec3 <CurrentTargetPosition>k__BackingField; // 0x30

        // ---- Methods ----

        // RVA: 0x1E5FCA0 Offset: 0x1E5FCA0
        public ModelSector get_CurrentTargetSector()
        {
            return this.<CurrentTargetSector>k__BackingField;
        }

        // RVA: 0x1E5FCA8 Offset: 0x1E5FCA8
        public void set_CurrentTargetSector(ModelSector value)
        {
            this.<CurrentTargetSector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5FCB0 Offset: 0x1E5FCB0
        public Vec3 get_CurrentTargetPosition()
        {
            return this;
        }

        // RVA: 0x1E5FCBC Offset: 0x1E5FCBC
        public void set_CurrentTargetPosition(Vec3 value)
        {
            this.<CurrentTargetPosition>k__BackingField = f0;
            MEM64(this + 0x38) = f1;
            MEM32(this + 0x38) = f2;
            return;
        }

        // RVA: 0x1E5E7A8 Offset: 0x1E5E7A8
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
