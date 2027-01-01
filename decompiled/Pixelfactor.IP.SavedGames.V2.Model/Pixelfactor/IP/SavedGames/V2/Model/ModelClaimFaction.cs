// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9856
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelClaimFaction
    {
        // ---- Fields ----
        private float <Progress>k__BackingField; // 0x10
        private float <ClaimRateMultiplier>k__BackingField; // 0x14
        private ModelFaction <Faction>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E50CA4 Offset: 0x1E50CA4
        public float get_Progress()
        {
            return this;
        }

        // RVA: 0x1E50CAC Offset: 0x1E50CAC
        public void set_Progress(float value)
        {
            this.<Progress>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E50CB4 Offset: 0x1E50CB4
        public float get_ClaimRateMultiplier()
        {
            return this;
        }

        // RVA: 0x1E50CBC Offset: 0x1E50CBC
        public void set_ClaimRateMultiplier(float value)
        {
            this.<ClaimRateMultiplier>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E50CC4 Offset: 0x1E50CC4
        public ModelFaction get_Faction()
        {
            return this.<Faction>k__BackingField;
        }

        // RVA: 0x1E50CCC Offset: 0x1E50CCC
        public void set_Faction(ModelFaction value)
        {
            this.<Faction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E50CD4 Offset: 0x1E50CD4
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
