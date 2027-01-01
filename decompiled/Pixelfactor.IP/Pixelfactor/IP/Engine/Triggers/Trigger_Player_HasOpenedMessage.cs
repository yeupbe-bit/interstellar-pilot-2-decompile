// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1619
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Player_HasOpenedMessage : TriggerBase
    {
        // ---- Fields ----
        public int MessageId; // 0x28

        // ---- Methods ----

        // RVA: 0x202360C Offset: 0x202360C
        public override TriggerType get_Type()
        {
            return 0x4650;
        }

        // RVA: 0x2023614 Offset: 0x2023614
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B4F6) & 1) != 0) {
                x0 = this;
                x1 = engine;
                x19 = this;
                x20 = engine;
                goto L_2023644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4F6) = 1;
            L_2023644:
            if (engine == 0) goto L_20236B0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(engine + 0x4B0);
                goto L_2023664;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(engine + 0x4B0);
            L_2023664:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20236A0;
            if (MEM64(engine + 0x4B0) == 0) {
                x0 = MEM64(engine + 0x4B0);
                goto L_20236B0;
            }
            t2 = Pixelfactor.IP.Engine.GamePlayer.GetMessageById(MEM64(engine + 0x4B0), this.MessageId);
            if (t2 == 0) goto L_20236A0;
            if (MEM8(t2 + 0x38) == 0) goto L_20236A0;
            x0 = 1;
            goto L_20236A4;
            L_20236A0:
            x0 = 0;
            L_20236A4:
            return x0;
            L_20236B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20236B4 Offset: 0x20236B4
        public void .ctor()
        {
            this.MessageId = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
