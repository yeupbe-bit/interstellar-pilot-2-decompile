// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1654
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class DitchUnitSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float MaxHullThreshold; // 0x18
        public float ProbabilityMultiplier; // 0x1C
        public float ProbabilityOfKill; // 0x20
        public bool PlayerNpcCanDitchShip; // 0x24
        public double TimeOfPersistingDitchedShip; // 0x28

        // ---- Methods ----

        // RVA: 0x2025EFC Offset: 0x2025EFC
        public void .ctor()
        {
            this.ProbabilityOfKill = 0x3f000000;
            this.MaxHullThreshold = f0;
            this.TimeOfPersistingDitchedShip = 0x8800000040d3;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
