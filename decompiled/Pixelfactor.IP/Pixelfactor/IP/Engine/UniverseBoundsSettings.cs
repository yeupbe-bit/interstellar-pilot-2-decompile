// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1238
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UniverseBoundsSettings : MonoBehaviour
    {
        // ---- Fields ----
        public int SectorSize; // 0x18
        public float MaxUnitDistanceFromOriginLowerBound; // 0x1C
        public float MaxUnitDistanceFromOriginUpperBound; // 0x20

        // ---- Methods ----

        // RVA: 0x1F69390 Offset: 0x1F69390
        public float get_SectorSizeOverTwo()
        {
            return this;
        }

        // RVA: 0x1F693A4 Offset: 0x1F693A4
        public void .ctor()
        {
            this.SectorSize = 0x3e80;
            this.MaxUnitDistanceFromOriginLowerBound = *(0x2B42B68);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
