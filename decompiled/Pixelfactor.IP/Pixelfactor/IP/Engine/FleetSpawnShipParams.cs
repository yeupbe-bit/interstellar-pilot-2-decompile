// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1300
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class FleetSpawnShipParams
    {
        // ---- Fields ----
        public Person PilotPrefab; // 0x10
        public string ShipName; // 0x18
        public UnitClass UnitClass; // 0x20
        public bool AddCargoLoadout; // 0x28

        // ---- Methods ----

        // RVA: 0x1FA69C0 Offset: 0x1FA69C0
        public void .ctor()
        {
            this.AddCargoLoadout = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
