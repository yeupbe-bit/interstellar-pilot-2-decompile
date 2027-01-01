// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1628
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Scenario_TimeSinceDialogShown : TriggerBase
    {
        // ---- Fields ----
        public bool IncludePendingRequests; // 0x28
        public float TimeSinceShown; // 0x2C

        // ---- Methods ----

        // RVA: 0x2024204 Offset: 0x2024204
        public override TriggerType get_Type()
        {
            return 0xc8;
        }

        // RVA: 0x202420C Offset: 0x202420C
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B4FD) & 1) != 0) {
                x0 = this;
                x1 = engine;
                x19 = this;
                x20 = engine;
                goto L_202423C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SpeechModel.SpeechRequest>.get_Count()));
            *(0x3B0B4FD) = 1;
            L_202423C:
            if (engine == 0) goto L_20242D4;
            if (MEM64(engine + 0x480) == 0) goto L_20242D4;
            if (MEM64(MEM64(engine + 0x480) + 0x258) == 0) goto L_20242D4;
            t1 = Pixelfactor.IP.Engine.SpeechModel.get_IsShowingSpeech(MEM64(MEM64(engine + 0x480) + 0x258));
            if ((t1 & 1) != 0) goto L_2024294;
            if (MEM64(engine + 0x480) == 0) {
                x0 = t1;
                goto L_20242D4;
            }
            if (MEM64(MEM64(engine + 0x480) + 0x258) == 0) {
                x0 = t1;
                goto L_20242D4;
            }
            if (MEM32(MEM64(MEM64(engine + 0x480) + 0x258) + 0x68) < 1) goto L_2024294;
            if (this.IncludePendingRequests == 0) goto L_20242A4;
            if (MEM64(MEM64(MEM64(engine + 0x480) + 0x258) + 0x88) == 0) {
                x0 = t1;
                goto L_20242D4;
            }
            if (MEM32(MEM64(MEM64(MEM64(engine + 0x480) + 0x258) + 0x88) + 0x18) == 0) goto L_20242A4;
            L_2024294:
            x0 = 0;
            L_2024298:
            return x0;
            L_20242A4:
            t2 = UnityEngine.Time.get_time();
            if (MEM64(engine + 0x480) == 0) goto L_20242D4;
            if (MEM64(MEM64(engine + 0x480) + 0x258) == 0) goto L_20242D4;
            x0 = ((t2 - MEM32(MEM64(MEM64(engine + 0x480) + 0x258) + 0x98)) > this.TimeSinceShown ? 1 : 0);
            goto L_2024298;
            L_20242D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20242D8 Offset: 0x20242D8
        public void .ctor()
        {
            this.IncludePendingRequests = 1;
            this.TimeSinceShown = 0x3f000000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
