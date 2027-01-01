// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 449
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class GodModeScenarioOptions : MonoBehaviour
    {
        // ---- Fields ----
        public Toggle AllowStationCaptureToggle; // 0x18
        public Toggle AllowAbandonShipToggle; // 0x20
        public Toggle PermadeathEnabledToggle; // 0x28

        // ---- Methods ----

        // RVA: 0x219DDBC Offset: 0x219DDBC
        private void Awake()
        {
            if ((*(0x3B0C264) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_219DE2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeScenarioOptions.<>c.<Awake>b__3_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeScenarioOptions.<>c.<Awake>b__3_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeScenarioOptions.<>c.<Awake>b__3_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeScenarioOptions.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0C264) = 1;
            L_219DE2C:
            if (this.AllowAbandonShipToggle == 0) goto L_219E010;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeScenarioOptions.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Test.GodModeScenarioOptions.<>c);
                x20 = MEM64(this.AllowAbandonShipToggle + 0x110);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeScenarioOptions.<>c));
                goto L_219DE54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeScenarioOptions.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Test.GodModeScenarioOptions.<>c);
            x20 = MEM64(this.AllowAbandonShipToggle + 0x110);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeScenarioOptions.<>c));
            L_219DE54:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                x24 = &slot(typeof(UnityEngine.Events.UnityAction<bool>));
                goto L_219DEBC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x24 = &slot(typeof(UnityEngine.Events.UnityAction<bool>));
                goto L_219DE78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x24 = &slot(typeof(UnityEngine.Events.UnityAction<bool>));
            L_219DE78:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_219E010;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.GodModeScenarioOptions.<>c.<Awake>b__3_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_219DEBC:
            if (x20 == 0) goto L_219E010;
            UnityEngine.Events.UnityEvent<bool>.AddListener(x20, x21);
            if (this.AllowStationCaptureToggle == 0) goto L_219E010;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x20 = MEM64(this.AllowStationCaptureToggle + 0x110);
                x25 = &slot(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
                goto L_219DEF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x20 = MEM64(this.AllowStationCaptureToggle + 0x110);
            x25 = &slot(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            L_219DEF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219DF58;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_219DF14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            L_219DF14:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_219E010;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.GodModeScenarioOptions.<>c.<Awake>b__3_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_219DF58:
            if (x20 == 0) goto L_219E010;
            UnityEngine.Events.UnityEvent<bool>.AddListener(x20, x21);
            if (this.PermadeathEnabledToggle == 0) goto L_219E010;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x19 = MEM64(this.PermadeathEnabledToggle + 0x110);
                goto L_219DF8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x19 = MEM64(this.PermadeathEnabledToggle + 0x110);
            L_219DF8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_219DFEC;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_219DFA8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            L_219DFA8:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_219E010;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.GodModeScenarioOptions.<>c.<Awake>b__3_2()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x20 = x0;
            L_219DFEC:
            if (x19 == 0) goto L_219E010;
            UnityEngine.Events.UnityEvent<bool>.AddListener(x19, x20); // tail call
            return;
            L_219E010:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219E014 Offset: 0x219E014
        private void OnEnable()
        {
        }

        // RVA: 0x219E018 Offset: 0x219E018
        private void Refresh()
        {
            if ((*(0x3B0C265) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219E050;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C265) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219E050:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.AllowStationCaptureToggle;
                goto L_219E064;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.AllowStationCaptureToggle;
            L_219E064:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_219E084;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_219E084:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_219E098;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_219E098:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219E1A8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_219E1A8;
            }
            t1 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t1 == 0) {
                x0 = t1;
                goto L_219E1A8;
            }
            if (x20 == 0) {
                x0 = t1;
                goto L_219E1A8;
            }
            UnityEngine.UI.Toggle.SetIsOnWithoutNotify(x20, MEM8(t1 + 0x27));
            if (MEM8(x22 + 0x7FB) != 0) {
                x20 = this.AllowAbandonShipToggle;
                goto L_219E0EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            x20 = this.AllowAbandonShipToggle;
            L_219E0EC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_219E100;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_219E100:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219E1A8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_219E1A8;
            }
            t2 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t2 == 0) {
                x0 = t2;
                goto L_219E1A8;
            }
            if (x20 == 0) {
                x0 = t2;
                goto L_219E1A8;
            }
            UnityEngine.UI.Toggle.SetIsOnWithoutNotify(x20, MEM8(t2 + 0x28));
            if (MEM8(x22 + 0x7FB) != 0) {
                x19 = this.PermadeathEnabledToggle;
                goto L_219E154;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            x19 = this.PermadeathEnabledToggle;
            L_219E154:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_219E168;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_219E168:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219E1A8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_219E1A8;
            }
            t3 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t3 == 0) {
                x0 = t3;
                goto L_219E1A8;
            }
            if (x19 == 0) {
                x0 = t3;
                goto L_219E1A8;
            }
            UnityEngine.UI.Toggle.SetIsOnWithoutNotify(x19, MEM8(t3 + 0x24)); // tail call
            return;
            L_219E1A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219E1AC Offset: 0x219E1AC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
