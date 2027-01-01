// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9884
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelFactionRecentDamageItem
    {
        // ---- Fields ----
        private ModelFaction <OtherFaction>k__BackingField; // 0x10
        private float <RecentDamageReceived>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E5A884 Offset: 0x1E5A884
        public ModelFaction get_OtherFaction()
        {
            return this.<OtherFaction>k__BackingField;
        }

        // RVA: 0x1E5A88C Offset: 0x1E5A88C
        public void set_OtherFaction(ModelFaction value)
        {
            this.<OtherFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5A894 Offset: 0x1E5A894
        public float get_RecentDamageReceived()
        {
            return this;
        }

        // RVA: 0x1E5A89C Offset: 0x1E5A89C
        public void set_RecentDamageReceived(float value)
        {
            this.<RecentDamageReceived>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A8A4 Offset: 0x1E5A8A4
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
