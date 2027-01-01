// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1278
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class FactionDiscoverySeedSettings : MonoBehaviour
    {
        // ---- Fields ----
        public int MaxDiscoveryDistance; // 0x18
        public int MinWormholeDiscoveryDistance; // 0x1C
        public float ProbabilityOfDiscoveringOtherFaction; // 0x20
        public float AsteroidProbability; // 0x24
        public float StationProbability; // 0x28
        public float CargoProbability; // 0x2C
        public float WormholeProbability; // 0x30

        // ---- Methods ----

        // RVA: 0x1F7236C Offset: 0x1F7236C
        public void .ctor()
        {
            this.MaxDiscoveryDistance = *(0x2B42B88);
            this.ProbabilityOfDiscoveringOtherFaction = *(0x2B42BB0);
            this.WormholeProbability = 0x3f4c;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
