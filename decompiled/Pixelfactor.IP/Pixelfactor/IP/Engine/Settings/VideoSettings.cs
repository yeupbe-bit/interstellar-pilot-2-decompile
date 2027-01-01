// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1677
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class VideoSettings : MonoBehaviour
    {
        // ---- Fields ----
        public FullScreenMode DefaultFullScreenMode; // 0x18
        public int MinDisplayWidth; // 0x1C
        public int MinDisplayHeight; // 0x20
        public bool StaticBatchAsteroids; // 0x24
        public float LaserScaleRate; // 0x28
        public float StationUnderConstructionMinAlpha; // 0x2C
        public float StationUnderConstructionMaxAlpha; // 0x30
        public float StationUnderConstructionAlphaFadeRate; // 0x34
        public float CloakMaxAlpha; // 0x38
        public float CloakMinAlphaForPlayer; // 0x3C
        public float CloakMinAlpha; // 0x40
        public float CloakAlphaPower; // 0x44
        public float VelocityTrailFullAlphaSpeed; // 0x48
        public float VelocityTrailMinAlpha; // 0x4C
        public float VelocityTrailMaxAlpha; // 0x50
        public bool RenderAtmospheresOnDistantPlanets; // 0x54
        public bool DefaultRunInBackground; // 0x55

        // ---- Methods ----

        // RVA: 0x20263A0 Offset: 0x20263A0
        public void .ctor()
        {
            this.MinDisplayWidth = *(0x2B43B40);
            this.StaticBatchAsteroids = 1;
            this.LaserScaleRate = *(0x2B43CD0);
            this.VelocityTrailFullAlphaSpeed = 0x42a03e80;
            this.CloakMaxAlpha = *(0x2B43CE0);
            this.VelocityTrailMaxAlpha = 0x3f400000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
