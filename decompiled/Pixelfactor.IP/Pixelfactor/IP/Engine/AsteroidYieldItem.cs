// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1161
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class AsteroidYieldItem : IWeighted
    {
        // ---- Fields ----
        private CargoClass cargoClass; // 0x10
        private float weight; // 0x18

        // ---- Methods ----

        // RVA: 0x1F36E5C Offset: 0x1F36E5C
        public CargoClass get_CargoClass()
        {
            return this.cargoClass;
        }

        // RVA: 0x1F36E64 Offset: 0x1F36E64
        public void set_CargoClass(CargoClass value)
        {
            this.cargoClass = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1F36E6C Offset: 0x1F36E6C
        public float get_Weight()
        {
            return this;
        }

        // RVA: 0x1F36E74 Offset: 0x1F36E74
        public void set_Weight(float value)
        {
            this.weight = f0;
            return;
        }

        // RVA: 0x1F36E7C Offset: 0x1F36E7C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
