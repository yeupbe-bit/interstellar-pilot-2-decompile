// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1326
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class AutoPilot : MonoBehaviour
    {
        // ---- Fields ----
        private NpcPilot controller; // 0x18

        // ---- Methods ----

        // RVA: 0x1FAE830 Offset: 0x1FAE830
        private void Awake()
        {
            if ((*(0x3B0B18C) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<NpcPilot>()));
                goto L_1FAE864;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<NpcPilot>()));
            *(0x3B0B18C) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<NpcPilot>()));
            L_1FAE864:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.controller = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1); // tail call
            return;
        }

        // RVA: 0x1FAE888 Offset: 0x1FAE888
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
