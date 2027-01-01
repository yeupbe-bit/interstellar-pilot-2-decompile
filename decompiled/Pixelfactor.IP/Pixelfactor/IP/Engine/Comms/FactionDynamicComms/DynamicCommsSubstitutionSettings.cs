// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms
// TypeDefIndex: 2233
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms
{
    public class DynamicCommsSubstitutionSettings : MonoBehaviour
    {
        // ---- Fields ----
        public string PlayerName; // 0x18
        public string PlayerTitle; // 0x20
        public string WeOrI; // 0x28

        // ---- Methods ----

        // RVA: 0x2138208 Offset: 0x2138208
        public void .ctor()
        {
            if ((*(0x3B0BE7A) & 1) != 0) {
                x19 = this;
                x20 = &slot("#WeOrI#" /* string literal */);
                x21 = &slot("#PlayerTitle#" /* string literal */);
                x23 = &slot("#PlayerName#" /* string literal */);
                goto L_2138268;
            }
            IL2CPP_RUNTIME_CLASS_INIT("#WeOrI#" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("#PlayerName#" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("#PlayerTitle#" /* string literal */);
            *(0x3B0BE7A) = 1;
            x20 = &slot("#WeOrI#" /* string literal */);
            x21 = &slot("#PlayerTitle#" /* string literal */);
            x23 = &slot("#PlayerName#" /* string literal */);
            L_2138268:
            this.PlayerName = MEM64(x23);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(x23));
            this.PlayerTitle = MEM64(x21);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(x21));
            this.WeOrI = MEM64(x20);
            IL2CPP_WRITE_BARRIER((this + 0x28), MEM64(x20));
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
