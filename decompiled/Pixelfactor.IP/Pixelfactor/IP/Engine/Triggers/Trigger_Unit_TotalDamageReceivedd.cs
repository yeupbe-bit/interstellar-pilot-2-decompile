// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1633
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Unit_TotalDamageReceivedd : TriggerBase
    {
        // ---- Fields ----
        public float Damage; // 0x28
        public ComparisonOp Operator; // 0x2C
        public Unit Unit; // 0x30

        // ---- Methods ----

        // RVA: 0x2024CEC Offset: 0x2024CEC
        public override TriggerType get_Type()
        {
            return 0x7918;
        }

        // RVA: 0x2024CF4 Offset: 0x2024CF4
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            if ((*(0x3B0B508) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = engine;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2024D30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B508) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2024D30:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_2024D44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Unit;
            L_2024D44:
            t1 = UnityEngine.Object.op_Implicit(x20);
            if (writer == 0) {
                x0 = t1;
                goto L_2024D74;
            }
            goto MEM64(MEM64(writer) + 0x1D8); // indirect jump / switch
            L_2024D74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2024D78 Offset: 0x2024D78
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.Unit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x30), t1); // tail call
            return;
        }

        // RVA: 0x2024DA0 Offset: 0x2024DA0
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B509) & 1) != 0) {
                x1 = engine;
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2024DD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B509) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2024DD4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_2024DE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Unit;
            L_2024DE8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2024E74;
            if (this.Unit == 0) {
                x0 = t1;
                goto L_2024EB4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x90);
                goto L_2024E18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.Unit + 0x90);
            L_2024E18:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2024E74;
            if (this.Unit == 0) {
                x0 = t2;
                goto L_2024EB4;
            }
            if (MEM64(this.Unit + 0x90) == 0) {
                x0 = t2;
                goto L_2024EB4;
            }
            if (this.Operator > 3) goto L_2024E74;
            goto (0x2024e64 + MEM8(0x2b43ab8[this.Operator])); // indirect jump / switch
            L_2024E74:
            return 0;
            L_2024EB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2024EB8 Offset: 0x2024EB8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
