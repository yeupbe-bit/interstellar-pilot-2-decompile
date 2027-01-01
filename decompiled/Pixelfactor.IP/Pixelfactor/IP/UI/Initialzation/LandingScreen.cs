// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Initialzation
// TypeDefIndex: 883
// ============================================================================
namespace Pixelfactor.IP.UI.Initialzation
{
    public class LandingScreen : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1EB20EC Offset: 0x1EB20EC
        private void Update()
        {
            if ((*(0x3B0A76F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EB2148;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.SceneManagement.SceneManager));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ScreenNames));
            *(0x3B0A76F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EB2148:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EB2158;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EB2158:
            if (*(0x3B07B16) != 0) goto L_1EB2178;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1EB2178:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EB2194;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EB2194:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EB21B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1EB21B0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EB22A8;
            if (*(0x3B067FC) != 0) {
                x22 = 0x3b06000;
                goto L_1EB21E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x22 = 0x3b06000;
            L_1EB21E4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                x23 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_1EB2208;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            x23 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            L_1EB2208:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1EB22A8;
            if (MEM8(x22 + 0x7FC) != 0) {
                x0 = t2;
                goto L_1EB2238;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x22 + 0x7FC) = 1;
            L_1EB2238:
            if (MEM64(MEM64(MEM64(x23) + 0xB8)) == 0) goto L_1EB22E8;
            if (MEM8(MEM64(MEM64(MEM64(x23) + 0xB8)) + 0x68) == 0) goto L_1EB22A8;
            t3 = Pixelfactor.IP.UI.Initialzation.LandingScreen.ShouldShowScaleScreen(x0);
            if ((t3 & 1) == 0) goto L_1EB22B8;
            if (MEM32(typeof(Pixelfactor.IP.ScreenNames) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.ScreenNames);
                x20 = &slot(typeof(UnityEngine.SceneManagement.SceneManager));
                goto L_1EB227C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.ScreenNames));
            x0 = typeof(Pixelfactor.IP.ScreenNames);
            x20 = &slot(typeof(UnityEngine.SceneManagement.SceneManager));
            L_1EB227C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0xD0);
                goto L_1EB2298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0xD0);
            L_1EB2298:
            UnityEngine.SceneManagement.SceneManager.LoadScene(x20);
            goto L_1EB22C0;
            L_1EB22A8:
            return;
            L_1EB22B8:
            Pixelfactor.IP.UI.UI.QuitToMainMenu();
            L_1EB22C0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EB22D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EB22D0:
            UnityEngine.Object.Destroy(this); // tail call
            return;
            L_1EB22E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB2380 Offset: 0x1EB2380
        private static void EntryPoint()
        {
            Pixelfactor.IP.UI.UI.QuitToMainMenu(); // tail call
            return;
        }

        // RVA: 0x1EB2388 Offset: 0x1EB2388
        private static string GetArg(string name)
        {
            t1 = System.Environment.GetCommandLineArgs();
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB2428;
            }
            if (MEM64(t1 + 0x18) < 1) goto L_1EB23FC;
            x0 = t1;
            x19 = t1;
            x20 = name;
            x21 = 0;
            x8 = (MEM64(t1 + 0x18) & 0xffffffff);
            L_1EB23B8:
            if (x21 >= x8) goto L_1EB2424;
            t2 = System.String.op_Equality(MEM64((x19 + x21) + 0x20), name);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1EB23EC;
            }
            if ((x21 + 1) >= MEM64(x19 + 0x18)) {
                x0 = t2;
                x21 = (x21 + 1);
                goto L_1EB23F0;
            }
            x0 = t2;
            x21 = (x21 + 1);
            x8 = MEM64(x19 + 0x18);
            goto L_1EB2404;
            L_1EB23EC:
            x21 = (x21 + 1);
            L_1EB23F0:
            if (x21 < MEM32(x19 + 0x18)) {
                x8 = MEM32(x19 + 0x18);
                goto L_1EB23B8;
            }
            L_1EB23FC:
            x0 = 0;
            goto L_1EB2418;
            L_1EB2404:
            if (x21 >= x8) goto L_1EB2424;
            x0 = MEM64((x19 + (x21 << 32)) + 0x20);
            L_1EB2418:
            return x0;
            L_1EB2424:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EB2428:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB22EC Offset: 0x1EB22EC
        public bool ShouldShowScaleScreen()
        {
            if ((*(0x3B0A770) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EB231C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A770) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EB231C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EB232C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EB232C:
            if (*(0x3B07B16) != 0) goto L_1EB234C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1EB234C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EB2360;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EB2360:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EB237C;
            return MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x180);
            L_1EB237C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB242C Offset: 0x1EB242C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
