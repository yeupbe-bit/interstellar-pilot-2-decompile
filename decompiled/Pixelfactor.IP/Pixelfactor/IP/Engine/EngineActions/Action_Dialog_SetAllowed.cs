// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2049
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Dialog_SetAllowed : EngineAction
    {
        // ---- Fields ----
        public bool Allowed; // 0x18
        public DialogBase Dialog; // 0x20

        // ---- Methods ----

        // RVA: 0x210FCF8 Offset: 0x210FCF8
        public override ActionType get_Type()
        {
            return 0xc3b4;
        }

        // RVA: 0x210FD00 Offset: 0x210FD00
        public override void Execute()
        {
            if ((*(0x3B0BCE0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_210FD34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCE0) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_210FD34:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Dialog;
                goto L_210FD54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Dialog;
            L_210FD54:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_210FD78;
            if (this.Dialog == 0) {
                x0 = t1;
                goto L_210FD84;
            }
            MEM8(this.Dialog + 0x18) = this.Allowed;
            L_210FD78:
            return;
            L_210FD84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210FD88 Offset: 0x210FD88
        public void .ctor()
        {
            this.Allowed = 1;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
