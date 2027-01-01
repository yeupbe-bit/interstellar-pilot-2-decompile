// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1179
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class Moon : MonoBehaviour
    {
        // ---- Fields ----
        public Unit OrbitingAroundUnit; // 0x18
        public Vector3 OffsetFromPlanet; // 0x20

        // ---- Methods ----

        // RVA: 0x1F3EE88 Offset: 0x1F3EE88
        public void .ctor()
        {
            this.OffsetFromPlanet = 0;
            MEM32(this + 0x28) = 0;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
