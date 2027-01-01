// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2072
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Mission_CompleteObjective : EngineAction
    {
        // ---- Fields ----
        public MissionObjective Objective; // 0x18
        public bool Success; // 0x20

        // ---- Methods ----

        // RVA: 0x2112AA4 Offset: 0x2112AA4
        public override ActionType get_Type()
        {
            return 0x1;
        }

        // RVA: 0x2112AB0 Offset: 0x2112AB0
        public override void Execute()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (this.Objective == 0) {
                x0 = this.Objective;
                goto L_2112AD8;
            }
            Pixelfactor.IP.Engine.MissionObjectives.MissionObjective.Complete(this.Objective, this.Success); // tail call
            return;
            L_2112AD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2112ADC Offset: 0x2112ADC
        public void .ctor()
        {
            this.Success = 1;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
