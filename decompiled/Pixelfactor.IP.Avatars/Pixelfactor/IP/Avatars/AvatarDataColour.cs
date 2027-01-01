// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Avatars.dll
// Namespace: Pixelfactor.IP.Avatars
// TypeDefIndex: 11545
// ============================================================================
namespace Pixelfactor.IP.Avatars
{
    public class AvatarDataColour
    {
        // ---- Fields ----
        private AvatarAssetColourChannel <ColourChannel>k__BackingField; // 0x10
        private Color <Color>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1D64B94 Offset: 0x1D64B94
        public AvatarAssetColourChannel get_ColourChannel()
        {
            return this.<ColourChannel>k__BackingField;
        }

        // RVA: 0x1D64B9C Offset: 0x1D64B9C
        public void set_ColourChannel(AvatarAssetColourChannel value)
        {
            this.<ColourChannel>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1D64BA4 Offset: 0x1D64BA4
        public Color get_Color()
        {
            return this;
        }

        // RVA: 0x1D64BB0 Offset: 0x1D64BB0
        public void set_Color(Color value)
        {
            this.<Color>k__BackingField = f0;
            MEM64(this + 0x20) = f1;
            MEM64(this + 0x20) = f2;
            MEM64(this + 0x28) = f3;
            return;
        }

        // RVA: 0x1D64BBC Offset: 0x1D64BBC
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
