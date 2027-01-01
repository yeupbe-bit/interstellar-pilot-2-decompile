// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2066
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Hud_SetTarget : EngineAction
    {
        // ---- Fields ----
        public Unit Unit; // 0x18

        // ---- Methods ----

        // RVA: 0x21120B4 Offset: 0x21120B4
        public override ActionType get_Type()
        {
            return 0x1;
        }

        // RVA: 0x21120C0 Offset: 0x21120C0
        public override void Execute()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            t1 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21120F8;
            }
            if (MEM64(t1 + 0x480) == 0) {
                x0 = MEM64(t1 + 0x480);
                goto L_21120F8;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.set_CurrentTarget(MEM64(t1 + 0x480), this.Unit); // tail call
            return;
            L_21120F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21120FC Offset: 0x21120FC
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.WriteBinary(this, writer, engine);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitId(writer, this.Unit); // tail call
            return;
        }

        // RVA: 0x211212C Offset: 0x211212C
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ReadBinary(this, reader, engine);
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.Unit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1); // tail call
            return;
        }

        // RVA: 0x2112170 Offset: 0x2112170
        public void .ctor()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
