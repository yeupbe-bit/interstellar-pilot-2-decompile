// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 10004
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelPatrolOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private int <PathDirection>k__BackingField; // 0x3C
        private bool <IsLooping>k__BackingField; // 0x40
        private List<ModelPatrolPathNode> <Nodes>k__BackingField; // 0x48
        private bool <IsLoop>k__BackingField; // 0x50

        // ---- Methods ----

        // RVA: 0x1E5F6E0 Offset: 0x1E5F6E0
        public int get_PathDirection()
        {
            return this.<PathDirection>k__BackingField;
        }

        // RVA: 0x1E5F6E8 Offset: 0x1E5F6E8
        public void set_PathDirection(int value)
        {
            this.<PathDirection>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F6F0 Offset: 0x1E5F6F0
        public bool get_IsLooping()
        {
            return this.<IsLooping>k__BackingField;
        }

        // RVA: 0x1E5F6F8 Offset: 0x1E5F6F8
        public void set_IsLooping(bool value)
        {
            this.<IsLooping>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5F704 Offset: 0x1E5F704
        public List<ModelPatrolPathNode> get_Nodes()
        {
            return this.<Nodes>k__BackingField;
        }

        // RVA: 0x1E5F70C Offset: 0x1E5F70C
        public void set_Nodes(List<ModelPatrolPathNode> value)
        {
            this.<Nodes>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x1E5F714 Offset: 0x1E5F714
        public bool get_IsLoop()
        {
            return this.<IsLoop>k__BackingField;
        }

        // RVA: 0x1E5F71C Offset: 0x1E5F71C
        public void set_IsLoop(bool value)
        {
            this.<IsLoop>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5F728 Offset: 0x1E5F728
        public override FleetOrderType get_OrderType()
        {
            return 3;
        }

        // RVA: 0x1E5EF04 Offset: 0x1E5EF04
        public void .ctor()
        {
            if ((*(0x3B0A3CB) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelPatrolPathNode>));
                goto L_1E5EF44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPatrolPathNode>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelPatrolPathNode>));
            *(0x3B0A3CB) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelPatrolPathNode>));
            L_1E5EF44:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5EF98;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Nodes>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
            L_1E5EF98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
