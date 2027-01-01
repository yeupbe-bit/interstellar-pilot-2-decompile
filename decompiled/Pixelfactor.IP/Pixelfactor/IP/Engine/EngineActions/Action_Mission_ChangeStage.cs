// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2071
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Mission_ChangeStage : EngineAction
    {
        // ---- Fields ----
        public Mission Mission; // 0x18
        public MissionStage Stage; // 0x20

        // ---- Methods ----

        // RVA: 0x21129D4 Offset: 0x21129D4
        public override ActionType get_Type()
        {
            return 0x1;
        }

        // RVA: 0x21129E0 Offset: 0x21129E0
        public override void Execute()
        {
            if ((*(0x3B0BCFB) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2112A14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCFB) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2112A14:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Mission;
                goto L_2112A34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Mission;
            L_2112A34:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2112A8C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Stage;
                goto L_2112A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Stage;
            L_2112A5C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2112A8C;
            if (this.Mission == 0) {
                x0 = this.Mission;
                goto L_2112A98;
            }
            Pixelfactor.IP.Engine.Mission.ChangeStage(this.Mission, this.Stage); // tail call
            return;
            L_2112A8C:
            return;
            L_2112A98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2112A9C Offset: 0x2112A9C
        public void .ctor()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
