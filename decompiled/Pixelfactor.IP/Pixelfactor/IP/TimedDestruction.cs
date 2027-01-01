// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 54
// ============================================================================
namespace Pixelfactor.IP
{
    public class TimedDestruction : MonoBehaviour
    {
        // ---- Fields ----
        public float Timeout; // 0x18
        public bool DetachChildren; // 0x1C

        // ---- Methods ----

        // RVA: 0x1D6F3A0 Offset: 0x1D6F3A0
        private void Awake()
        {
            if ((*(0x3B09CFC) & 1) != 0) {
                x19 = this;
                x20 = &slot("DestroyNow" /* string literal */);
                goto L_1D6F3D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT("DestroyNow" /* string literal */);
            *(0x3B09CFC) = 1;
            x20 = &slot("DestroyNow" /* string literal */);
            L_1D6F3D4:
            UnityEngine.MonoBehaviour.Invoke(this, MEM64(x20), 0); // tail call
            return;
        }

        // RVA: 0x1D6F3F0 Offset: 0x1D6F3F0
        private void DestroyNow()
        {
            if ((*(0x3B09CFD) & 1) != 0) {
                x19 = this;
                goto L_1D6F41C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CFD) = 1;
            L_1D6F41C:
            if (this.DetachChildren == 0) goto L_1D6F43C;
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D6F47C;
            }
            UnityEngine.Transform.DetachChildren(t1);
            L_1D6F43C:
            t2 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                goto L_1D6F468;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            L_1D6F468:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
            L_1D6F47C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6F480 Offset: 0x1D6F480
        public void .ctor()
        {
            this.Timeout = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
