// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
// TypeDefIndex: 10043
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
{
    public class ModelActivePatrolOrder : ModelActiveFleetOrder
    {
        // ---- Fields ----
        private int <PathDirection>k__BackingField; // 0x28
        private int <NodeIndex>k__BackingField; // 0x2C
        private int <StartNodeIndex>k__BackingField; // 0x30

        // ---- Methods ----

        // RVA: 0x1E5FB2C Offset: 0x1E5FB2C
        public int get_PathDirection()
        {
            return this.<PathDirection>k__BackingField;
        }

        // RVA: 0x1E5FB34 Offset: 0x1E5FB34
        public void set_PathDirection(int value)
        {
            this.<PathDirection>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5FB3C Offset: 0x1E5FB3C
        public int get_NodeIndex()
        {
            return this.<NodeIndex>k__BackingField;
        }

        // RVA: 0x1E5FB44 Offset: 0x1E5FB44
        public void set_NodeIndex(int value)
        {
            this.<NodeIndex>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5FB4C Offset: 0x1E5FB4C
        public int get_StartNodeIndex()
        {
            return this.<StartNodeIndex>k__BackingField;
        }

        // RVA: 0x1E5FB54 Offset: 0x1E5FB54
        public void set_StartNodeIndex(int value)
        {
            this.<StartNodeIndex>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5E750 Offset: 0x1E5E750
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
