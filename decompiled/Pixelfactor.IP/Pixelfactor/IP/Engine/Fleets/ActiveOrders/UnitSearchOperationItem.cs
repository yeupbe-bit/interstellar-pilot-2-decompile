// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1875
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public struct UnitSearchOperationItem
    {
        // ---- Fields ----
        private Unit <Unit>k__BackingField; // 0x0

        // ---- Methods ----

        // RVA: 0x2090E78 Offset: 0x2090E78
        public Unit get_Unit()
        {
            return this.<Unit>k__BackingField;
        }

        // RVA: 0x2090E80 Offset: 0x2090E80
        public void set_Unit(Unit value)
        {
            this.<Unit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER(this, value); // tail call
            return;
        }
    }
}
