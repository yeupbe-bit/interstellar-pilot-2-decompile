// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2064
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Hud_ClearSpeech : EngineAction
    {
        // ---- Methods ----

        // RVA: 0x21119AC Offset: 0x21119AC
        public override ActionType get_Type()
        {
            return 0x1;
        }

        // RVA: 0x21119B8 Offset: 0x21119B8
        public override void Execute()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            t1 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21119F4;
            }
            if (MEM64(t1 + 0x480) == 0) {
                x0 = t1;
                goto L_21119F4;
            }
            if (MEM64(MEM64(t1 + 0x480) + 0x258) == 0) {
                x0 = MEM64(MEM64(t1 + 0x480) + 0x258);
                goto L_21119F4;
            }
            Pixelfactor.IP.Engine.SpeechModel.ClearRequests(MEM64(MEM64(t1 + 0x480) + 0x258)); // tail call
            return;
            L_21119F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21119F8 Offset: 0x21119F8
        public void .ctor()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
