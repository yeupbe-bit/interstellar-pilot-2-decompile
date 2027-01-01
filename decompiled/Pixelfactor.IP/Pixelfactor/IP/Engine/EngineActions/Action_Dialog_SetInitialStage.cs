// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2050
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Dialog_SetInitialStage : EngineAction
    {
        // ---- Fields ----
        public DialogBase Dialog; // 0x18
        public DialogStage EntryStage; // 0x20

        // ---- Methods ----

        // RVA: 0x210FD98 Offset: 0x210FD98
        public override ActionType get_Type()
        {
            return 0xc47c;
        }

        // RVA: 0x210FDA0 Offset: 0x210FDA0
        public override void Execute()
        {
            if ((*(0x3B0BCE1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_210FDD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCE1) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_210FDD4:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Dialog;
                goto L_210FDF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Dialog;
            L_210FDF4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_210FE24;
            if (this.Dialog == 0) {
                x0 = this.Dialog;
                goto L_210FE30;
            }
            MEM64(this.Dialog + 0x28) = this.EntryStage;
            IL2CPP_WRITE_BARRIER((this.Dialog + 0x28), this.EntryStage); // tail call
            return;
            L_210FE24:
            return;
            L_210FE30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210FE34 Offset: 0x210FE34
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.WriteBinary(this, writer, engine);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteDialogId(writer, this.Dialog);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteDialogStageId(writer, this.EntryStage); // tail call
            return;
        }

        // RVA: 0x210FE74 Offset: 0x210FE74
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ReadBinary(this, reader, engine);
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadDialogFromId(reader, engine);
            this.Dialog = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            t2 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadDialogStageFromId(reader, engine);
            this.EntryStage = t2;
            IL2CPP_WRITE_BARRIER((this + 0x20), t2); // tail call
            return;
        }

        // RVA: 0x210FED8 Offset: 0x210FED8
        public void .ctor()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
