// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1618
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Player_HasMissileLock : TriggerBase
    {
        // ---- Methods ----

        // RVA: 0x202354C Offset: 0x202354C
        public override TriggerType get_Type()
        {
            return 0x2af8;
        }

        // RVA: 0x2023554 Offset: 0x2023554
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B4F5) & 1) != 0) {
                x0 = this;
                x1 = engine;
                x19 = engine;
                goto L_2023580;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4F5) = 1;
            L_2023580:
            if (engine == 0) goto L_2023600;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(engine + 0x4B0);
                goto L_20235A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(engine + 0x4B0);
            L_20235A0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20235F0;
            t2 = Pixelfactor.IP.Engine.EngineASX.get_IsPlayerPilot(engine);
            if ((t2 & 1) == 0) goto L_20235F0;
            t3 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(engine);
            if (MEM64(engine + 0x6F8) == 0) {
                x0 = t3;
                goto L_2023600;
            }
            return Pixelfactor.IP.Engine.MissileLockController.HasMissileLock(MEM64(engine + 0x6F8), t3); // tail call
            L_20235F0:
            return 0;
            L_2023600:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2023604 Offset: 0x2023604
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
