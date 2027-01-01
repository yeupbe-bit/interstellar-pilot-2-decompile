// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1678
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class VirtueChangeSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float KilledUnitSignificanceMultiplier; // 0x18
        public float SignificanceOfIllegalStationConstructed; // 0x1C
        public float SignificanceOfIllegalCargoTradedPer1kValue; // 0x20

        // ---- Methods ----

        // RVA: 0x20263E8 Offset: 0x20263E8
        public void .ctor()
        {
            this.KilledUnitSignificanceMultiplier = *(0x2B43B48);
            this.SignificanceOfIllegalCargoTradedPer1kValue = 0x3d4c;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
