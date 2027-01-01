// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2081
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_TriggerGroup_Activate : EngineAction
    {
        // ---- Fields ----
        public bool Active; // 0x18
        public TriggerGroup Target; // 0x20

        // ---- Methods ----

        // RVA: 0x2113714 Offset: 0x2113714
        public override ActionType get_Type()
        {
            return 0x1;
        }

        // RVA: 0x2113720 Offset: 0x2113720
        public override void Execute()
        {
            if ((*(0x3B0BD05) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_211376C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: No target is defined" /* string literal */);
            *(0x3B0BD05) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_211376C:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Target;
                goto L_211378C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Target;
            L_211378C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21137C8;
            if (this.Target == 0) {
                x0 = this.Target;
                goto L_2113818;
            }
            t2 = UnityEngine.Component.get_gameObject(this.Target);
            if (t2 == 0) {
                x0 = t2;
                goto L_2113818;
            }
            UnityEngine.GameObject.SetActive(t2, 1); // tail call
            return;
            L_21137C8:
            t3 = System.String.Format("{0}: No target is defined" /* string literal */, this);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t3;
                goto L_2113800;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t3;
            L_2113800:
            UnityEngine.Debug.LogError(x20, this); // tail call
            return;
            L_2113818:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211381C Offset: 0x211381C
        public void .ctor()
        {
            this.Active = 1;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
