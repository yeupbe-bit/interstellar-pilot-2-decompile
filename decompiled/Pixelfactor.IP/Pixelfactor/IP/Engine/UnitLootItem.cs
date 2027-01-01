// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1223
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitLootItem
    {
        // ---- Fields ----
        public CargoClass CargoClass; // 0x10
        public int MaxQuantity; // 0x18
        public int MinQuantity; // 0x1C
        public float SpawnProbability; // 0x20
        public float SpawnQuantityBias; // 0x24

        // ---- Methods ----

        // RVA: 0x1F63448 Offset: 0x1F63448
        public void .ctor()
        {
            this.MaxQuantity = f0;
            this.SpawnProbability = ?;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
