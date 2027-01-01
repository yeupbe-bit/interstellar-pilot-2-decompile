// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1708
// ============================================================================
private sealed class SaveGameModelImporter170.<>c__DisplayClass7_1
{
    // ---- Fields ----
    public ModelDialogStage modelStage; // 0x10

    // ---- Methods ----

    // RVA: 0x206132C Offset: 0x206132C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2061334 Offset: 0x2061334
    internal bool <ImportDialog>b__1(DialogStage e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2061364;
        }
        if (this.modelStage == 0) goto L_2061364;
        if (MEM64(this.modelStage + 0x38) == 0) goto L_2061364;
        return (MEM32(e + 0x3C) == MEM32(MEM64(this.modelStage + 0x38) + 0x20) ? 1 : 0);
        L_2061364:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2061368 Offset: 0x2061368
    internal bool <ImportDialog>b__2(DialogStage e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2061398;
        }
        if (this.modelStage == 0) goto L_2061398;
        if (MEM64(this.modelStage + 0x28) == 0) goto L_2061398;
        return (MEM32(e + 0x3C) == MEM32(MEM64(this.modelStage + 0x28) + 0x20) ? 1 : 0);
        L_2061398:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
