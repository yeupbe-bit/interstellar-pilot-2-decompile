// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Factions
// TypeDefIndex: 10061
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Factions
{
    public class ModelFactionMercenaryHireInfo
    {
        // ---- Fields ----
        private ModelFaction <HiringFaction>k__BackingField; // 0x10
        private double <HireTimeExpiry>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E5FE5C Offset: 0x1E5FE5C
        public ModelFaction get_HiringFaction()
        {
            return this.<HiringFaction>k__BackingField;
        }

        // RVA: 0x1E5FE64 Offset: 0x1E5FE64
        public void set_HiringFaction(ModelFaction value)
        {
            this.<HiringFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5FE6C Offset: 0x1E5FE6C
        public double get_HireTimeExpiry()
        {
            return this;
        }

        // RVA: 0x1E5FE74 Offset: 0x1E5FE74
        public void set_HireTimeExpiry(double value)
        {
            this.<HireTimeExpiry>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5FE7C Offset: 0x1E5FE7C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
