// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1378
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class DebugSettings : MonoBehaviour
    {
        // ---- Fields ----
        public bool DamageEnabled; // 0x18
        public bool FleetTargettingEnabled; // 0x19
        public bool FleetlessNpcTargettingEnabled; // 0x1A
        public bool NpcTargettingEnabled; // 0x1B
        public bool AIGroupAutoObjectiveAssignEnabled; // 0x1C
        public bool FactionAIUpdateEnabled; // 0x1D
        public bool FactionUpdateEnabled; // 0x1E
        public bool CountermeasureDisruptionEnabled; // 0x1F
        public bool CountermeasureFindDisruptedMissile; // 0x20
        public bool IgnoreDockingDistance; // 0x21
        public bool ShieldsEnabled; // 0x22
        public bool DisableDetectorCollliderCreate; // 0x23
        public bool UnitUpdateEnabled; // 0x24
        public bool UnitTeamColoursEnabled; // 0x25
        public bool FactionIntelPerformScansEnabled; // 0x26
        public bool FactionIntelPerformScansForPlayerFactionOnly; // 0x27
        public bool FactionIntelPerformScansForPlayerUnitOnly; // 0x28
        public bool FactionHeatmapEnabled; // 0x29
        public bool OptimizeNpcPathfindingPaths; // 0x2A
        public bool MissileUpdateEnabled; // 0x2B
        public bool EngineThrustEnabled; // 0x2C
        public bool ProjectileUpdateEnabled; // 0x2D
        public bool NpcUpdateEnabled; // 0x2E
        public bool NpcPathfindingEnabled; // 0x2F
        public bool NpcPathfindingPlayerUnitOnly; // 0x30
        public bool ScanningEnabled; // 0x31
        public bool CollisionEnabled; // 0x32
        public bool FleetUpdateEnabled; // 0x33
        public bool NpcMissileAvoidanceEnabled; // 0x34
        public bool EditorDrawPathfindingMapForNpc; // 0x35

        // ---- Methods ----

        // RVA: 0x1FD53DC Offset: 0x1FD53DC
        public void .ctor()
        {
            this.UnitUpdateEnabled = 0x101;
            this.ScanningEnabled = 0x101;
            this.ShieldsEnabled = 1;
            this.FactionIntelPerformScansEnabled = 1;
            this.FleetUpdateEnabled = 1;
            this.DamageEnabled = 0x101010101010101;
            this.CountermeasureFindDisruptedMissile = 0x101010101010101;
            this.MissileUpdateEnabled = 0x1010101;
            this.NpcPathfindingEnabled = 0x1010101;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
