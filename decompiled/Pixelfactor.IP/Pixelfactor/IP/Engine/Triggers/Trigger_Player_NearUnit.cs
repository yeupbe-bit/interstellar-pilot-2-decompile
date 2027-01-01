// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1623
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Player_NearUnit : TriggerBase
    {
        // ---- Fields ----
        public float Distance; // 0x28
        public Unit TargetUnit; // 0x30

        // ---- Methods ----

        // RVA: 0x2023B68 Offset: 0x2023B68
        public override TriggerType get_Type()
        {
            return 0x2ee0;
        }

        // RVA: 0x2023B70 Offset: 0x2023B70
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitId(writer, this.TargetUnit); // tail call
            return;
        }

        // RVA: 0x2023B80 Offset: 0x2023B80
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.TargetUnit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x30), t1); // tail call
            return;
        }

        // RVA: 0x2023BA8 Offset: 0x2023BA8
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B4FB) & 1) != 0) {
                x0 = this;
                x1 = engine;
                x19 = this;
                x20 = engine;
                goto L_2023BE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4FB) = 1;
            L_2023BE4:
            if (engine == 0) goto L_2023D20;
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(engine);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2023C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2023C14:
            t2 = UnityEngine.Object.op_Implicit(x20);
            if ((t2 & 1) == 0) goto L_2023D04;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.TargetUnit;
                goto L_2023C38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.TargetUnit;
            L_2023C38:
            t3 = UnityEngine.Object.op_Implicit(x21);
            if ((t3 & 1) == 0) goto L_2023D04;
            if (x20 == 0) {
                x0 = t3;
                goto L_2023D20;
            }
            t4 = UnityEngine.Component.get_transform(x20);
            if (t4 == 0) {
                x0 = t4;
                goto L_2023D20;
            }
            UnityEngine.Transform.get_position(t4);
            if (this.TargetUnit == 0) {
                x0 = this.TargetUnit;
                goto L_2023D20;
            }
            t5 = UnityEngine.Component.get_transform(this.TargetUnit);
            if (t5 == 0) {
                x0 = t5;
                goto L_2023D20;
            }
            UnityEngine.Transform.get_position(t5);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_2023CB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_2023CB8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                goto L_2023CDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_2023CDC:
            x0 = (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) < 0 ? 1 : 0);
            goto L_2023D08;
            L_2023D04:
            x0 = 0;
            L_2023D08:
            return x0;
            L_2023D20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2023D24 Offset: 0x2023D24
        public void .ctor()
        {
            this.Distance = 0x43480000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
