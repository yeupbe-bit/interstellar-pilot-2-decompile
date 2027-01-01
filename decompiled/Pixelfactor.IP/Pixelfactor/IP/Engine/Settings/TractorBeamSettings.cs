// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1674
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class TractorBeamSettings : MonoBehaviour
    {
        // ---- Fields ----
        public UnitType TractorableUnitTypes; // 0x18
        public float TractorBeamRetractSpeed; // 0x1C
        public float TractorBreakDistance; // 0x20
        public float TractorMaxForceApplyDist; // 0x24
        public float TractorMinForceApplyDist; // 0x28

        // ---- Methods ----

        // RVA: 0x202634C Offset: 0x202634C
        public void .ctor()
        {
            this.TractorableUnitTypes = 5;
            this.TractorBeamRetractSpeed = *(0x2B432E0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
