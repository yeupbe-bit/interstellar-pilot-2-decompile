// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1612
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Fleet_HostileTargets : TriggerBase
    {
        // ---- Fields ----
        public Fleet Fleet; // 0x28

        // ---- Methods ----

        // RVA: 0x2022C60 Offset: 0x2022C60
        public override TriggerType get_Type()
        {
            return 0x55f0;
        }

        // RVA: 0x2022C68 Offset: 0x2022C68
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteAIGroupId(writer, this.Fleet); // tail call
            return;
        }

        // RVA: 0x2022C78 Offset: 0x2022C78
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadFleetFromId(reader, engine);
            this.Fleet = t1;
            IL2CPP_WRITE_BARRIER((this + 0x28), t1); // tail call
            return;
        }

        // RVA: 0x2022CA0 Offset: 0x2022CA0
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B4EF) & 1) != 0) {
                x1 = engine;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2022CD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4EF) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2022CD4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Fleet;
                goto L_2022CE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Fleet;
            L_2022CE8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2022D14;
            if (this.Fleet == 0) {
                x0 = this.Fleet;
                goto L_2022D24;
            }
            return Pixelfactor.IP.Engine.Fleet.get_HasHostileTargets(this.Fleet); // tail call
            L_2022D14:
            return 0;
            L_2022D24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2022D28 Offset: 0x2022D28
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
