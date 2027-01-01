// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Mercenaries
// TypeDefIndex: 1025
// ============================================================================
namespace Pixelfactor.IP.Mercenaries
{
    public class MercenaryHireDurationSetting : MonoBehaviour
    {
        // ---- Fields ----
        public string DisplayText; // 0x18
        public float NumHours; // 0x20

        // ---- Methods ----

        // RVA: 0x1F02F18 Offset: 0x1F02F18
        public void .ctor()
        {
            if ((*(0x3B0AAA3) & 1) != 0) {
                x19 = this;
                x21 = &slot("1 Hour" /* string literal */);
                goto L_1F02F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("1 Hour" /* string literal */);
            *(0x3B0AAA3) = 1;
            x21 = &slot("1 Hour" /* string literal */);
            L_1F02F4C:
            this.DisplayText = MEM64(x21);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(x21));
            this.NumHours = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
