// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1639
// ============================================================================
private sealed class SkyBackgroundTextureMapping.<>c__DisplayClass1_0
{
    // ---- Fields ----
    public string activeSceneResourceName; // 0x10

    // ---- Methods ----

    // RVA: 0x2025A38 Offset: 0x2025A38
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2025AC8 Offset: 0x2025AC8
    internal bool <GetTextureName>b__0(SkyBackgroundTextureMappingItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2025B10;
        }
        if (MEM64(e + 0x10) == 0) {
            x0 = MEM64(e + 0x10);
            goto L_2025B10;
        }
        t1 = System.String.Trim(MEM64(e + 0x10));
        if (this.activeSceneResourceName == 0) {
            x0 = t1;
            goto L_2025B10;
        }
        t2 = System.String.Trim(this.activeSceneResourceName);
        return System.String.op_Equality(t1, t2); // tail call
        L_2025B10:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
