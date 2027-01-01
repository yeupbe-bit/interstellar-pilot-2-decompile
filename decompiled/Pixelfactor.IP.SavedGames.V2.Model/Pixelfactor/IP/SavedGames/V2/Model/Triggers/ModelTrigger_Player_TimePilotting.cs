// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9955
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Player_TimePilotting : ModelTrigger
    {
        // ---- Fields ----
        private float <Time>k__BackingField; // 0x14

        // ---- Methods ----

        // RVA: 0x1E5D480 Offset: 0x1E5D480
        public override TriggerType get_Type()
        {
            return 0x3a98;
        }

        // RVA: 0x1E5D488 Offset: 0x1E5D488
        public float get_Time()
        {
            return this;
        }

        // RVA: 0x1E5D490 Offset: 0x1E5D490
        public void set_Time(float value)
        {
            this.<Time>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5D498 Offset: 0x1E5D498
        public void .ctor()
        {
            this.<Time>k__BackingField = 0x40800000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
