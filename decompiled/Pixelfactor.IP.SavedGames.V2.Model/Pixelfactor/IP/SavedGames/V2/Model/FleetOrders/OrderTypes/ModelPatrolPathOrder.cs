// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 10005
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelPatrolPathOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private int <PathDirection>k__BackingField; // 0x3C
        private bool <IsLooping>k__BackingField; // 0x40
        private ModelSectorPatrolPath <PatrolPath>k__BackingField; // 0x48

        // ---- Methods ----

        // RVA: 0x1E5F730 Offset: 0x1E5F730
        public int get_PathDirection()
        {
            return this.<PathDirection>k__BackingField;
        }

        // RVA: 0x1E5F738 Offset: 0x1E5F738
        public void set_PathDirection(int value)
        {
            this.<PathDirection>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F740 Offset: 0x1E5F740
        public bool get_IsLooping()
        {
            return this.<IsLooping>k__BackingField;
        }

        // RVA: 0x1E5F748 Offset: 0x1E5F748
        public void set_IsLooping(bool value)
        {
            this.<IsLooping>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5F754 Offset: 0x1E5F754
        public ModelSectorPatrolPath get_PatrolPath()
        {
            return this.<PatrolPath>k__BackingField;
        }

        // RVA: 0x1E5F75C Offset: 0x1E5F75C
        public void set_PatrolPath(ModelSectorPatrolPath value)
        {
            this.<PatrolPath>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x1E5F764 Offset: 0x1E5F764
        public override FleetOrderType get_OrderType()
        {
            return 4;
        }

        // RVA: 0x1E5EF9C Offset: 0x1E5EF9C
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
