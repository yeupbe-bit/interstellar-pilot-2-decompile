// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms
// TypeDefIndex: 2227
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms
{
    public class DynamicCommsProfile : MonoBehaviour
    {
        // ---- Fields ----
        public Neutrality Neutrality; // 0x18
        public DynamicCommsProfileOpinion Opinion; // 0x1C
        public List<string> Messages; // 0x20

        // ---- Methods ----

        // RVA: 0x21376BC Offset: 0x21376BC
        public void .ctor()
        {
            if ((*(0x3B0BE71) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<string>));
                goto L_21376FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<string>));
            *(0x3B0BE71) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<string>));
            L_21376FC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2137740;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Messages = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2137740:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
