// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2082
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Unit_Activate : EngineAction
    {
        // ---- Fields ----
        public bool Active; // 0x18
        public Unit Target; // 0x20

        // ---- Methods ----

        // RVA: 0x211382C Offset: 0x211382C
        public override ActionType get_Type()
        {
            return 0x76c0;
        }

        // RVA: 0x2113834 Offset: 0x2113834
        public override void Execute()
        {
            if ((*(0x3B0BD06) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2113880;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: No Target is defined" /* string literal */);
            *(0x3B0BD06) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2113880:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Target;
                goto L_21138A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Target;
            L_21138A0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21138DC;
            if (this.Target == 0) {
                x0 = this.Target;
                goto L_211392C;
            }
            t2 = UnityEngine.Component.get_gameObject(this.Target);
            if (t2 == 0) {
                x0 = t2;
                goto L_211392C;
            }
            UnityEngine.GameObject.SetActive(t2, 1); // tail call
            return;
            L_21138DC:
            t3 = System.String.Format("{0}: No Target is defined" /* string literal */, this);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t3;
                goto L_2113914;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t3;
            L_2113914:
            UnityEngine.Debug.LogError(x20, this); // tail call
            return;
            L_211392C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2113930 Offset: 0x2113930
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.WriteBinary(this, writer, engine);
            if (writer == 0) goto L_2113978;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, this.Active, MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitId(writer, this.Target); // tail call
            return;
            L_2113978:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211397C Offset: 0x211397C
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ReadBinary(this, reader, engine);
            if (reader == 0) goto L_21139DC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            this.Active = (t1 & 1);
            t2 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.Target = t2;
            IL2CPP_WRITE_BARRIER((this + 0x20), t2); // tail call
            return;
            L_21139DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21139E0 Offset: 0x21139E0
        public void .ctor()
        {
            this.Active = 1;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
