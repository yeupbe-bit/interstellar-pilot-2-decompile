// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1352
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class DestroyOnScreenTouch : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1FC0154 Offset: 0x1FC0154
        public void Update()
        {
            if ((*(0x3B0B22F) & 1) != 0) {
                x19 = this;
                goto L_1FC0180;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B22F) = 1;
            L_1FC0180:
            t1 = UnityEngine.Input.GetMouseButton(0);
            if ((t1 & 1) != 0) goto L_1FC01A0;
            t2 = UnityEngine.Input.get_touchCount();
            if (t2 < 1) goto L_1FC01E0;
            L_1FC01A0:
            t3 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t3;
                goto L_1FC01CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t3;
            L_1FC01CC:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
            L_1FC01E0:
            return;
        }

        // RVA: 0x1FC01EC Offset: 0x1FC01EC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
