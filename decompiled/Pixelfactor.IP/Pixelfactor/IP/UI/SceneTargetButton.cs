// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 219
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class SceneTargetButton : MonoBehaviour
    {
        // ---- Fields ----
        public string TargetScene; // 0x18

        // ---- Methods ----

        // RVA: 0x1F9F18C Offset: 0x1F9F18C
        private void OnClick()
        {
            if ((*(0x3B0B0C5) & 1) != 0) {
                x19 = this;
                goto L_1F9F1B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.SceneManagement.SceneManager));
            *(0x3B0B0C5) = 1;
            L_1F9F1B8:
            t1 = System.String.IsNullOrEmpty(this.TargetScene);
            if ((t1 & 1) == 0) goto L_1F9F1D4;
            return;
            L_1F9F1D4:
            if (MEM32(typeof(UnityEngine.SceneManagement.SceneManager) + 0xE0) != 0) {
                x19 = this.TargetScene;
                goto L_1F9F1F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.SceneManagement.SceneManager));
            x19 = this.TargetScene;
            L_1F9F1F0:
            UnityEngine.SceneManagement.SceneManager.LoadScene(x19, 0); // tail call
            return;
        }

        // RVA: 0x1F9F208 Offset: 0x1F9F208
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
