// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1609
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Dialog_OptionConfirmed : TriggerBase
    {
        // ---- Fields ----
        private int lastTimesEntered; // 0x28
        public DialogOption Option; // 0x30

        // ---- Methods ----

        // RVA: 0x2022778 Offset: 0x2022778
        public override TriggerType get_Type()
        {
            return 0xcb20;
        }

        // RVA: 0x2022780 Offset: 0x2022780
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B4EA) & 1) != 0) {
                x1 = engine;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20227B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4EA) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20227B4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Option;
                goto L_20227C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Option;
            L_20227C8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2022800;
            if (this.Option == 0) {
                x0 = t1;
                goto L_2022810;
            }
            if (MEM32(this.Option + 0x38) <= this.lastTimesEntered) goto L_2022800;
            this.lastTimesEntered = MEM32(this.Option + 0x38);
            x0 = 1;
            goto L_2022804;
            L_2022800:
            x0 = 0;
            L_2022804:
            return x0;
            L_2022810:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2022814 Offset: 0x2022814
        protected override void OnInit()
        {
            if ((*(0x3B0B4EB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2022848;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4EB) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2022848:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Option;
                goto L_202285C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Option;
            L_202285C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2022880;
            if (this.Option == 0) {
                x0 = t1;
                goto L_202288C;
            }
            this.lastTimesEntered = MEM32(this.Option + 0x38);
            L_2022880:
            return;
            L_202288C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2022890 Offset: 0x2022890
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
