// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1487
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class FactionRecacheValidTraderTargetSeeder : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1FFB1B4 Offset: 0x1FFB1B4
        public void SeedLayer(WorldBase world)
        {
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.PopulateFactionValidTraderTargets(); // tail call
            return;
        }

        // RVA: 0x1FFB1BC Offset: 0x1FFB1BC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
