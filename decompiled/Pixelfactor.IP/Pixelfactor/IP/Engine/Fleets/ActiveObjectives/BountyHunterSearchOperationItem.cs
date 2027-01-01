// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveObjectives
// TypeDefIndex: 1848
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveObjectives
{
    public struct BountyHunterSearchOperationItem
    {
        // ---- Fields ----
        private Faction <Faction>k__BackingField; // 0x0

        // ---- Methods ----

        // RVA: 0x2086D98 Offset: 0x2086D98
        public Faction get_Faction()
        {
            return this.<Faction>k__BackingField;
        }

        // RVA: 0x2086DA0 Offset: 0x2086DA0
        public void set_Faction(Faction value)
        {
            this.<Faction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER(this, value); // tail call
            return;
        }
    }
}
