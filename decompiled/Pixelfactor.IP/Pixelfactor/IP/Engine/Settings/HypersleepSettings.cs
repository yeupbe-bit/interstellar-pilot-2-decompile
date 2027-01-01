// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1661
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class HypersleepSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float DefaultTimeMultiplier; // 0x18
        public float TimeMultiplierChangeRate; // 0x1C
        public List<HypersleepTimescaleSetting> TimescaleSettings; // 0x20

        // ---- Methods ----

        // RVA: 0x2026154 Offset: 0x2026154
        public void .ctor()
        {
            this.DefaultTimeMultiplier = *(0x2B424B8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
