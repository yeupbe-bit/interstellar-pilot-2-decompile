// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldPopulation
// TypeDefIndex: 1567
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldPopulation
{
    public class WorldPopulatorSectorType : MonoBehaviour
    {
        // ---- Fields ----
        public SectorType SectorType; // 0x18
        public float Weighting; // 0x1C

        // ---- Methods ----

        // RVA: 0x2012FDC Offset: 0x2012FDC
        public void .ctor()
        {
            this.Weighting = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
