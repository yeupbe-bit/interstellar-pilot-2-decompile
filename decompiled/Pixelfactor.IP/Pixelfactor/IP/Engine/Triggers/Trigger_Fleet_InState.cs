// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1614
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Fleet_InState : TriggerBase
    {
        // ---- Fields ----
        public Fleet Fleet; // 0x28
        public FleetState State; // 0x30

        // ---- Methods ----

        // RVA: 0x2022E2C Offset: 0x2022E2C
        public override TriggerType get_Type()
        {
            return 0x5208;
        }

        // RVA: 0x2022E34 Offset: 0x2022E34
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteAIGroupId(writer, this.Fleet); // tail call
            return;
        }

        // RVA: 0x2022E44 Offset: 0x2022E44
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadFleetFromId(reader, engine);
            this.Fleet = t1;
            IL2CPP_WRITE_BARRIER((this + 0x28), t1); // tail call
            return;
        }

        // RVA: 0x2022E6C Offset: 0x2022E6C
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B4F1) & 1) != 0) {
                x1 = engine;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2022EA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4F1) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2022EA0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Fleet;
                goto L_2022EB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Fleet;
            L_2022EB4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2022EE4;
            if (this.Fleet == 0) {
                x0 = t1;
                goto L_2022EF4;
            }
            x0 = (MEM32(this.Fleet + 0x130) == this.State ? 1 : 0);
            goto L_2022EE8;
            L_2022EE4:
            x0 = 0;
            L_2022EE8:
            return x0;
            L_2022EF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2022EF8 Offset: 0x2022EF8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
