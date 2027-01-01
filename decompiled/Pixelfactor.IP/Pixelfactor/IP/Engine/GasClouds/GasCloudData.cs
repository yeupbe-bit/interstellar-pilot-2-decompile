// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.GasClouds
// TypeDefIndex: 1789
// ============================================================================
namespace Pixelfactor.IP.Engine.GasClouds
{
    public class GasCloudData : MonoBehaviour
    {
        // ---- Fields ----
        public Color AmbientLightColor; // 0x18
        public Color DirectionLightColor; // 0x28
        public Color SkyTintColor; // 0x38
        public float SkyExposure; // 0x48
        public bool FogOn; // 0x4C
        public float FogStartDistance; // 0x50
        public float FogEndDistance; // 0x54
        public Color FogColor; // 0x58

        // ---- Methods ----

        // RVA: 0x207F680 Offset: 0x207F680
        public void .ctor()
        {
            this.SkyExposure = 0x3f4c;
            this.AmbientLightColor = *(0x2B41810);
            this.DirectionLightColor = *(0x2B41810);
            this.FogOn = 1;
            this.SkyTintColor = *(0x2B42000);
            this.FogStartDistance = *(0x2B44178);
            this.FogColor = *(0x2B42000);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
