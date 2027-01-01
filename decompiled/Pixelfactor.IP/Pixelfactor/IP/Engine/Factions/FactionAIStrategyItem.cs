// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1951
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public struct FactionAIStrategyItem : IWeighted
    {
        // ---- Fields ----
        private FactionStrategy <Strategy>k__BackingField; // 0x0
        private float <Weight>k__BackingField; // 0x4
        private bool <CanAssignToFleet>k__BackingField; // 0x8

        // ---- Methods ----

        // RVA: 0x20EC39C Offset: 0x20EC39C
        public FactionStrategy get_Strategy()
        {
            return this.<Strategy>k__BackingField;
        }

        // RVA: 0x20EC3A4 Offset: 0x20EC3A4
        public void set_Strategy(FactionStrategy value)
        {
            this.<Strategy>k__BackingField = value;
            return;
        }

        // RVA: 0x20EC3AC Offset: 0x20EC3AC
        public float get_Weight()
        {
            return this;
        }

        // RVA: 0x20EC3B4 Offset: 0x20EC3B4
        public void set_Weight(float value)
        {
            this.<Weight>k__BackingField = f0;
            return;
        }

        // RVA: 0x20EC3BC Offset: 0x20EC3BC
        public bool get_CanAssignToFleet()
        {
            return this.<CanAssignToFleet>k__BackingField;
        }

        // RVA: 0x20EC3C4 Offset: 0x20EC3C4
        public void set_CanAssignToFleet(bool value)
        {
            this.<CanAssignToFleet>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x20EC3D0 Offset: 0x20EC3D0
        public void .ctor(FactionStrategy strategy, float weight, bool canAssignToFleet)
        {
            MEM8(this + 0xB) = 0;
            MEM16(this + 0x9) = 0;
            this.<Strategy>k__BackingField = strategy;
            this.<Weight>k__BackingField = f0;
            this.<CanAssignToFleet>k__BackingField = (weight & 1);
            return;
        }
    }
}
