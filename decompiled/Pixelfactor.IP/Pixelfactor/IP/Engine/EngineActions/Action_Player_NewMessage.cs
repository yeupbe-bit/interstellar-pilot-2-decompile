// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2077
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Player_NewMessage : EngineAction
    {
        // ---- Fields ----
        public float Delay; // 0x18
        public PlayerActiveMessage Message; // 0x20
        public bool Notifications; // 0x28
        public bool Important; // 0x29

        // ---- Methods ----

        // RVA: 0x211334C Offset: 0x211334C
        public override ActionType get_Type()
        {
            return 0x28a0;
        }

        // RVA: 0x2113354 Offset: 0x2113354
        public override void Execute()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (this.Message == 0) goto L_21133D4;
            t1 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2113408;
            }
            if (this.Message == 0) {
                x0 = t1;
                goto L_2113408;
            }
            t2 = Pixelfactor.IP.Engine.PlayerActiveMessage.Clone(this.Message);
            if (this.Delay <= 0) {
                x0 = t2;
                x1 = t2;
                x19 = this;
                x20 = MEM64(t1 + 0x4B0);
                goto L_21133E4;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = t2;
                x1 = t2;
                goto L_2113408;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessageDelayed(MEM64(t1 + 0x4B0), t2, this.Notifications, this.Important, 0); // tail call
            return;
            L_21133D4:
            return;
            L_21133E4:
            if (x20 == 0) goto L_2113408;
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(x20, x1, this.Notifications, this.Important); // tail call
            return;
            L_2113408:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211340C Offset: 0x211340C
        public void .ctor()
        {
            this.Delay = 0x40000000;
            this.Notifications = 0x101;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
