// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 2019
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class MercenaryHireInfo
    {
        // ---- Fields ----
        private Faction <HiringFaction>k__BackingField; // 0x10
        private double <HireTimeExpiry>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x2107D00 Offset: 0x2107D00
        public Faction get_HiringFaction()
        {
            return this.<HiringFaction>k__BackingField;
        }

        // RVA: 0x2107D08 Offset: 0x2107D08
        public void set_HiringFaction(Faction value)
        {
            this.<HiringFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x2107D10 Offset: 0x2107D10
        public double get_HireTimeExpiry()
        {
            return this;
        }

        // RVA: 0x2107D18 Offset: 0x2107D18
        public void set_HireTimeExpiry(double value)
        {
            this.<HireTimeExpiry>k__BackingField = f0;
            return;
        }

        // RVA: 0x2107D20 Offset: 0x2107D20
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
