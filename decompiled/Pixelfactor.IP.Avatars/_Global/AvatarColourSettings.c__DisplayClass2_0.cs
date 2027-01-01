// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Avatars.dll
// Namespace: (global)
// TypeDefIndex: 11541
// ============================================================================
private sealed class AvatarColourSettings.<>c__DisplayClass2_0
{
    // ---- Fields ----
    public AvatarAssetColourChannel colourChannel; // 0x10
    public AvatarLayerGenderFlags genderFlags; // 0x18

    // ---- Methods ----

    // RVA: 0x1D64870 Offset: 0x1D64870
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1D6491C Offset: 0x1D6491C
    internal bool <GetRandomColourChannelColour>b__0(AvatarChannelColours e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D6494C;
        }
        if (MEM64(e + 0x18) == 0) goto L_1D6494C;
        if (this.colourChannel == 0) goto L_1D6494C;
        return (MEM32(MEM64(e + 0x18) + 0x18) == MEM32(this.colourChannel + 0x18) ? 1 : 0);
        L_1D6494C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D64950 Offset: 0x1D64950
    internal bool <GetRandomColourChannelColour>b__1(AvatarSettingsChannelColour e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D64970;
        }
        return ((this.genderFlags & MEM32(e + 0x24)) != 0 ? 1 : 0);
        L_1D64970:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
