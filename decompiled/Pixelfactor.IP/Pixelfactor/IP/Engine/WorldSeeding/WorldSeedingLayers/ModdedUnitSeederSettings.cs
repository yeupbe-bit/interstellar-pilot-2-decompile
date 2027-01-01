// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1492
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class ModdedUnitSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public bool ModStations; // 0x18
        public bool ModShips; // 0x19
        public float ProbabilityOfModdedShip; // 0x1C
        public float ProbabilityOfModdedStation; // 0x20
        public float ProbabilityOfModdedTurret; // 0x24
        public float ProbabilityOfModdedMisc; // 0x28
        public float MinCargoLoadoutMultiplier; // 0x2C
        public float MaxCargoLoadoutMultiplier; // 0x30
        public bool ModEquipmentBay; // 0x34
        public bool AllowDowngrade; // 0x35

        // ---- Methods ----

        // RVA: 0x1FFD2AC Offset: 0x1FFD2AC
        public void .ctor()
        {
            this.ModStations = 0x101;
            this.ProbabilityOfModdedShip = *(0x2B435F0);
            this.MinCargoLoadoutMultiplier = 0x4020;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
