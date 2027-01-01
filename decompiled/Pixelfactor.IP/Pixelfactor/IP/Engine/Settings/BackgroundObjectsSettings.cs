// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1648
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class BackgroundObjectsSettings : MonoBehaviour
    {
        // ---- Fields ----
        public bool Enabled; // 0x18
        public float GeneralBackgroundObjectScale; // 0x1C
        public float BackgroundPlanetScale; // 0x20
        public float BackgroundPlanetMapDistanceToActualDistance; // 0x24
        public float BackgroundObjectMaxRenderDistance; // 0x28
        public float BackPlanetUnitPositionScaleFactor; // 0x2C
        public bool CreateDistantMoons; // 0x30
        public bool CreateDistanceAsteroidFields; // 0x31
        public int BackgroundObjectPlanetMaxJumpDistance; // 0x34
        public int BackgroundObjectAsteroidClusterMaxJumpDistance; // 0x38
        public float BackgroundAsteroidClusterScaleMultiplier; // 0x3C
        public float BackgroundAsteroidClusterRandomYPositionMultiplier; // 0x40

        // ---- Methods ----

        // RVA: 0x2025D04 Offset: 0x2025D04
        public void .ctor()
        {
            this.BackPlanetUnitPositionScaleFactor = 0x3c23;
            this.GeneralBackgroundObjectScale = *(0x2B43B60);
            this.BackgroundObjectPlanetMaxJumpDistance = *(0x2B3FF48);
            this.BackgroundAsteroidClusterScaleMultiplier = *(0x2B43AD0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
