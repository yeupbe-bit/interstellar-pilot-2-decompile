// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Intel
// TypeDefIndex: 1912
// ============================================================================
namespace Pixelfactor.IP.Engine.Intel
{
    public class SectorIntelSettings : MonoBehaviour
    {
        // ---- Fields ----
        public int BuyIntelCostPerTurret; // 0x18
        public int BuyIntelCostPerStation; // 0x1C
        public int BuyIntelCostPerAsteroid; // 0x20
        public int BuyIntelCostPerWormhole; // 0x24
        public int BuyIntelCostMiscCost; // 0x28

        // ---- Methods ----

        // RVA: 0x20BFA38 Offset: 0x20BFA38
        public void .ctor()
        {
            this.BuyIntelCostMiscCost = 0x64;
            this.BuyIntelCostPerTurret = *(0x2B44600);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
