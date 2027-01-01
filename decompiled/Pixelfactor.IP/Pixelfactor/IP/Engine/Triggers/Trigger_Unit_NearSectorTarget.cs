// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1631
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Unit_NearSectorTarget : TriggerBase
    {
        // ---- Fields ----
        public float Distance; // 0x28
        public Unit Unit1; // 0x30
        public Unit Unit2; // 0x38
        public SectorTarget SectorTarget; // 0x40

        // ---- Methods ----

        // RVA: 0x2024870 Offset: 0x2024870
        public override TriggerType get_Type()
        {
            return 0x84d0;
        }

        // RVA: 0x2024878 Offset: 0x2024878
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitId(writer, this.Unit1);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitId(writer, this.Unit2); // tail call
            return;
        }

        // RVA: 0x20248AC Offset: 0x20248AC
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.Unit1 = t1;
            IL2CPP_WRITE_BARRIER((this + 0x30), t1);
            t2 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.Unit2 = t2;
            IL2CPP_WRITE_BARRIER((this + 0x38), t2); // tail call
            return;
        }

        // RVA: 0x2024900 Offset: 0x2024900
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B504) & 1) != 0) {
                x1 = engine;
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2024940;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B504) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2024940:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Unit1;
                goto L_2024954;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Unit1;
            L_2024954:
            t1 = UnityEngine.Object.op_Implicit(x20);
            if ((t1 & 1) == 0) goto L_2024A80;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Unit2;
                goto L_2024978;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Unit2;
            L_2024978:
            t2 = UnityEngine.Object.op_Implicit(x20);
            if ((t2 & 1) == 0) goto L_2024A80;
            if (this.Unit1 == 0) {
                x0 = t2;
                goto L_2024A9C;
            }
            if (this.Unit2 == 0) {
                x0 = t2;
                goto L_2024A9C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.Unit1 + 0x20);
                x21 = MEM64(this.Unit2 + 0x20);
                goto L_20249B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.Unit1 + 0x20);
            x21 = MEM64(this.Unit2 + 0x20);
            L_20249B0:
            t3 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t3 & 1) == 0) goto L_2024A80;
            if (this.Unit1 == 0) {
                x0 = this.Unit1;
                goto L_2024A9C;
            }
            t4 = UnityEngine.Component.get_transform(this.Unit1);
            if (t4 == 0) {
                x0 = t4;
                goto L_2024A9C;
            }
            UnityEngine.Transform.get_position(t4);
            if (this.Unit2 == 0) {
                x0 = this.Unit2;
                goto L_2024A9C;
            }
            t5 = UnityEngine.Component.get_transform(this.Unit2);
            if (t5 == 0) {
                x0 = t5;
                goto L_2024A9C;
            }
            UnityEngine.Transform.get_position(t5);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_2024A34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_2024A34:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                goto L_2024A58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_2024A58:
            x0 = (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) < 0 ? 1 : 0);
            goto L_2024A84;
            L_2024A80:
            x0 = 0;
            L_2024A84:
            return x0;
            L_2024A9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2024AA0 Offset: 0x2024AA0
        public void .ctor()
        {
            this.Distance = 0x43480000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
