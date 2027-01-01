// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Avatars.dll
// Namespace: (global)
// TypeDefIndex: 11548
// ============================================================================
private sealed class AvatarGenerator.<>c__DisplayClass1_2
{
    // ---- Fields ----
    public AvatarProfileLayer profileLayer; // 0x10
    public AvatarGenerator.<>c__DisplayClass1_1 CS$<>8__locals2; // 0x18

    // ---- Methods ----

    // RVA: 0x1D653B8 Offset: 0x1D653B8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1D65474 Offset: 0x1D65474
    internal bool <GenerateRandom>b__1(AvatarAsset e)
    {
        if (this.<>8__locals2 == 0) {
            x0 = this;
            x1 = e;
            goto L_1D654D0;
        }
        if (MEM64(this.<>8__locals2 + 0x18) == 0) goto L_1D654D0;
        if (e == 0) goto L_1D654D0;
        if ((MEM32(e + 0x10) & MEM32(MEM64(this.<>8__locals2 + 0x18) + 0x10)) == 0) goto L_1D654C4;
        if (this.profileLayer == 0) goto L_1D654D0;
        if (MEM32(this.profileLayer + 0x24) == 0) {
            x0 = 1;
            goto L_1D654C8;
        }
        if (MEM32(e + 0x2C) == 0) {
            x0 = 1;
            goto L_1D654C8;
        }
        x0 = ((MEM32(e + 0x10) & MEM32(MEM64(this.<>8__locals2 + 0x18) + 0x10)) == 0 ? 1 : 0);
        goto L_1D654C8;
        L_1D654C4:
        x0 = 0;
        L_1D654C8:
        return x0;
        L_1D654D0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
