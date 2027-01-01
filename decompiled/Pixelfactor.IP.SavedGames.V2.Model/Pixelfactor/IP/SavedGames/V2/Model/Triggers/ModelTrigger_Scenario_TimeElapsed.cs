// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9957
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Scenario_TimeElapsed : ModelTrigger
    {
        // ---- Fields ----
        private float <Time>k__BackingField; // 0x14

        // ---- Methods ----

        // RVA: 0x1E5D4B8 Offset: 0x1E5D4B8
        public override TriggerType get_Type()
        {
            return 0x64;
        }

        // RVA: 0x1E5D4C0 Offset: 0x1E5D4C0
        public float get_Time()
        {
            return this;
        }

        // RVA: 0x1E5D4C8 Offset: 0x1E5D4C8
        public void set_Time(float value)
        {
            this.<Time>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5D4D0 Offset: 0x1E5D4D0
        public void .ctor()
        {
            this.<Time>k__BackingField = 0x40800000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
