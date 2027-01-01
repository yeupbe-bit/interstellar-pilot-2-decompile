// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1866
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public struct MineSearchOperationItem
    {
        // ---- Fields ----
        private Unit <Unit>k__BackingField; // 0x0

        // ---- Methods ----

        // RVA: 0x208EDF0 Offset: 0x208EDF0
        public Unit get_Unit()
        {
            return this.<Unit>k__BackingField;
        }

        // RVA: 0x208EDF8 Offset: 0x208EDF8
        public void set_Unit(Unit value)
        {
            this.<Unit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER(this, value); // tail call
            return;
        }
    }
}
