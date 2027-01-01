// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1474
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class CreateShipsSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float BanditsRpUsedOnNewGamePower; // 0x18
        public float FactionsMinRpUsedOnNewGame; // 0x1C
        public float FactionsMaxRpUsedOnNewGame; // 0x20
        public float FactionsRpUsedOnNewGamePower; // 0x24
        public bool SeedOnlyAvailableShips; // 0x28

        // ---- Methods ----

        // RVA: 0x1FF5634 Offset: 0x1FF5634
        public void .ctor()
        {
            this.BanditsRpUsedOnNewGamePower = *(0x2B435B0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
