// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1652
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class DamageFlashSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float FlashDuration; // 0x18
        public float FlashRate; // 0x1C
        public float FlashSineValue; // 0x20
        public Color FlashColor; // 0x24

        // ---- Methods ----

        // RVA: 0x2025EB0 Offset: 0x2025EB0
        public void .ctor()
        {
            MEM64(this + 0x28) = 0x3c80;
            this.FlashDuration = *(0x2B43BB0);
            MEM32(this + 0x30) = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
