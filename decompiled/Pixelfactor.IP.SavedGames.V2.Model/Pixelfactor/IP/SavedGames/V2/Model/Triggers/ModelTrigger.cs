// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9934
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger
    {
        // ---- Fields ----
        private bool <Invert>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x1E5D020 Offset: 0x1E5D020
        public bool get_Invert()
        {
            return this.<Invert>k__BackingField;
        }

        // RVA: 0x1E5D028 Offset: 0x1E5D028
        public void set_Invert(bool value)
        {
            this.<Invert>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5D034 Offset: 0x1E5D034
        public virtual TriggerType get_Type()
        {
            return -1;
        }

        // RVA: 0x1E5D03C Offset: 0x1E5D03C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
