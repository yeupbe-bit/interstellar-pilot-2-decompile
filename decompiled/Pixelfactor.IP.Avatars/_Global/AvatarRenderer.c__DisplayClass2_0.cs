// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Avatars.dll
// Namespace: (global)
// TypeDefIndex: 11554
// ============================================================================
private sealed class AvatarRenderer.<>c__DisplayClass2_0
{
    // ---- Fields ----
    public AvatarRenderLayer layer; // 0x10

    // ---- Methods ----

    // RVA: 0x1D657F4 Offset: 0x1D657F4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1D65804 Offset: 0x1D65804
    internal bool <SetAvatar>b__0(AvatarDataAsset e)
    {
        if ((*(0x3B09CA2) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_1D65834;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B09CA2) = 1;
        L_1D65834:
        if (e == 0) goto L_1D65878;
        if (this.layer == 0) goto L_1D65878;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(e + 0x10);
            x20 = MEM64(this.layer + 0x18);
            goto L_1D65860;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(e + 0x10);
        x20 = MEM64(this.layer + 0x18);
        L_1D65860:
        return UnityEngine.Object.op_Equality(x19, x20); // tail call
        L_1D65878:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
