// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 278
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class TestMenuLoader : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x20B03C0 Offset: 0x20B03C0
        private void OnGUI()
        {
            if ((*(0x3B0B99B) & 1) != 0) {
                x19 = &slot(typeof(UnityEngine.GUI));
                goto L_20B0418;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GUI));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.SceneManagement.SceneManager));
            IL2CPP_RUNTIME_CLASS_INIT("Testing" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("game_scene" /* string literal */);
            *(0x3B0B99B) = 1;
            x19 = &slot(typeof(UnityEngine.GUI));
            L_20B0418:
            local_0 = 0;
            local_8 = 0;
            UnityEngine.Rect.ctor(sp, 0, x2, x3, x4);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x20 = &slot("Testing" /* string literal */);
                goto L_20B0458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x20 = &slot("Testing" /* string literal */);
            L_20B0458:
            t1 = UnityEngine.GUI.Button(MEM64(x20), 0);
            if ((t1 & 1) == 0) goto L_20B04A0;
            if (MEM32(typeof(UnityEngine.SceneManagement.SceneManager) + 0xE0) != 0) {
                x19 = &slot("game_scene" /* string literal */);
                goto L_20B0490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.SceneManagement.SceneManager));
            x19 = &slot("game_scene" /* string literal */);
            L_20B0490:
            UnityEngine.SceneManagement.SceneManager.LoadScene(MEM64(x19), 0);
            L_20B04A0:
            return;
        }

        // RVA: 0x20B04B0 Offset: 0x20B04B0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
