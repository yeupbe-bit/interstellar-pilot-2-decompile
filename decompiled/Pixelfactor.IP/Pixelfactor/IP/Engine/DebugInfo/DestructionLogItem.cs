// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.DebugInfo
// TypeDefIndex: 2111
// ============================================================================
namespace Pixelfactor.IP.Engine.DebugInfo
{
    public struct DestructionLogItem
    {
        // ---- Fields ----
        private int <UnitId>k__BackingField; // 0x0
        private UnitClass <UnitClass>k__BackingField; // 0x8
        private Sector <Sector>k__BackingField; // 0x10
        private Faction <Faction>k__BackingField; // 0x18
        private string <FactionName>k__BackingField; // 0x20
        private Faction <AttackerFaction>k__BackingField; // 0x28
        private string <AttackerFactionName>k__BackingField; // 0x30
        private double <Timestamp>k__BackingField; // 0x38

        // ---- Methods ----

        // RVA: 0x2118704 Offset: 0x2118704
        public int get_UnitId()
        {
            return this.<UnitId>k__BackingField;
        }

        // RVA: 0x211870C Offset: 0x211870C
        public void set_UnitId(int value)
        {
            this.<UnitId>k__BackingField = value;
            return;
        }

        // RVA: 0x2118714 Offset: 0x2118714
        public UnitClass get_UnitClass()
        {
            return this.<UnitClass>k__BackingField;
        }

        // RVA: 0x211871C Offset: 0x211871C
        public void set_UnitClass(UnitClass value)
        {
            this.<UnitClass>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x8), value); // tail call
            return;
        }

        // RVA: 0x2118724 Offset: 0x2118724
        public Sector get_Sector()
        {
            return this.<Sector>k__BackingField;
        }

        // RVA: 0x211872C Offset: 0x211872C
        public void set_Sector(Sector value)
        {
            this.<Sector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x2118734 Offset: 0x2118734
        public Faction get_Faction()
        {
            return this.<Faction>k__BackingField;
        }

        // RVA: 0x211873C Offset: 0x211873C
        public void set_Faction(Faction value)
        {
            this.<Faction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x2118744 Offset: 0x2118744
        public string get_FactionName()
        {
            return this.<FactionName>k__BackingField;
        }

        // RVA: 0x211874C Offset: 0x211874C
        public void set_FactionName(string value)
        {
            this.<FactionName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x2118754 Offset: 0x2118754
        public Faction get_AttackerFaction()
        {
            return this.<AttackerFaction>k__BackingField;
        }

        // RVA: 0x211875C Offset: 0x211875C
        public void set_AttackerFaction(Faction value)
        {
            this.<AttackerFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x2118764 Offset: 0x2118764
        public string get_AttackerFactionName()
        {
            return this.<AttackerFactionName>k__BackingField;
        }

        // RVA: 0x211876C Offset: 0x211876C
        public void set_AttackerFactionName(string value)
        {
            this.<AttackerFactionName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x2118774 Offset: 0x2118774
        public double get_Timestamp()
        {
            return this;
        }

        // RVA: 0x211877C Offset: 0x211877C
        public void set_Timestamp(double value)
        {
            this.<Timestamp>k__BackingField = f0;
            return;
        }
    }
}
