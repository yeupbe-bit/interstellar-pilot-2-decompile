// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveObjectives
// TypeDefIndex: 1851
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveObjectives
{
    public struct CollectCargoSearchOperationItem
    {
        // ---- Fields ----
        public Unit CargoUnit; // 0x0

        // ---- Methods ----

        // RVA: 0x20878F4 Offset: 0x20878F4
        public void .ctor(Unit cargoUnit)
        {
            this.CargoUnit = cargoUnit;
            IL2CPP_WRITE_BARRIER(this, cargoUnit); // tail call
            return;
        }
    }
}
