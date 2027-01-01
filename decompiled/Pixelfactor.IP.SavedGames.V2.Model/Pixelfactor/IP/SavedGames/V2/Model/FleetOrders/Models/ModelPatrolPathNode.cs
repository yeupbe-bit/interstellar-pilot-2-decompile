// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.Models
// TypeDefIndex: 10023
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.Models
{
    public class ModelPatrolPathNode
    {
        // ---- Fields ----
        private Vec3 <SectorPosition>k__BackingField; // 0x10
        private ModelSector <Sector>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1E5FA00 Offset: 0x1E5FA00
        public Vec3 get_SectorPosition()
        {
            return this;
        }

        // RVA: 0x1E5FA0C Offset: 0x1E5FA0C
        public void set_SectorPosition(Vec3 value)
        {
            this.<SectorPosition>k__BackingField = f0;
            MEM64(this + 0x18) = f1;
            MEM32(this + 0x18) = f2;
            return;
        }

        // RVA: 0x1E5FA18 Offset: 0x1E5FA18
        public ModelSector get_Sector()
        {
            return this.<Sector>k__BackingField;
        }

        // RVA: 0x1E5FA20 Offset: 0x1E5FA20
        public void set_Sector(ModelSector value)
        {
            this.<Sector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5FA28 Offset: 0x1E5FA28
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
