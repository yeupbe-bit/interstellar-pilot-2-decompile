// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Avatars.dll
// Namespace: (global)
// TypeDefIndex: 11547
// ============================================================================
private sealed class AvatarGenerator.<>c__DisplayClass1_1
{
    // ---- Fields ----
    public AvatarLayerType layerType; // 0x10
    public AvatarGenerator.<>c__DisplayClass1_0 CS$<>8__locals1; // 0x18

    // ---- Methods ----

    // RVA: 0x1D653B0 Offset: 0x1D653B0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1D65440 Offset: 0x1D65440
    internal bool <GenerateRandom>b__0(AvatarProfileLayer e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D65470;
        }
        if (MEM64(e + 0x10) == 0) goto L_1D65470;
        if (this.layerType == 0) goto L_1D65470;
        return (MEM32(MEM64(e + 0x10) + 0x18) == MEM32(this.layerType + 0x18) ? 1 : 0);
        L_1D65470:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
