// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2063
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Hud_AllowThrottle : EngineAction
    {
        // ---- Fields ----
        public bool Allow; // 0x18

        // ---- Methods ----

        // RVA: 0x21118A0 Offset: 0x21118A0
        public override ActionType get_Type()
        {
            return 0x1;
        }

        // RVA: 0x21118AC Offset: 0x21118AC
        public override void Execute()
        {
            if ((*(0x3B0BCF1) & 1) != 0) {
                x19 = this;
                goto L_21118F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot changed Hud.AllowPlayerThrottle as engine.Hud is not assigned" /* string literal */);
            *(0x3B0BCF1) = 1;
            L_21118F0:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            t1 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21119A0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0x480);
                goto L_211192C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t1 + 0x480);
            L_211192C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_211196C;
            t3 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_21119A0;
            }
            if (MEM64(t3 + 0x480) == 0) {
                x0 = t3;
                goto L_21119A0;
            }
            MEM8(MEM64(t3 + 0x480) + 0x143) = this.Allow;
            return;
            L_211196C:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Cannot changed Hud.AllowPlayerThrottle as engine.Hud is not assigned" /* string literal */);
                goto L_211198C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Cannot changed Hud.AllowPlayerThrottle as engine.Hud is not assigned" /* string literal */);
            L_211198C:
            UnityEngine.Debug.LogError(MEM64(x19)); // tail call
            return;
            L_21119A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21119A4 Offset: 0x21119A4
        public void .ctor()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
