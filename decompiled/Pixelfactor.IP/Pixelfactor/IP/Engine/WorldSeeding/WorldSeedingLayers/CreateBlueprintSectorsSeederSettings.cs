// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1455
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class CreateBlueprintSectorsSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public Wormhole JumpGatePrefab; // 0x18
        public float SectorMapPositionScaleFudge; // 0x20
        public List<Sector> SectorPrefabs; // 0x28
        public SectorLightingSettings SectorLightingSettings; // 0x30

        // ---- Methods ----

        // RVA: 0x1FEDDC4 Offset: 0x1FEDDC4
        public void .ctor()
        {
            this.SectorMapPositionScaleFudge = 0x40000000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
