// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1608
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Dialog_NumTimesStageShown : TriggerBase
    {
        // ---- Fields ----
        public int Count; // 0x28
        public DialogStage DialogStage; // 0x30

        // ---- Methods ----

        // RVA: 0x20226DC Offset: 0x20226DC
        public override TriggerType get_Type()
        {
            return 0xc738;
        }

        // RVA: 0x20226E4 Offset: 0x20226E4
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B4E9) & 1) != 0) {
                x1 = engine;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2022718;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4E9) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2022718:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.DialogStage;
                goto L_202272C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.DialogStage;
            L_202272C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_202275C;
            if (this.DialogStage == 0) {
                x0 = t1;
                goto L_202276C;
            }
            x0 = (MEM32(this.DialogStage + 0x38) > this.Count ? 1 : 0);
            goto L_2022760;
            L_202275C:
            x0 = 0;
            L_2022760:
            return x0;
            L_202276C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2022770 Offset: 0x2022770
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
