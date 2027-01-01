// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets
// TypeDefIndex: 1792
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets
{
    public class FleetStatistics : MonoBehaviour
    {
        // ---- Fields ----
        public int NumTimesSentForRearming; // 0x18
        public int NumTimesRegrouped; // 0x1C
        public int NumOrdersQueued; // 0x20
        public int NumOrdersTimedOut; // 0x24
        public int NumOrdersCompleted; // 0x28
        public int MostShipsInFleet; // 0x2C
        public int NumTimesEnteredCombatInterception; // 0x30

        // ---- Methods ----

        // RVA: 0x208016C Offset: 0x208016C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
