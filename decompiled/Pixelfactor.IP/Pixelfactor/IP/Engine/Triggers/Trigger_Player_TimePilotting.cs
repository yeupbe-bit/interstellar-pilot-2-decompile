// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1625
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Player_TimePilotting : TriggerBase
    {
        // ---- Fields ----
        private bool hasSetTime; // 0x28
        private float targetTime; // 0x2C
        public float Time; // 0x30

        // ---- Methods ----

        // RVA: 0x2023FC0 Offset: 0x2023FC0
        public override TriggerType get_Type()
        {
            return 0x3a98;
        }

        // RVA: 0x2023FC8 Offset: 0x2023FC8
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            if (writer == 0) {
                x0 = this;
                x1 = writer;
                x2 = engine;
                goto L_2024010;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, this.hasSetTime, MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x2B8); // indirect jump / switch
            L_2024010:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2024014 Offset: 0x2024014
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                x2 = engine;
                goto L_2024064;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), engine, x3, x4, x5, x6, x7);
            this.hasSetTime = (t1 & 1);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            this.targetTime = f0;
            return;
            L_2024064:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2024068 Offset: 0x2024068
        protected override bool evaluate(EngineASX engine)
        {
            if (this.hasSetTime == 0) {
                x0 = this;
                x1 = engine;
                goto L_2024090;
            }
            if (engine == 0) goto L_20240B8;
            if (MEM32(engine + 0x448) <= this.targetTime) goto L_20240AC;
            x0 = 1;
            goto L_20240B0;
            L_2024090:
            MEM8(x0 + 0x28) = 1;
            if (engine == 0) goto L_20240B8;
            MEM32(x0 + 0x2C) = (MEM32(engine + 0x448) + MEM32(x0 + 0x30));
            L_20240AC:
            x0 = 0;
            L_20240B0:
            return x0;
            L_20240B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20240BC Offset: 0x20240BC
        public void .ctor()
        {
            this.Time = 0x40800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
