// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2078
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Player_NewMessageSimple : EngineAction
    {
        // ---- Fields ----
        public bool Notifications; // 0x18
        public string From; // 0x20
        public string Message; // 0x28
        public string Subject; // 0x30
        public string To; // 0x38

        // ---- Methods ----

        // RVA: 0x2113424 Offset: 0x2113424
        public override ActionType get_Type()
        {
            return 0x28a1;
        }

        // RVA: 0x211342C Offset: 0x211342C
        public override void Execute()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            t1 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2113470;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = MEM64(t1 + 0x4B0);
                goto L_2113470;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(MEM64(t1 + 0x4B0), this.From, this.To, this.Subject, this.Message, this.Notifications, 0); // tail call
            return;
            L_2113470:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2113474 Offset: 0x2113474
        public void .ctor()
        {
            if ((*(0x3B0BD02) & 1) != 0) {
                x19 = this;
                x20 = &slot("#player#" /* string literal */);
                goto L_21134A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT("#player#" /* string literal */);
            *(0x3B0BD02) = 1;
            x20 = &slot("#player#" /* string literal */);
            L_21134A8:
            this.Notifications = 1;
            this.To = MEM64(x20);
            IL2CPP_WRITE_BARRIER((this + 0x38), MEM64(x20));
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
