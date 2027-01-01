// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2054
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Faction_SetOpinionWith : EngineAction
    {
        // ---- Fields ----
        public Faction Faction1; // 0x18
        public Faction Faction2; // 0x20
        public float Opinion; // 0x28
        public bool TwoWay; // 0x2C

        // ---- Methods ----

        // RVA: 0x2110A30 Offset: 0x2110A30
        public override ActionType get_Type()
        {
            return 0x9d08;
        }

        // RVA: 0x2110A38 Offset: 0x2110A38
        public override void Execute()
        {
            if ((*(0x3B0BCE9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2110A6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCE9) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2110A6C:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Faction1;
                goto L_2110A8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Faction1;
            L_2110A8C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2110B28;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Faction2;
                goto L_2110AB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Faction2;
            L_2110AB4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2110B28;
            if (this.Faction1 == 0) {
                x0 = this.Faction1;
                goto L_2110B34;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(this.Faction1, this.Faction2);
            if (t3 == 0) {
                x0 = t3;
                goto L_2110B34;
            }
            Pixelfactor.IP.Engine.Factions.FactionAttitude.SetOpinionAndRecordTimeOfChange(t3, this.Faction1, 0);
            if (this.TwoWay == 0) goto L_2110B28;
            if (this.Faction2 == 0) {
                x0 = this.Faction2;
                goto L_2110B34;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(this.Faction2, this.Faction1);
            if (t4 == 0) {
                x0 = t4;
                goto L_2110B34;
            }
            Pixelfactor.IP.Engine.Factions.FactionAttitude.SetOpinionAndRecordTimeOfChange(t4, this.Faction2, 0); // tail call
            return;
            L_2110B28:
            return;
            L_2110B34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2110B38 Offset: 0x2110B38
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.WriteBinary(this, writer, engine);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteFactionId(writer, this.Faction1);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteFactionId(writer, this.Faction2); // tail call
            return;
        }

        // RVA: 0x2110B78 Offset: 0x2110B78
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ReadBinary(this, reader, engine);
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadFactionFromId(reader, engine);
            this.Faction1 = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            t2 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadFactionFromId(reader, engine);
            this.Faction2 = t2;
            IL2CPP_WRITE_BARRIER((this + 0x20), t2); // tail call
            return;
        }

        // RVA: 0x2110BDC Offset: 0x2110BDC
        public void .ctor()
        {
            this.Opinion = 0x3f800000;
            this.TwoWay = 1;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
