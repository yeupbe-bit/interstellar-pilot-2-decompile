// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1622
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Player_NearSectorTarget : TriggerBase
    {
        // ---- Fields ----
        public float Distance; // 0x28
        public SectorTarget Target; // 0x30

        // ---- Methods ----

        // RVA: 0x2023894 Offset: 0x2023894
        public override TriggerType get_Type()
        {
            return 0x2ee0;
        }

        // RVA: 0x202389C Offset: 0x202389C
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            if (writer == 0) {
                x0 = this;
                x1 = writer;
                x2 = engine;
                goto L_20238FC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (this.Target != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (this.Target == 0) goto L_20238F0;
            Pixelfactor.IP.Engine.SectorTarget.WriteBinary(this.Target, writer, engine); // tail call
            return;
            L_20238F0:
            return;
            L_20238FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2023900 Offset: 0x2023900
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            if ((*(0x3B0B4F9) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = engine;
                x2 = engine;
                x20 = reader;
                x21 = this;
                goto L_2023938;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorTarget));
            *(0x3B0B4F9) = 1;
            L_2023938:
            if (reader == 0) goto L_20239B4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_20239A4;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.SectorTarget));
            if (x0 == 0) goto L_20239B4;
            Pixelfactor.IP.Engine.SectorTarget.ctor(x0);
            this.Target = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            if (MEM64((this + 0x30)) == 0) {
                x0 = MEM64((this + 0x30));
                goto L_20239B4;
            }
            Pixelfactor.IP.Engine.SectorTarget.ReadBinary(MEM64((this + 0x30)), reader, engine); // tail call
            return;
            L_20239A4:
            return;
            L_20239B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20239B8 Offset: 0x20239B8
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B4FA) & 1) != 0) {
                x0 = this;
                x1 = engine;
                x19 = this;
                x20 = engine;
                goto L_20239F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4FA) = 1;
            L_20239F8:
            if (engine == 0) goto L_2023B54;
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(engine);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2023A28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2023A28:
            t2 = UnityEngine.Object.op_Implicit(x20);
            if ((t2 & 1) == 0) goto L_2023B34;
            if (this.Target == 0) {
                x0 = this.Target;
                goto L_2023B38;
            }
            t3 = Pixelfactor.IP.Engine.SectorTarget.IsValid(this.Target);
            if ((t3 & 1) == 0) goto L_2023B34;
            if (x20 == 0) {
                x0 = t3;
                goto L_2023B54;
            }
            if (this.Target == 0) {
                x0 = this.Target;
                goto L_2023B54;
            }
            t4 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(this.Target);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x20);
                x22 = t4;
                goto L_2023A7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x20 + 0x20);
            x22 = t4;
            L_2023A7C:
            t5 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t5 & 1) == 0) goto L_2023B34;
            t6 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1B8))(x20, MEM64(MEM64(x20) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.Target == 0) {
                x0 = this.Target;
                goto L_2023B54;
            }
            Pixelfactor.IP.Engine.SectorTarget.GetTargetSectorPosition(this.Target);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_2023AE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_2023AE8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                goto L_2023B0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_2023B0C:
            x0 = (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) < 0 ? 1 : 0);
            goto L_2023B38;
            L_2023B34:
            x0 = 0;
            L_2023B38:
            return x0;
            L_2023B54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2023B58 Offset: 0x2023B58
        public void .ctor()
        {
            this.Distance = 0x43480000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
