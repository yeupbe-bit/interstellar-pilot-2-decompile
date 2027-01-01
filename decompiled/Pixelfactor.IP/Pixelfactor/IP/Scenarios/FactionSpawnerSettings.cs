// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios
// TypeDefIndex: 987
// ============================================================================
namespace Pixelfactor.IP.Scenarios
{
    public class FactionSpawnerSettings : MonoBehaviour
    {
        // ---- Fields ----
        public UnitClass RefineryUnitClass; // 0x18
        public float TimeBetweenFactionSpawns; // 0x20
        public float TimeBetweenMinorFactionSpawns; // 0x24
        public FactionSpawnerSpawnType[] FactionTypes; // 0x28

        // ---- Methods ----

        // RVA: 0x1ED6018 Offset: 0x1ED6018
        public void .ctor()
        {
            this.TimeBetweenFactionSpawns = *(0x2B42338);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
