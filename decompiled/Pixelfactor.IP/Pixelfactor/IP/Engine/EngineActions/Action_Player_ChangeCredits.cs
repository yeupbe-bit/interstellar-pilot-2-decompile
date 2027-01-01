// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2074
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Player_ChangeCredits : EngineAction
    {
        // ---- Fields ----
        public int Quantity; // 0x18

        // ---- Methods ----

        // RVA: 0x2112B78 Offset: 0x2112B78
        public override ActionType get_Type()
        {
            return 0x2710;
        }

        // RVA: 0x2112B80 Offset: 0x2112B80
        public override void Execute()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            t1 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2112BC0;
            }
            Pixelfactor.IP.Engine.EngineASX.AddCreditsToPlayerFactionWithMsg(t1, this.Quantity, 0, 0, 0, 0); // tail call
            return;
            L_2112BC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2112BC4 Offset: 0x2112BC4
        public void .ctor()
        {
            this.Quantity = 0x3e8;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
