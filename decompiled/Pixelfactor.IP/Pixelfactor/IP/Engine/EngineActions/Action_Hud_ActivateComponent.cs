// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2059
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Hud_ActivateComponent : EngineAction
    {
        // ---- Fields ----
        public HudComponent ComponentType; // 0x18
        public bool ShowComponent; // 0x1C

        // ---- Methods ----

        // RVA: 0x211129C Offset: 0x211129C
        public override ActionType get_Type()
        {
            return 0x1;
        }

        // RVA: 0x21112A8 Offset: 0x21112A8
        public override void Execute()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            t1 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21112E4;
            }
            if (MEM64(t1 + 0x480) == 0) {
                x0 = MEM64(t1 + 0x480);
                goto L_21112E4;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.SetHudComponentVisible(MEM64(t1 + 0x480), this.ComponentType, this.ShowComponent); // tail call
            return;
            L_21112E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21112E8 Offset: 0x21112E8
        public void .ctor()
        {
            this.ComponentType = 1;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
