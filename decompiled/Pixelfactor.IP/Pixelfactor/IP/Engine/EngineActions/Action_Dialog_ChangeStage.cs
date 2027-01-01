// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2048
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Dialog_ChangeStage : EngineAction
    {
        // ---- Fields ----
        public DialogStage Stage; // 0x18
        public Person TargetPerson; // 0x20

        // ---- Methods ----

        // RVA: 0x210FC00 Offset: 0x210FC00
        public override ActionType get_Type()
        {
            return 0xc350;
        }

        // RVA: 0x210FC08 Offset: 0x210FC08
        public override void Execute()
        {
            if ((*(0x3B0BCDF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_210FC3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCDF) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_210FC3C:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Stage;
                goto L_210FC5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Stage;
            L_210FC5C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_210FCE0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.TargetPerson;
                goto L_210FC84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.TargetPerson;
            L_210FC84:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_210FCB4;
            if (this.Stage == 0) {
                x0 = t2;
                goto L_210FCEC;
            }
            if (MEM64(this.Stage + 0x20) == 0) {
                x0 = MEM64(this.Stage + 0x20);
                goto L_210FCEC;
            }
            MEM64(MEM64(this.Stage + 0x20) + 0x30) = this.TargetPerson;
            IL2CPP_WRITE_BARRIER((MEM64(this.Stage + 0x20) + 0x30), this.TargetPerson);
            L_210FCB4:
            t3 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_210FCEC;
            }
            if (MEM64(t3 + 0x428) == 0) {
                x0 = MEM64(t3 + 0x428);
                goto L_210FCEC;
            }
            Pixelfactor.IP.Engine.DialogController.ChangeStage(MEM64(t3 + 0x428), this.Stage); // tail call
            return;
            L_210FCE0:
            return;
            L_210FCEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210FCF0 Offset: 0x210FCF0
        public void .ctor()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
