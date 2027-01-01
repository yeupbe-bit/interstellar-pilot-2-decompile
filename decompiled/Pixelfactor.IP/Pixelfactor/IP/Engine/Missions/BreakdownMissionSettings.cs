// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Missions
// TypeDefIndex: 1761
// ============================================================================
namespace Pixelfactor.IP.Engine.Missions
{
    public class BreakdownMissionSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float RequiredDistanceFromBreakdownUnit; // 0x18
        public float RequiredDistanceFromBase; // 0x1C
        public float MinDistanceFromMissionUnit; // 0x20
        public int MaxJumpDistanceFromMissionGiver; // 0x24
        public float MaxJumpDistancePower; // 0x28

        // ---- Methods ----

        // RVA: 0x207451C Offset: 0x207451C
        public void .ctor()
        {
            this.MinDistanceFromMissionUnit = 0x44480008;
            this.RequiredDistanceFromBreakdownUnit = *(0x2B43F58);
            this.MaxJumpDistancePower = 0x40800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
