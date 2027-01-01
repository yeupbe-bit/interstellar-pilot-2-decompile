// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1645
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class AsteroidRespawnSettings : MonoBehaviour
    {
        // ---- Fields ----
        public double MinTimeBeforeAsteroidRespawnUpper; // 0x18
        public double MinTimeBeforeAsteroidRespawnLower; // 0x20
        public float SectorRespawnCooldownTimeLower; // 0x28
        public float SectorRespawnCooldownTimeUpper; // 0x2C

        // ---- Methods ----

        // RVA: 0x2025CAC Offset: 0x2025CAC
        public void .ctor()
        {
            this.MinTimeBeforeAsteroidRespawnUpper = f1;
            this.SectorRespawnCooldownTimeLower = *(0x2B43AC0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
