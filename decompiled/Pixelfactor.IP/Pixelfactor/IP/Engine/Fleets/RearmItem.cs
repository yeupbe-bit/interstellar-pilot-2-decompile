// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets
// TypeDefIndex: 1795
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets
{
    public struct RearmItem
    {
        // ---- Fields ----
        public CargoClass CargoClass; // 0x0
        public int RequiredQuantity; // 0x8

        // ---- Methods ----

        // RVA: 0x20809F4 Offset: 0x20809F4
        public void .ctor(CargoClass cargoClass, int requiredQuantity)
        {
            this.CargoClass = cargoClass;
            this.RequiredQuantity = 0;
            IL2CPP_WRITE_BARRIER(this, cargoClass);
            this.RequiredQuantity = requiredQuantity;
            return;
        }
    }
}
