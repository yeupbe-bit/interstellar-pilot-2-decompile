// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
// TypeDefIndex: 10034
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
{
    public class ModelActiveExploreOrder : ModelActiveFleetOrder
    {
        // ---- Fields ----
        private ModelSector <CurrentTargetSector>k__BackingField; // 0x28
        private Vec3 <CurrentTargetSectorPosition>k__BackingField; // 0x30
        private ModelUnit <CurrentTargetWormhole>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5FA80 Offset: 0x1E5FA80
        public ModelSector get_CurrentTargetSector()
        {
            return this.<CurrentTargetSector>k__BackingField;
        }

        // RVA: 0x1E5FA88 Offset: 0x1E5FA88
        public void set_CurrentTargetSector(ModelSector value)
        {
            this.<CurrentTargetSector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5FA90 Offset: 0x1E5FA90
        public Vec3 get_CurrentTargetSectorPosition()
        {
            return this;
        }

        // RVA: 0x1E5FA9C Offset: 0x1E5FA9C
        public void set_CurrentTargetSectorPosition(Vec3 value)
        {
            this.<CurrentTargetSectorPosition>k__BackingField = f0;
            MEM64(this + 0x38) = f1;
            MEM32(this + 0x38) = f2;
            return;
        }

        // RVA: 0x1E5FAA8 Offset: 0x1E5FAA8
        public ModelUnit get_CurrentTargetWormhole()
        {
            return this.<CurrentTargetWormhole>k__BackingField;
        }

        // RVA: 0x1E5FAB0 Offset: 0x1E5FAB0
        public void set_CurrentTargetWormhole(ModelUnit value)
        {
            this.<CurrentTargetWormhole>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5E7C8 Offset: 0x1E5E7C8
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
