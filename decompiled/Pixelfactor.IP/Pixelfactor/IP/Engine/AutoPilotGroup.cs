// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1288
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class AutoPilotGroup : MonoBehaviour
    {
        // ---- Fields ----
        private Fleet fleet; // 0x18

        // ---- Methods ----

        // RVA: 0x1F758F4 Offset: 0x1F758F4
        private void Awake()
        {
            if ((*(0x3B0AF35) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Fleet>()));
                goto L_1F75928;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Fleet>()));
            *(0x3B0AF35) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Fleet>()));
            L_1F75928:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.fleet = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1); // tail call
            return;
        }

        // RVA: 0x1F7594C Offset: 0x1F7594C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
