// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1621
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Player_IsPilotting : TriggerBase
    {
        // ---- Fields ----
        public bool WaitForHud; // 0x28

        // ---- Methods ----

        // RVA: 0x20237C4 Offset: 0x20237C4
        public override TriggerType get_Type()
        {
            return 0x32c8;
        }

        // RVA: 0x20237CC Offset: 0x20237CC
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B4F8) & 1) != 0) {
                x0 = this;
                x1 = engine;
                x19 = engine;
                x20 = this;
                goto L_20237FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4F8) = 1;
            L_20237FC:
            if (engine == 0) goto L_2023880;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(engine + 0x4B0);
                goto L_202381C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(engine + 0x4B0);
            L_202381C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2023868;
            if (MEM64(engine + 0x4B0) == 0) {
                x0 = t1;
                goto L_2023880;
            }
            if (MEM64(MEM64(engine + 0x4B0) + 0x48) == 0) {
                x0 = MEM64(MEM64(engine + 0x4B0) + 0x48);
                goto L_2023880;
            }
            t2 = Pixelfactor.IP.Engine.Person.get_IsPilot(MEM64(MEM64(engine + 0x4B0) + 0x48));
            if ((t2 & 1) == 0) goto L_2023868;
            if (this.WaitForHud == 0) goto L_2023878;
            return Pixelfactor.IP.Engine.EngineASX.get_IsPlayerPilotAndHudCurrentPanel(engine); // tail call
            L_2023868:
            x0 = 0;
            L_202386C:
            return x0;
            L_2023878:
            x0 = 1;
            goto L_202386C;
            L_2023880:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2023884 Offset: 0x2023884
        public void .ctor()
        {
            this.WaitForHud = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
