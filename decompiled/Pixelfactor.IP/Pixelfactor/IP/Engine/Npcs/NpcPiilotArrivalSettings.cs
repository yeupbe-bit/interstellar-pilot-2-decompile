// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Npcs
// TypeDefIndex: 1738
// ============================================================================
namespace Pixelfactor.IP.Engine.Npcs
{
    public class NpcPiilotArrivalSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float AIArrive_StoppingDistMultiplier; // 0x18
        public float AIArrive_MassFudge; // 0x1C
        public float AIArrive_StoppingPower; // 0x20
        public float AIArrive_TurnThrottlePower; // 0x24
        public float AIArrive_MinArrivalDistance; // 0x28
        public float AIArrive_ArrivalDistanceRadiusMultiplier; // 0x2C
        public float AIArrive_DefaultThrottleDotThreshold; // 0x30
        public float AIArrive_SlowThrottleDotThreshold; // 0x34

        // ---- Methods ----

        // RVA: 0x2069AB4 Offset: 0x2069AB4
        public void .ctor()
        {
            this.AIArrive_StoppingDistMultiplier = *(0x2B43EE0);
            this.AIArrive_MinArrivalDistance = *(0x2B43EF0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
