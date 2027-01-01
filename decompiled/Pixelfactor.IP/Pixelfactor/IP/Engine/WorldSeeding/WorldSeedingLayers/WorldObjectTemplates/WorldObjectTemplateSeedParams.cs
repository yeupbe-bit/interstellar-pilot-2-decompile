// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldObjectTemplates
// TypeDefIndex: 1512
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldObjectTemplates
{
    public class WorldObjectTemplateSeedParams : MonoBehaviour
    {
        // ---- Fields ----
        public bool DontSpawnWhenFactionSeedingDisabled; // 0x18
        public bool DiscoverOtherFactions; // 0x19
        public bool SeedOpinionsWithOtherFactions; // 0x1A

        // ---- Methods ----

        // RVA: 0x2005408 Offset: 0x2005408
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
