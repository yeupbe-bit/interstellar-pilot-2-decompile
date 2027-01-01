// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9883
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelFactionOpinionDataItem
    {
        // ---- Fields ----
        private ModelFaction <OtherFaction>k__BackingField; // 0x10
        private float <Opinion>k__BackingField; // 0x18
        private double <CreatedTime>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1E5A844 Offset: 0x1E5A844
        public ModelFaction get_OtherFaction()
        {
            return this.<OtherFaction>k__BackingField;
        }

        // RVA: 0x1E5A84C Offset: 0x1E5A84C
        public void set_OtherFaction(ModelFaction value)
        {
            this.<OtherFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5A854 Offset: 0x1E5A854
        public float get_Opinion()
        {
            return this;
        }

        // RVA: 0x1E5A85C Offset: 0x1E5A85C
        public void set_Opinion(float value)
        {
            this.<Opinion>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A864 Offset: 0x1E5A864
        public double get_CreatedTime()
        {
            return this;
        }

        // RVA: 0x1E5A86C Offset: 0x1E5A86C
        public void set_CreatedTime(double value)
        {
            this.<CreatedTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A874 Offset: 0x1E5A874
        public void .ctor()
        {
            this.<CreatedTime>k__BackingField = -0x4010000000000000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
