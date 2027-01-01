// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2056
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Fleet_Activate : EngineAction
    {
        // ---- Fields ----
        public bool Active; // 0x18
        public Fleet Target; // 0x20

        // ---- Methods ----

        // RVA: 0x2110D08 Offset: 0x2110D08
        public override ActionType get_Type()
        {
            return 0x4e84;
        }

        // RVA: 0x2110D10 Offset: 0x2110D10
        public override void Execute()
        {
            if ((*(0x3B0BCEB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2110D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: No target is defined" /* string literal */);
            *(0x3B0BCEB) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2110D5C:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Target;
                goto L_2110D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Target;
            L_2110D7C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2110DB8;
            if (this.Target == 0) {
                x0 = this.Target;
                goto L_2110E08;
            }
            t2 = UnityEngine.Component.get_gameObject(this.Target);
            if (t2 == 0) {
                x0 = t2;
                goto L_2110E08;
            }
            UnityEngine.GameObject.SetActive(t2, 1); // tail call
            return;
            L_2110DB8:
            t3 = System.String.Format("{0}: No target is defined" /* string literal */, this);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t3;
                goto L_2110DF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t3;
            L_2110DF0:
            UnityEngine.Debug.LogError(x20, this); // tail call
            return;
            L_2110E08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2110E0C Offset: 0x2110E0C
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.WriteBinary(this, writer, engine);
            if (writer == 0) goto L_2110E54;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, this.Active, MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteAIGroupId(writer, this.Target); // tail call
            return;
            L_2110E54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2110E58 Offset: 0x2110E58
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ReadBinary(this, reader, engine);
            if (reader == 0) goto L_2110EB8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            this.Active = (t1 & 1);
            t2 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadFleetFromId(reader, engine);
            this.Target = t2;
            IL2CPP_WRITE_BARRIER((this + 0x20), t2); // tail call
            return;
            L_2110EB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2110EBC Offset: 0x2110EBC
        public void .ctor()
        {
            this.Active = 1;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
