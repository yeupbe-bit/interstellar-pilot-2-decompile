// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1707
// ============================================================================
private sealed class SaveGameModelImporter170.<>c__DisplayClass7_0
{
    // ---- Fields ----
    public ModelDialog modelDialog; // 0x10

    // ---- Methods ----

    // RVA: 0x20612F0 Offset: 0x20612F0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20612F8 Offset: 0x20612F8
    internal bool <ImportDialog>b__0(DialogStage e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2061328;
        }
        if (this.modelDialog == 0) goto L_2061328;
        if (MEM64(this.modelDialog + 0x18) == 0) goto L_2061328;
        return (MEM32(e + 0x3C) == MEM32(MEM64(this.modelDialog + 0x18) + 0x20) ? 1 : 0);
        L_2061328:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
