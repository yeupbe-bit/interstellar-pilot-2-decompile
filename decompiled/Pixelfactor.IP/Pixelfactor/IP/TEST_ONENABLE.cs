// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 52
// ============================================================================
namespace Pixelfactor.IP
{
    public class TEST_ONENABLE : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1D6F290 Offset: 0x1D6F290
        private void OnEnable()
        {
            if ((*(0x3B09CFB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Debug));
                goto L_1D6F2D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("Foo" /* string literal */);
            *(0x3B09CFB) = 1;
            x20 = &slot(typeof(UnityEngine.Debug));
            L_1D6F2D0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("Foo" /* string literal */);
                goto L_1D6F2E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("Foo" /* string literal */);
            L_1D6F2E8:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
        }

        // RVA: 0x1D6F300 Offset: 0x1D6F300
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
