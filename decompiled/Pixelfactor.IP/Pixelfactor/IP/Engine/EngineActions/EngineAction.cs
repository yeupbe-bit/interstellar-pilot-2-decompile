// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2092
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class EngineAction : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x2116570 Offset: 0x2116570
        public virtual ActionType get_Type()
        {
            return -1;
        }

        // RVA: 0x2116578 Offset: 0x2116578
        public void Validate()
        {
            goto MEM64(MEM64(this) + 0x188); // indirect jump / switch
        }

        // RVA: 0x2116584 Offset: 0x2116584
        protected virtual void validate()
        {
            return;
        }

        // RVA: 0x2115AD8 Offset: 0x2115AD8
        protected EngineASX get_engine()
        {
            if ((*(0x3B0BD14) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2115B08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BD14) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2115B08:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2115B18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2115B18:
            if (*(0x3B067FB) != 0) goto L_2115B38;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2115B38:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2115B4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2115B4C:
            return MEM64(MEM64(x0 + 0xB8) + 0x10);
        }

        // RVA: 0x2115084 Offset: 0x2115084
        public virtual void Execute()
        {
            return;
        }

        // RVA: 0x21150C4 Offset: 0x21150C4
        public virtual void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            return;
        }

        // RVA: 0x2115124 Offset: 0x2115124
        public virtual void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            return;
        }

        // RVA: 0x2115130 Offset: 0x2115130
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
