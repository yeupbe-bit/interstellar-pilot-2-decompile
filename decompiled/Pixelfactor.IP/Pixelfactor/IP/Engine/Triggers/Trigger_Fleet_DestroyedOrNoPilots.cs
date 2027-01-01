// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1611
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Fleet_DestroyedOrNoPilots : TriggerBase
    {
        // ---- Fields ----
        public Fleet Fleet; // 0x28

        // ---- Methods ----

        // RVA: 0x2022AA4 Offset: 0x2022AA4
        public override TriggerType get_Type()
        {
            return 0x59d8;
        }

        // RVA: 0x2022AAC Offset: 0x2022AAC
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
        }

        // RVA: 0x2022B5C Offset: 0x2022B5C
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadFleetFromId(reader, engine);
            this.Fleet = t1;
            IL2CPP_WRITE_BARRIER((this + 0x28), t1); // tail call
            return;
        }

        // RVA: 0x2022BBC Offset: 0x2022BBC
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B4EE) & 1) != 0) {
                x1 = engine;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2022BFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4EE) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2022BFC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Fleet;
                goto L_2022C10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Fleet;
            L_2022C10:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2022C2C;
            }
            x0 = 1;
            goto L_2022C48;
            L_2022C2C:
            if (this.Fleet == 0) goto L_2022C54;
            if (MEM64(this.Fleet + 0x120) == 0) goto L_2022C54;
            x0 = (MEM32(MEM64(this.Fleet + 0x120) + 0x18) == 0 ? 1 : 0);
            L_2022C48:
            return x0;
            L_2022C54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2022C58 Offset: 0x2022C58
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
