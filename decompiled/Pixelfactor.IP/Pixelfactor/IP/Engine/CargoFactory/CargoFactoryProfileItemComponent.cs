// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CargoFactory
// TypeDefIndex: 2269
// ============================================================================
namespace Pixelfactor.IP.Engine.CargoFactory
{
    public class CargoFactoryProfileItemComponent
    {
        // ---- Fields ----
        public CargoClass CargoClass; // 0x10
        public int Quantity; // 0x18
        public float QuantityWeighting; // 0x1C

        // ---- Methods ----

        // RVA: 0x2145F58 Offset: 0x2145F58
        public void .ctor()
        {
            this.Quantity = 0x3f80;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
