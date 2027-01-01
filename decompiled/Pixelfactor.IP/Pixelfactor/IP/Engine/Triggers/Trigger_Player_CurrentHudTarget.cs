// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1616
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Player_CurrentHudTarget : TriggerBase
    {
        // ---- Fields ----
        public Unit Target; // 0x28

        // ---- Methods ----

        // RVA: 0x20232AC Offset: 0x20232AC
        public override TriggerType get_Type()
        {
            return 0x3e80;
        }

        // RVA: 0x20232B4 Offset: 0x20232B4
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitId(writer, this.Target); // tail call
            return;
        }

        // RVA: 0x20232C4 Offset: 0x20232C4
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.Target = t1;
            IL2CPP_WRITE_BARRIER((this + 0x28), t1); // tail call
            return;
        }

        // RVA: 0x20232EC Offset: 0x20232EC
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B4F3) & 1) != 0) {
                x0 = this;
                x1 = engine;
                x19 = this;
                x20 = engine;
                goto L_2023320;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4F3) = 1;
            L_2023320:
            if (engine == 0) goto L_20233A4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(engine + 0x480);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2023340;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(engine + 0x480);
            x22 = &slot(typeof(UnityEngine.Object));
            L_2023340:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2023390;
            if (MEM64(engine + 0x480) == 0) {
                x0 = t1;
                goto L_20233A4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = this.Target;
                x20 = MEM64(MEM64(engine + 0x480) + 0x178);
                goto L_2023374;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = this.Target;
            x20 = MEM64(MEM64(engine + 0x480) + 0x178);
            L_2023374:
            return UnityEngine.Object.op_Equality(x20, x19); // tail call
            L_2023390:
            return 0;
            L_20233A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20233A8 Offset: 0x20233A8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
