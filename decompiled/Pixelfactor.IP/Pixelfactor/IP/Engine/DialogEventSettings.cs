// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1265
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class DialogEventSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float CollisionEventMinImpulseMagnitude; // 0x18
        public float CollisionEventMaxDotVector; // 0x1C

        // ---- Methods ----

        // RVA: 0x1F703FC Offset: 0x1F703FC
        public void .ctor()
        {
            this.CollisionEventMinImpulseMagnitude = *(0x2B42B80);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
