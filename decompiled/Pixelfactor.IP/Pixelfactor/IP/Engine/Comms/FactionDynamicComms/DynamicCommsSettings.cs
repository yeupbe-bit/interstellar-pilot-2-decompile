// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms
// TypeDefIndex: 2230
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms
{
    public class DynamicCommsSettings : MonoBehaviour
    {
        // ---- Fields ----
        public DynamicCommsSubstitutionSettings DynamicCommsSubstitutionSettings; // 0x18
        public List<DynamicCommsProfile> WelcomeMessageProfiles; // 0x20
        public List<DynamicCommsProfile> RepeatWelcomeMessageProfiles; // 0x28

        // ---- Methods ----

        // RVA: 0x2137C20 Offset: 0x2137C20
        public void .ctor()
        {
            if ((*(0x3B0BE74) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<DynamicCommsProfile>));
                goto L_2137C64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DynamicCommsProfile>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<DynamicCommsProfile>));
            *(0x3B0BE74) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<DynamicCommsProfile>));
            L_2137C64:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2137CD4;
            System.Collections.Generic.List<object>.ctor(x0);
            this.WelcomeMessageProfiles = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2137CD4;
            System.Collections.Generic.List<object>.ctor(x0);
            this.RepeatWelcomeMessageProfiles = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2137CD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
