// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2083
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Unit_AllowDestruction : EngineAction
    {
        // ---- Fields ----
        public bool AllowDestruction; // 0x18
        public Unit Unit; // 0x20

        // ---- Methods ----

        // RVA: 0x21139F0 Offset: 0x21139F0
        public override ActionType get_Type()
        {
            return 0x7724;
        }

        // RVA: 0x21139F8 Offset: 0x21139F8
        public override void Execute()
        {
            if ((*(0x3B0BD07) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2113A2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD07) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2113A2C:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_2113A4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Unit;
            L_2113A4C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2113AA8;
            if (this.Unit == 0) {
                x0 = t1;
                goto L_2113AB4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x90);
                goto L_2113A7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.Unit + 0x90);
            L_2113A7C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2113AA8;
            if (this.Unit == 0) {
                x0 = t2;
                goto L_2113AB4;
            }
            if (MEM64(this.Unit + 0x90) == 0) {
                x0 = t2;
                goto L_2113AB4;
            }
            MEM8(MEM64(this.Unit + 0x90) + 0x18) = this.AllowDestruction;
            L_2113AA8:
            return;
            L_2113AB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2113AB8 Offset: 0x2113AB8
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.WriteBinary(this, writer, engine);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitId(writer, this.Unit); // tail call
            return;
        }

        // RVA: 0x2113AE8 Offset: 0x2113AE8
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ReadBinary(this, reader, engine);
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.Unit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1); // tail call
            return;
        }

        // RVA: 0x2113B2C Offset: 0x2113B2C
        public void .ctor()
        {
            this.AllowDestruction = 1;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
