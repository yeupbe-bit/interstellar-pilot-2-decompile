// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1322
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class MissionStage : MonoBehaviour
    {
        // ---- Fields ----
        public bool CompletesMission; // 0x18
        public string JournalEntry; // 0x20
        public bool MissionSuccess; // 0x28

        // ---- Methods ----

        // RVA: 0x1FAC66C Offset: 0x1FAC66C
        public void AutoNameGameObject()
        {
            if ((*(0x3B0B17F) & 1) != 0) {
                x19 = this;
                x21 = &slot("MissionStage" /* string literal */);
                goto L_1FAC6A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT("MissionStage" /* string literal */);
            *(0x3B0B17F) = 1;
            x21 = &slot("MissionStage" /* string literal */);
            L_1FAC6A0:
            UnityEngine.Object.set_name(this, MEM64(x21)); // tail call
            return;
        }

        // RVA: 0x1FAC6B8 Offset: 0x1FAC6B8
        public void .ctor()
        {
            this.MissionSuccess = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
