// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1627
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Scenario_TimeElapsed : TriggerBase
    {
        // ---- Fields ----
        private bool hasSetTime; // 0x28
        private double targetTime; // 0x30
        public float Time; // 0x38

        // ---- Methods ----

        // RVA: 0x20240F4 Offset: 0x20240F4
        public override TriggerType get_Type()
        {
            return 0x64;
        }

        // RVA: 0x20240FC Offset: 0x20240FC
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            if (writer == 0) {
                x0 = this;
                x1 = writer;
                x2 = engine;
                goto L_2024144;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, this.hasSetTime, MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x248); // indirect jump / switch
            L_2024144:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2024148 Offset: 0x2024148
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                x2 = engine;
                goto L_2024198;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), engine, x3, x4, x5, x6, x7);
            this.hasSetTime = (t1 & 1);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            this.targetTime = f0;
            return;
            L_2024198:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202419C Offset: 0x202419C
        protected override bool evaluate(EngineASX engine)
        {
            if (this.hasSetTime == 0) {
                x0 = this;
                x1 = engine;
                goto L_20241C4;
            }
            if (engine == 0) goto L_20241F0;
            if (MEM64(engine + 0x600) <= this.targetTime) goto L_20241E4;
            x0 = 1;
            goto L_20241E8;
            L_20241C4:
            MEM8(x0 + 0x28) = 1;
            if (engine == 0) goto L_20241F0;
            MEM64(x0 + 0x30) = (MEM64(engine + 0x600) + ((int)(MEM32(x0 + 0x38))));
            L_20241E4:
            x0 = 0;
            L_20241E8:
            return x0;
            L_20241F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20241F4 Offset: 0x20241F4
        public void .ctor()
        {
            this.Time = 0x40800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
