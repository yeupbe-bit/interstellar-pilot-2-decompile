// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SpaceUnity.dll
// Namespace: Pixelfactor.IP.SpaceUnity
// TypeDefIndex: 11664
// ============================================================================
namespace Pixelfactor.IP.SpaceUnity
{
    public class SpaceConstructorSettings : MonoBehaviour
    {
        // ---- Fields ----
        public List<SpaceConstructorNebulaColourSetting> NebulaColourSettings; // 0x18
        public float MinStarsIntensity; // 0x20
        public float MaxStarsIntensity; // 0x24
        public float StarsIntensityPower; // 0x28
        public int MinNebulaCount; // 0x2C
        public int MaxNebulaCount; // 0x30
        public float NebulaCountPower; // 0x34

        // ---- Methods ----

        // RVA: 0x1E61D70 Offset: 0x1E61D70
        public void .ctor()
        {
            this.StarsIntensityPower = 0x4019;
            this.MinStarsIntensity = *(0x2B41FE0);
            this.MinNebulaCount = *(0x2B41FE8);
            this.NebulaCountPower = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
