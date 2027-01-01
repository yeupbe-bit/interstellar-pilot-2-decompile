// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldPopulation
// TypeDefIndex: 1565
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldPopulation
{
    public class SectorLightingSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float SkyMinSaturation; // 0x18
        public float SkyMaxSaturation; // 0x1C
        public float SkyMinValue; // 0x20
        public float SkyMaxValue; // 0x24
        public float SkyMinExposure; // 0x28
        public float SkyMaxExposure; // 0x2C
        public float SkyExposurePower; // 0x30
        public float SkyMinHue; // 0x34
        public float SkyMaxHue; // 0x38

        // ---- Methods ----

        // RVA: 0x2012F84 Offset: 0x2012F84
        public void .ctor()
        {
            this.SkyMinExposure = 0x3f80;
            this.SkyExposurePower = 0x3f000000;
            this.SkyMinSaturation = *(0x2B43880);
            this.SkyMaxHue = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
