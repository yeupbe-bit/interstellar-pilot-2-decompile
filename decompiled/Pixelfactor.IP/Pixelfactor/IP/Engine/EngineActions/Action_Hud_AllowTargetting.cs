// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2062
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Hud_AllowTargetting : EngineAction
    {
        // ---- Fields ----
        public bool Allow; // 0x18

        // ---- Methods ----

        // RVA: 0x2111794 Offset: 0x2111794
        public override ActionType get_Type()
        {
            return 0x1;
        }

        // RVA: 0x21117A0 Offset: 0x21117A0
        public override void Execute()
        {
            if ((*(0x3B0BCF0) & 1) != 0) {
                x19 = this;
                goto L_21117E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot changed Hud.AllowPlayerTargetting as engine.Hud is not assigned" /* string literal */);
            *(0x3B0BCF0) = 1;
            L_21117E4:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            t1 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2111894;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0x480);
                goto L_2111820;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t1 + 0x480);
            L_2111820:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2111860;
            t3 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_2111894;
            }
            if (MEM64(t3 + 0x480) == 0) {
                x0 = t3;
                goto L_2111894;
            }
            MEM8(MEM64(t3 + 0x480) + 0x142) = this.Allow;
            return;
            L_2111860:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Cannot changed Hud.AllowPlayerTargetting as engine.Hud is not assigned" /* string literal */);
                goto L_2111880;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Cannot changed Hud.AllowPlayerTargetting as engine.Hud is not assigned" /* string literal */);
            L_2111880:
            UnityEngine.Debug.LogError(MEM64(x19)); // tail call
            return;
            L_2111894:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2111898 Offset: 0x2111898
        public void .ctor()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
