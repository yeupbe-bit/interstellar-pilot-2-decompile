// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1356
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class PoolableObject : MonoBehaviour
    {
        // ---- Fields ----
        public int PrefabId; // 0x18

        // ---- Methods ----

        // RVA: 0x1FC15C0 Offset: 0x1FC15C0
        public void .ctor()
        {
            this.PrefabId = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
