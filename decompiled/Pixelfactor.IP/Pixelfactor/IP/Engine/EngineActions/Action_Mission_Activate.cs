// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2069
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Mission_Activate : EngineAction
    {
        // ---- Fields ----
        public Mission Mission; // 0x18

        // ---- Methods ----

        // RVA: 0x21125D0 Offset: 0x21125D0
        public override ActionType get_Type()
        {
            return 0x1;
        }

        // RVA: 0x21125DC Offset: 0x21125DC
        public override void Execute()
        {
            if ((*(0x3B0BCF7) & 1) != 0) {
                x19 = this;
                goto L_2112618;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCF7) = 1;
            L_2112618:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (this.Mission == 0) {
                x0 = this.Mission;
                goto L_2112744;
            }
            Pixelfactor.IP.Engine.Mission.MakeActive(this.Mission);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_211264C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_211264C:
            if (*(0x3B067FB) != 0) goto L_211266C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_211266C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2112688;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x22 = &slot(typeof(UnityEngine.Object));
            L_2112688:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21126A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_21126A4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2112734;
            if (x20 == 0) {
                x0 = t1;
                goto L_2112744;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x4B0);
                goto L_21126D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x20 + 0x4B0);
            L_21126D0:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2112734;
            if (MEM64(x20 + 0x4B0) == 0) {
                x0 = t2;
                goto L_2112744;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20 + 0x4B0) + 0x20);
                goto L_2112700;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(x20 + 0x4B0) + 0x20);
            L_2112700:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) == 0) goto L_2112734;
            if (MEM64(x20 + 0x4B0) == 0) {
                x0 = MEM64(x20 + 0x4B0);
                goto L_2112744;
            }
            Pixelfactor.IP.Engine.GamePlayer.set_ActiveMission(MEM64(x20 + 0x4B0), this.Mission); // tail call
            return;
            L_2112734:
            return;
            L_2112744:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2112748 Offset: 0x2112748
        public void .ctor()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
