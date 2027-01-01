// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1610
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Dialog_StageFinished : TriggerBase
    {
        // ---- Fields ----
        public DialogStage DialogStage; // 0x28
        private bool hasFinished; // 0x30

        // ---- Methods ----

        // RVA: 0x2022898 Offset: 0x2022898
        public override TriggerType get_Type()
        {
            return 0xcf08;
        }

        // RVA: 0x20228A0 Offset: 0x20228A0
        protected override bool evaluate(EngineASX engine)
        {
            return this.hasFinished;
        }

        // RVA: 0x20228A8 Offset: 0x20228A8
        private void DialogStage_FinishedShowing(DialogStage sender)
        {
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_20228E8;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(t1);
            if ((t2 & 1) == 0) goto L_20228E0;
            this.hasFinished = 1;
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_20228E8;
            }
            Pixelfactor.IP.Engine.Triggers.TriggerGroup.Evaluate(MEM64(this + 0x20)); // tail call
            return;
            L_20228E0:
            return;
            L_20228E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20228EC Offset: 0x20228EC
        private void OnEnable()
        {
            if ((*(0x3B0B4EC) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2022938;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.DialogStage.FinishedShowingHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Triggers.Trigger_Dialog_StageFinished.DialogStage_FinishedShowing()));
            *(0x3B0B4EC) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2022938:
            this.hasFinished = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.DialogStage;
                goto L_2022950;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.DialogStage;
            L_2022950:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20229B4;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Comms.DialogStage.FinishedShowingHandler));
            if (x0 == 0) goto L_20229C0;
            Pixelfactor.IP.Engine.Comms.DialogStage.FinishedShowingHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Triggers.Trigger_Dialog_StageFinished.DialogStage_FinishedShowing()));
            if (this.DialogStage == 0) goto L_20229C0;
            Pixelfactor.IP.Engine.Comms.DialogStage.add_FinishedShowing(this.DialogStage, x0); // tail call
            return;
            L_20229B4:
            return;
            L_20229C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20229C4 Offset: 0x20229C4
        private void OnDisable()
        {
            if ((*(0x3B0B4ED) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2022A10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.DialogStage.FinishedShowingHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Triggers.Trigger_Dialog_StageFinished.DialogStage_FinishedShowing()));
            *(0x3B0B4ED) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2022A10:
            this.hasFinished = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.DialogStage;
                goto L_2022A28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.DialogStage;
            L_2022A28:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2022A8C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Comms.DialogStage.FinishedShowingHandler));
            if (x0 == 0) goto L_2022A98;
            Pixelfactor.IP.Engine.Comms.DialogStage.FinishedShowingHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Triggers.Trigger_Dialog_StageFinished.DialogStage_FinishedShowing()));
            if (this.DialogStage == 0) goto L_2022A98;
            Pixelfactor.IP.Engine.Comms.DialogStage.remove_FinishedShowing(this.DialogStage, x0); // tail call
            return;
            L_2022A8C:
            return;
            L_2022A98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2022A9C Offset: 0x2022A9C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
