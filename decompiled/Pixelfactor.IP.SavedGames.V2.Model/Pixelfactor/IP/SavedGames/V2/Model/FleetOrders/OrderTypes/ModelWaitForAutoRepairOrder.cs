// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 10020
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelWaitForAutoRepairOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private float <HullConditionThreshold>k__BackingField; // 0x3C
        private float <ShieldConditionThreshold>k__BackingField; // 0x40
        private float <ComponentsConditionThreshold>k__BackingField; // 0x44

        // ---- Methods ----

        // RVA: 0x1E5F968 Offset: 0x1E5F968
        public float get_HullConditionThreshold()
        {
            return this;
        }

        // RVA: 0x1E5F970 Offset: 0x1E5F970
        public void set_HullConditionThreshold(float value)
        {
            this.<HullConditionThreshold>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5F978 Offset: 0x1E5F978
        public float get_ShieldConditionThreshold()
        {
            return this;
        }

        // RVA: 0x1E5F980 Offset: 0x1E5F980
        public void set_ShieldConditionThreshold(float value)
        {
            this.<ShieldConditionThreshold>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5F988 Offset: 0x1E5F988
        public float get_ComponentsConditionThreshold()
        {
            return this;
        }

        // RVA: 0x1E5F990 Offset: 0x1E5F990
        public void set_ComponentsConditionThreshold(float value)
        {
            this.<ComponentsConditionThreshold>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5F998 Offset: 0x1E5F998
        public override FleetOrderType get_OrderType()
        {
            return 0x1e;
        }

        // RVA: 0x1E5F23C Offset: 0x1E5F23C
        public void .ctor()
        {
            this.<ComponentsConditionThreshold>k__BackingField = 0x3f73;
            MEM32(this + 0x10) = -1;
            this.<HullConditionThreshold>k__BackingField = f0;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
