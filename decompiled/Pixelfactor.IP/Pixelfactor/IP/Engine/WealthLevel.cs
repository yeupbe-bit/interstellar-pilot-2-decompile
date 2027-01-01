// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1240
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class WealthLevel : MonoBehaviour
    {
        // ---- Fields ----
        public int CreditLimit; // 0x18
        public string Description; // 0x20

        // ---- Methods ----

        // RVA: 0x1F693C8 Offset: 0x1F693C8
        public void .ctor()
        {
            if ((*(0x3B0AEA7) & 1) != 0) {
                x19 = this;
                x21 = &slot("" /* string literal */);
                goto L_1F693FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B0AEA7) = 1;
            x21 = &slot("" /* string literal */);
            L_1F693FC:
            this.Description = MEM64(x21);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(x21));
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
