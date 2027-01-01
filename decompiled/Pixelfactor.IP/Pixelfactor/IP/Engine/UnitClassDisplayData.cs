// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1196
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitClassDisplayData : MonoBehaviour
    {
        // ---- Fields ----
        public float HUDTargetBracketsRadiusMultiplier; // 0x18
        public float CameraOrbitDistanceMultipler; // 0x1C
        public Vector3 HudCompassManualFudgeOffset; // 0x20
        public float HudCompassRadiusFudgeMultiplier; // 0x2C
        public float Width; // 0x30
        public float Radius; // 0x34
        public string ActiveUnitClassName; // 0x38
        public string ActiveUnitClassNameDistant; // 0x40
        public string ThumbnailSpriteName; // 0x48
        public string RenderIconSpriteName; // 0x50
        public Color ThumbnailIconSpriteColor; // 0x58
        public bool ForceThumbnailIconSpriteColor; // 0x68
        public bool ApplyThumbnailHullColor; // 0x69
        public bool NormalCollisionDisabled; // 0x6A
        public float BuildBlockerRadius; // 0x6C
        public float SectorMapMinDrawSize; // 0x70

        // ---- Methods ----

        // RVA: 0x1F4C0A0 Offset: 0x1F4C0A0
        public void .ctor()
        {
            this.HUDTargetBracketsRadiusMultiplier = ?;
            if (*(0x3B0666F) != 0) {
                f8 = ?;
                x19 = this;
                goto L_1F4C0D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            f8 = ?;
            L_1F4C0D8:
            this.Radius = 0x41200000;
            this.ApplyThumbnailHullColor = 1;
            this.HudCompassRadiusFudgeMultiplier = f8;
            this.HudCompassManualFudgeOffset = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            this.ThumbnailIconSpriteColor = ?;
            MEM32(this + 0x28) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.SectorMapMinDrawSize = -0x40800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
