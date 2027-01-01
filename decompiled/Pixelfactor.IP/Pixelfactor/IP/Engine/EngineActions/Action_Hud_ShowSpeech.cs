// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2067
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Hud_ShowSpeech : EngineAction
    {
        // ---- Fields ----
        public bool CanSkip; // 0x18
        public bool ForceSpeechModelUpdate; // 0x19
        public bool IsImportant; // 0x1A
        public string Message; // 0x20
        public bool MessageExpires; // 0x28
        public Person Source; // 0x30

        // ---- Methods ----

        // RVA: 0x2112178 Offset: 0x2112178
        public override ActionType get_Type()
        {
            return 0x1;
        }

        // RVA: 0x2112184 Offset: 0x2112184
        public override void Execute()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            t1 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_211221C;
            }
            if (MEM64(t1 + 0x480) == 0) {
                x0 = t1;
                goto L_211221C;
            }
            if (MEM64(MEM64(t1 + 0x480) + 0x258) == 0) {
                x0 = t1;
                goto L_211221C;
            }
            Pixelfactor.IP.Engine.SpeechModel.ClearRequests(MEM64(MEM64(t1 + 0x480) + 0x258));
            t2 = Pixelfactor.IP.Engine.SpeechModel.AddRequest(MEM64(MEM64(t1 + 0x480) + 0x258), this.Source, this.Message);
            if (t2 == 0) {
                x19 = this;
                x20 = MEM64(MEM64(t1 + 0x480) + 0x258);
                goto L_21121F4;
            }
            MEM8(t2 + 0x21) = this.IsImportant;
            MEM8(t2 + 0x20) = this.MessageExpires;
            MEM8(t2 + 0x10) = this.CanSkip;
            x20 = MEM64(MEM64(t1 + 0x480) + 0x258);
            L_21121F4:
            if (this.ForceSpeechModelUpdate == 0) goto L_2112210;
            Pixelfactor.IP.Engine.SpeechModel.Update(x20); // tail call
            return;
            L_2112210:
            return;
            L_211221C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2112220 Offset: 0x2112220
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.WriteBinary(this, writer, engine);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WritePilotId(writer, this.Source); // tail call
            return;
        }

        // RVA: 0x2112250 Offset: 0x2112250
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ReadBinary(this, reader, engine);
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadPilotFromId(reader, engine);
            this.Source = t1;
            IL2CPP_WRITE_BARRIER((this + 0x30), t1); // tail call
            return;
        }

        // RVA: 0x2112294 Offset: 0x2112294
        public void .ctor()
        {
            this.CanSkip = 0x101;
            this.IsImportant = 1;
            this.MessageExpires = 1;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
