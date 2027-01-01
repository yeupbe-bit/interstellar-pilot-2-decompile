// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.GasClouds
// TypeDefIndex: 1787
// ============================================================================
namespace Pixelfactor.IP.Engine.GasClouds
{
    public class GasCloudClass : MonoBehaviour
    {
        // ---- Fields ----
        public float DetectionRangeMultiplier; // 0x18
        public Sprite UniverseMapSectorTypeSprite; // 0x20
        public Color UniverseMapSectorSpriteColor; // 0x28

        // ---- Methods ----

        // RVA: 0x207CBA8 Offset: 0x207CBA8
        public void .ctor()
        {
            this.DetectionRangeMultiplier = 0x3f800000;
            this.UniverseMapSectorSpriteColor = *(0x2B41810);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
