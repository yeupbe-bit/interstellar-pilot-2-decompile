// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2055
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Faction_SetRpMultiplier : EngineAction
    {
        // ---- Fields ----
        public Faction Faction; // 0x18
        public float RpMultiplier; // 0x20

        // ---- Methods ----

        // RVA: 0x2110BF4 Offset: 0x2110BF4
        public override ActionType get_Type()
        {
            return 0x9d6c;
        }

        // RVA: 0x2110BFC Offset: 0x2110BFC
        public override void Execute()
        {
            if ((*(0x3B0BCEA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2110C30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCEA) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2110C30:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Faction;
                goto L_2110C50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Faction;
            L_2110C50:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2110C74;
            if (this.Faction == 0) {
                x0 = t1;
                goto L_2110C80;
            }
            MEM32(this.Faction + 0x1D8) = this.RpMultiplier;
            L_2110C74:
            return;
            L_2110C80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2110C84 Offset: 0x2110C84
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.WriteBinary(this, writer, engine);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteFactionId(writer, this.Faction); // tail call
            return;
        }

        // RVA: 0x2110CB4 Offset: 0x2110CB4
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ReadBinary(this, reader, engine);
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadFactionFromId(reader, engine);
            this.Faction = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1); // tail call
            return;
        }

        // RVA: 0x2110CF8 Offset: 0x2110CF8
        public void .ctor()
        {
            this.RpMultiplier = 0x3f800000;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
