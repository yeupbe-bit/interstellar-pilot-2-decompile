// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CargoLeakage
// TypeDefIndex: 2264
// ============================================================================
namespace Pixelfactor.IP.Engine.CargoLeakage
{
    public class CargoLeakageSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float ProbabilityFromDamageFactor; // 0x18
        public float DamageProbabilityReferenceValue; // 0x1C
        public float ProbabilityFromCargoBayUsageFactor; // 0x20
        public int MinCargoTypesLeaked; // 0x24
        public int MaxCargoTypesLeaked; // 0x28
        public float CargoVolumePower; // 0x2C
        public float NumCargoTypesLeakedPower; // 0x30
        public float MaxPercentageLeaked; // 0x34

        // ---- Methods ----

        // RVA: 0x21439D4 Offset: 0x21439D4
        public void .ctor()
        {
            this.ProbabilityFromDamageFactor = *(0x2B42598);
            this.ProbabilityFromCargoBayUsageFactor = 0x3dcc;
            this.MinCargoTypesLeaked = *(0x2B43818);
            this.CargoVolumePower = *(0x2B45058);
            this.MaxPercentageLeaked = 0x3ecc;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
