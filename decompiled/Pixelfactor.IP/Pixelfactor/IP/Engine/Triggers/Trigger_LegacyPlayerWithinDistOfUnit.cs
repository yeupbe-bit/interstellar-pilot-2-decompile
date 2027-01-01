// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1615
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_LegacyPlayerWithinDistOfUnit : TriggerBase
    {
        // ---- Fields ----
        public float Distance; // 0x28
        public Unit TargetUnit; // 0x30

        // ---- Methods ----

        // RVA: 0x2022F00 Offset: 0x2022F00
        public override TriggerType get_Type()
        {
            return 0x2f44;
        }

        // RVA: 0x2022F08 Offset: 0x2022F08
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
        }

        // RVA: 0x2022FB8 Offset: 0x2022FB8
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.TargetUnit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x30), t1); // tail call
            return;
        }

        // RVA: 0x2023120 Offset: 0x2023120
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B4F2) & 1) != 0) {
                x0 = this;
                x1 = engine;
                x19 = this;
                x20 = engine;
                goto L_202315C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4F2) = 1;
            L_202315C:
            if (engine == 0) goto L_2023298;
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(engine);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_202318C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_202318C:
            t2 = UnityEngine.Object.op_Implicit(x20);
            if ((t2 & 1) == 0) goto L_202327C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.TargetUnit;
                goto L_20231B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.TargetUnit;
            L_20231B0:
            t3 = UnityEngine.Object.op_Implicit(x21);
            if ((t3 & 1) == 0) goto L_202327C;
            if (x20 == 0) {
                x0 = t3;
                goto L_2023298;
            }
            t4 = UnityEngine.Component.get_transform(x20);
            if (t4 == 0) {
                x0 = t4;
                goto L_2023298;
            }
            UnityEngine.Transform.get_position(t4);
            if (this.TargetUnit == 0) {
                x0 = this.TargetUnit;
                goto L_2023298;
            }
            t5 = UnityEngine.Component.get_transform(this.TargetUnit);
            if (t5 == 0) {
                x0 = t5;
                goto L_2023298;
            }
            UnityEngine.Transform.get_position(t5);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_2023230;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_2023230:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                goto L_2023254;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_2023254:
            x0 = (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) < 0 ? 1 : 0);
            goto L_2023280;
            L_202327C:
            x0 = 0;
            L_2023280:
            return x0;
            L_2023298:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202329C Offset: 0x202329C
        public void .ctor()
        {
            this.Distance = 0x43480000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
