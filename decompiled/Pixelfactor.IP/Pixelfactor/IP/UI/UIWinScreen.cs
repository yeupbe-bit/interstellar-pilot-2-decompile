// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 303
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class UIWinScreen : ScreenBase
    {
        // ---- Methods ----

        // RVA: 0x20B8D9C Offset: 0x20B8D9C
        public override bool ForceShowBackButton()
        {
            return 1;
        }

        // RVA: 0x20B8DA4 Offset: 0x20B8DA4
        protected override bool onNavigatingBack()
        {
            if ((*(0x3B0B9EE) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20B8DEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.SceneManagement.SceneManager));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ScreenNames));
            *(0x3B0B9EE) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20B8DEC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20B8DFC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20B8DFC:
            if (*(0x3B07B16) != 0) goto L_20B8E1C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20B8E1C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20B8E30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20B8E30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20B8EA0;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x28C) = 0;
            if (MEM32(typeof(Pixelfactor.IP.ScreenNames) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.ScreenNames);
                x19 = &slot(typeof(UnityEngine.SceneManagement.SceneManager));
                goto L_20B8E64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.ScreenNames));
            x0 = typeof(Pixelfactor.IP.ScreenNames);
            x19 = &slot(typeof(UnityEngine.SceneManagement.SceneManager));
            L_20B8E64:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0xE0);
                goto L_20B8E80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0xE0);
            L_20B8E80:
            UnityEngine.SceneManagement.SceneManager.LoadScene(x19, 0);
            return 0;
            L_20B8EA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B8EA4 Offset: 0x20B8EA4
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
