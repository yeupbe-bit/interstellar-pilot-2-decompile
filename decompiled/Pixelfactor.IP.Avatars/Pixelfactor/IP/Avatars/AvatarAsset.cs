// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Avatars.dll
// Namespace: Pixelfactor.IP.Avatars
// TypeDefIndex: 11537
// ============================================================================
namespace Pixelfactor.IP.Avatars
{
    public class AvatarAsset
    {
        // ---- Fields ----
        public AvatarLayerGenderFlags AvatarLayerGenderFlags; // 0x10
        public AvatarLayerType AvatarLayerType; // 0x18
        public Sprite Sprite; // 0x20
        private int <Id>k__BackingField; // 0x28
        public AvatarAssetStyle Styles; // 0x2C

        // ---- Methods ----

        // RVA: 0x1D645C0 Offset: 0x1D645C0
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x1D645C8 Offset: 0x1D645C8
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x1D645D0 Offset: 0x1D645D0
        public bool MatchesGender(AvatarLayerGenderFlags gender)
        {
            return ((this.AvatarLayerGenderFlags & gender) != 0 ? 1 : 0);
        }

        // RVA: 0x1D645E0 Offset: 0x1D645E0
        public bool MatchesStyles(AvatarAssetStyle styles)
        {
            if (styles == 0) {
                x0 = 1;
                goto L_1D645FC;
            }
            if (this.Styles == 0) {
                x0 = 1;
                goto L_1D645FC;
            }
            x0 = (cond_EQ ? 1 : 0);
            L_1D645FC:
            return x0;
        }

        // RVA: 0x1D64600 Offset: 0x1D64600
        public void .ctor()
        {
            this.AvatarLayerGenderFlags = 3;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
