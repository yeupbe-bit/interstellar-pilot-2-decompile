// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldObjectTemplates
// TypeDefIndex: 1684
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldObjectTemplates
{
    public struct WorldObjectTemplateInitializerResult
    {
        // ---- Fields ----
        private Faction[] <Factions>k__BackingField; // 0x0

        // ---- Methods ----

        // RVA: 0x2026CF0 Offset: 0x2026CF0
        public Faction[] get_Factions()
        {
            return this.<Factions>k__BackingField;
        }

        // RVA: 0x2026CF8 Offset: 0x2026CF8
        public void set_Factions(Faction[] value)
        {
            this.<Factions>k__BackingField = value;
            IL2CPP_WRITE_BARRIER(this, value); // tail call
            return;
        }
    }
}
