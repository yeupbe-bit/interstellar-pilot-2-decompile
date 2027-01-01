// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 18
// ============================================================================
namespace Pixelfactor.IP
{
    public class DontDestroyOnLoad : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1D68DCC Offset: 0x1D68DCC
        private void Awake()
        {
            if ((*(0x3B09CBF) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D68E00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CBF) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D68E00:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1D68E24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1D68E24:
            UnityEngine.Object.DontDestroyOnLoad(x19); // tail call
            return;
        }

        // RVA: 0x1D68E38 Offset: 0x1D68E38
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
