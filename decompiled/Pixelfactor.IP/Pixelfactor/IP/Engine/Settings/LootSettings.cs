// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1664
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class LootSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float ShipDropCargoProbability; // 0x18
        public float ShipLootProbability; // 0x1C

        // ---- Methods ----

        // RVA: 0x20261A0 Offset: 0x20261A0
        public void .ctor()
        {
            this.ShipDropCargoProbability = *(0x2B43B20);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
