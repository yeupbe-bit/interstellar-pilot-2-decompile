// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1105
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class GameCombatDifficultyLevel : MonoBehaviour
    {
        // ---- Fields ----
        public string Name; // 0x18
        public float PlayerDamageReceivedMultiplier; // 0x20
        public float PlayerDamageDealtMultiplier; // 0x24

        // ---- Methods ----

        // RVA: 0x1F1609C Offset: 0x1F1609C
        public void Apply(EngineASX engine)
        {
            return;
        }

        // RVA: 0x1F160A0 Offset: 0x1F160A0
        public void .ctor()
        {
            if ((*(0x3B0AB2B) & 1) != 0) {
                x19 = this;
                x21 = &slot("Normal" /* string literal */);
                goto L_1F160D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Normal" /* string literal */);
            *(0x3B0AB2B) = 1;
            x21 = &slot("Normal" /* string literal */);
            L_1F160D4:
            this.Name = MEM64(x21);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(x21));
            this.PlayerDamageReceivedMultiplier = *(0x2B41778);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
