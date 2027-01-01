// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios
// TypeDefIndex: 1000
// ============================================================================
namespace Pixelfactor.IP.Scenarios
{
    public class WinScenario : WorldBase
    {
        // ---- Fields ----
        public float ChangeUnitTime; // 0x178
        private float lastChangeUnitTime; // 0x17C
        private Unit spectateUnit; // 0x180
        public ScreenBase WinUI; // 0x188

        // ---- Methods ----

        // RVA: 0x1EDA110 Offset: 0x1EDA110
        protected override void OnNewGame()
        {
            if ((*(0x3B0A8E7) & 1) != 0) {
                x19 = this;
                goto L_1EDA14C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A8E7) = 1;
            L_1EDA14C:
            Pixelfactor.IP.Engine.WorldBase.OnNewGame(this);
            Pixelfactor.IP.Scenarios.WinScenario.ChangeUnit(this);
            if (MEM64(this + 0xE0) == 0) {
                x0 = MEM64(this + 0xE0);
                goto L_1EDA264;
            }
            Pixelfactor.IP.Engine.EngineASX.StartCinematic(MEM64(this + 0xE0), 0);
            if (MEM64(this + 0xE0) == 0) goto L_1EDA264;
            if (MEM64(MEM64(this + 0xE0) + 0x3A0) == 0) {
                x0 = MEM64(MEM64(this + 0xE0) + 0x3A0);
                goto L_1EDA264;
            }
            Pixelfactor.IP.Engine.CinematicScreen.ClearMsgQueue(MEM64(MEM64(this + 0xE0) + 0x3A0));
            if (MEM64(this + 0xE0) == 0) goto L_1EDA264;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0xE0) + 0x498);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EDA1B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0xE0) + 0x498);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EDA1B0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1EDA208;
            }
            if (MEM64(this + 0xE0) == 0) {
                x0 = t1;
                goto L_1EDA264;
            }
            if (MEM64(MEM64(this + 0xE0) + 0x498) == 0) {
                x0 = MEM64(MEM64(this + 0xE0) + 0x498);
                goto L_1EDA264;
            }
            t2 = UnityEngine.Component.get_gameObject(MEM64(MEM64(this + 0xE0) + 0x498));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_1EDA1FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_1EDA1FC:
            t3 = UnityEngine.Object.Instantiate<object>(x20);
            x0 = t3;
            L_1EDA208:
            if (*(0x3B067FC) != 0) goto L_1EDA228;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EDA228:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EDA264;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1EDA264;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.WinUI, 1); // tail call
            return;
            L_1EDA264:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDA2A8 Offset: 0x1EDA2A8
        protected override void update()
        {
            Pixelfactor.IP.Engine.WorldBase.update(this);
            t1 = UnityEngine.Time.get_time();
            if (t1 <= (this.lastChangeUnitTime + this.ChangeUnitTime)) goto L_1EDA2E0;
            Pixelfactor.IP.Scenarios.WinScenario.ChangeUnit(this); // tail call
            return;
            L_1EDA2E0:
            return;
        }

        // RVA: 0x1EDA268 Offset: 0x1EDA268
        private void ChangeUnit()
        {
            if (MEM64(this + 0xE0) == 0) {
                x0 = MEM64(this + 0xE0);
                goto L_1EDA2A4;
            }
            Pixelfactor.IP.Engine.EngineASX.CameraStartSpectateUnit(MEM64(this + 0xE0), this.spectateUnit, 1, 0, 1);
            t1 = UnityEngine.Time.get_time();
            this.lastChangeUnitTime = t1;
            return;
            L_1EDA2A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDA2E8 Offset: 0x1EDA2E8
        public void .ctor()
        {
            if ((*(0x3B0A8E8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
                goto L_1EDA31C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase));
            *(0x3B0A8E8) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
            L_1EDA31C:
            this.ChangeUnitTime = 0x41000000;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EDA334;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EDA334:
            Pixelfactor.IP.Engine.WorldBase.ctor(this); // tail call
            return;
        }
    }
}
