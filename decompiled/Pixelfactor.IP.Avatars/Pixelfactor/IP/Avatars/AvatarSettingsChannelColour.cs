// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Avatars.dll
// Namespace: Pixelfactor.IP.Avatars
// TypeDefIndex: 11558
// ============================================================================
namespace Pixelfactor.IP.Avatars
{
    public class AvatarSettingsChannelColour : IWeighted
    {
        // ---- Fields ----
        public Color Color; // 0x10
        public float Weighting; // 0x20
        public AvatarLayerGenderFlags GenderFlags; // 0x24

        // ---- Methods ----

        // RVA: 0x1D66828 Offset: 0x1D66828
        public float get_Weight()
        {
            return this;
        }

        // RVA: 0x1D66830 Offset: 0x1D66830
        public void .ctor()
        {
            this.Color = ?;
            this.Weighting = 0x3f800003;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
