// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1676
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class UnstableWormholeSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float MinTimeBeforeDestinationChange; // 0x18
        public float MaxTimeBeforeDestinationChange; // 0x1C

        // ---- Methods ----

        // RVA: 0x202638C Offset: 0x202638C
        public void .ctor()
        {
            this.MinTimeBeforeDestinationChange = *(0x2B43B38);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
