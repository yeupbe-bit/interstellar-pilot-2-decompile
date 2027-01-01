// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9958
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Scenario_TimeSinceDialogShown : ModelTrigger
    {
        // ---- Fields ----
        private bool <IncludePendingRequests>k__BackingField; // 0x11
        private float <TimeSinceShown>k__BackingField; // 0x14

        // ---- Methods ----

        // RVA: 0x1E5D4E0 Offset: 0x1E5D4E0
        public override TriggerType get_Type()
        {
            return 0xc8;
        }

        // RVA: 0x1E5D4E8 Offset: 0x1E5D4E8
        public bool get_IncludePendingRequests()
        {
            return this.<IncludePendingRequests>k__BackingField;
        }

        // RVA: 0x1E5D4F0 Offset: 0x1E5D4F0
        public void set_IncludePendingRequests(bool value)
        {
            this.<IncludePendingRequests>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5D4FC Offset: 0x1E5D4FC
        public float get_TimeSinceShown()
        {
            return this;
        }

        // RVA: 0x1E5D504 Offset: 0x1E5D504
        public void set_TimeSinceShown(float value)
        {
            this.<TimeSinceShown>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5D50C Offset: 0x1E5D50C
        public void .ctor()
        {
            this.<IncludePendingRequests>k__BackingField = 1;
            this.<TimeSinceShown>k__BackingField = 0x3f000000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
