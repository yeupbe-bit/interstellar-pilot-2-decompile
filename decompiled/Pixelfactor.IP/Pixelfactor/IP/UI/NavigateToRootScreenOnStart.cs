// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 188
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class NavigateToRootScreenOnStart : MonoBehaviour
    {
        // ---- Fields ----
        private ScreenBase screen; // 0x18

        // ---- Methods ----

        // RVA: 0x1F901E0 Offset: 0x1F901E0
        private void Awake()
        {
            if ((*(0x3B0B038) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<ScreenBase>()));
                goto L_1F90214;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ScreenBase>()));
            *(0x3B0B038) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<ScreenBase>()));
            L_1F90214:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.screen = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1); // tail call
            return;
        }

        // RVA: 0x1F90238 Offset: 0x1F90238
        private void Update()
        {
            if ((*(0x3B0B039) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F9027C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            *(0x3B0B039) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F9027C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.screen;
                goto L_1F90290;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.screen;
            L_1F90290:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F90368;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator) + 0xB8));
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
                goto L_1F902C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator) + 0xB8));
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            L_1F902C8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F90368;
            if (MEM64(MEM64(MEM64(x23) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8));
                goto L_1F90378;
            }
            t3 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_RootScreen(MEM64(MEM64(MEM64(x23) + 0xB8)));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.screen;
                x21 = t3;
                goto L_1F90310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.screen;
            x21 = t3;
            L_1F90310:
            t4 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t4 & 1) == 0) goto L_1F90368;
            if (MEM64(MEM64(MEM64(x23) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8));
                goto L_1F90378;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToRootScreen(MEM64(MEM64(MEM64(x23) + 0xB8)), this.screen);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F90350;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F90350:
            UnityEngine.Object.Destroy(this); // tail call
            return;
            L_1F90368:
            return;
            L_1F90378:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9037C Offset: 0x1F9037C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
