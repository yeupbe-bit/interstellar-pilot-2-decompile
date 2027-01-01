// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Avatars.dll
// Namespace: Pixelfactor.IP.Avatars
// TypeDefIndex: 11553
// ============================================================================
namespace Pixelfactor.IP.Avatars
{
    public class AvatarProfileLayer
    {
        // ---- Fields ----
        public AvatarLayerType Layer; // 0x10
        public bool Optional; // 0x18
        public float EnabledProbability; // 0x1C
        public bool EnabledForMale; // 0x20
        public bool EnabledForFemale; // 0x21
        public bool OptionalForMale; // 0x22
        public bool OptionalForFemale; // 0x23
        public AvatarAssetStyle Styles; // 0x24

        // ---- Methods ----

        // RVA: 0x1D65564 Offset: 0x1D65564
        public void .ctor()
        {
            this.EnabledProbability = 0x3f800000;
            this.EnabledForMale = 0x101;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
