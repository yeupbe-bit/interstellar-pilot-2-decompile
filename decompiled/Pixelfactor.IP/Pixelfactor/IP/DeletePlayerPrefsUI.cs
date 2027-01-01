// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 15
// ============================================================================
namespace Pixelfactor.IP
{
    public class DeletePlayerPrefsUI : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1D68A40 Offset: 0x1D68A40
        public void OnGUI()
        {
            if ((*(0x3B09CBB) & 1) != 0) {
                x19 = &slot(typeof(UnityEngine.GUI));
                goto L_1D68A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GUI));
            IL2CPP_RUNTIME_CLASS_INIT("Delete Em!" /* string literal */);
            *(0x3B09CBB) = 1;
            x19 = &slot(typeof(UnityEngine.GUI));
            L_1D68A80:
            local_0 = 0;
            local_8 = 0;
            UnityEngine.Rect.ctor(sp, 0, x2, x3, x4);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x20 = &slot("Delete Em!" /* string literal */);
                goto L_1D68AC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x20 = &slot("Delete Em!" /* string literal */);
            L_1D68AC0:
            t1 = UnityEngine.GUI.Button(MEM64(x20), 0);
            if ((t1 & 1) == 0) goto L_1D68AE8;
            UnityEngine.PlayerPrefs.DeleteAll();
            UnityEngine.PlayerPrefs.Save();
            L_1D68AE8:
            return;
        }

        // RVA: 0x1D68AF8 Offset: 0x1D68AF8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
