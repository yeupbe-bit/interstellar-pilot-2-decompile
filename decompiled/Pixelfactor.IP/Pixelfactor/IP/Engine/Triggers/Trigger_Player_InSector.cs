// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1620
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Player_InSector : TriggerBase
    {
        // ---- Fields ----
        public Sector Sector; // 0x28

        // ---- Methods ----

        // RVA: 0x20236C4 Offset: 0x20236C4
        public override TriggerType get_Type()
        {
            return 0x2710;
        }

        // RVA: 0x20236CC Offset: 0x20236CC
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B4F7) & 1) != 0) {
                x0 = this;
                x1 = engine;
                x19 = this;
                x20 = engine;
                goto L_2023700;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4F7) = 1;
            L_2023700:
            if (engine == 0) goto L_20237B8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(engine + 0x4B0);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2023720;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(engine + 0x4B0);
            x22 = &slot(typeof(UnityEngine.Object));
            L_2023720:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20237A4;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.Sector;
                goto L_2023748;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.Sector;
            L_2023748:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20237A4;
            if (MEM64(engine + 0x4B0) == 0) {
                x0 = MEM64(engine + 0x4B0);
                goto L_20237B8;
            }
            t3 = Pixelfactor.IP.Engine.GamePlayer.get_Sector(MEM64(engine + 0x4B0));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = this.Sector;
                x20 = t3;
                goto L_2023788;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = this.Sector;
            x20 = t3;
            L_2023788:
            return UnityEngine.Object.op_Equality(x20, x19); // tail call
            L_20237A4:
            return 0;
            L_20237B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20237BC Offset: 0x20237BC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
