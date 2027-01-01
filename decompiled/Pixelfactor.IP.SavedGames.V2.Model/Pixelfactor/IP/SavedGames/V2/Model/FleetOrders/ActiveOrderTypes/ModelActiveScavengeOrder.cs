// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
// TypeDefIndex: 10048
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes
{
    public class ModelActiveScavengeOrder : ModelActiveFleetOrder
    {
        // ---- Fields ----
        private Nullable<Vec3> <Position>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x1E5FB9C Offset: 0x1E5FB9C
        public Nullable<Vec3> get_Position()
        {
            return this.<Position>k__BackingField;
        }

        // RVA: 0x1E5FBA8 Offset: 0x1E5FBA8
        public void set_Position(Nullable<Vec3> value)
        {
            this.<Position>k__BackingField = value;
            MEM64(this + 0x30) = x2;
            return;
        }

        // RVA: 0x1E5E760 Offset: 0x1E5E760
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
