// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: (global)
// TypeDefIndex: 7771
// ============================================================================
private sealed class SaveGameReader.<>c__DisplayClass16_1
{
    // ---- Fields ----
    public int nextDialogStageId; // 0x10
    public int newDialogStageId; // 0x14

    // ---- Methods ----

    // RVA: 0x1DA4E44 Offset: 0x1DA4E44
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1DACA64 Offset: 0x1DACA64
    internal bool <ReadDialog>b__1(ModelDialogStage e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1DACA84;
        }
        return (MEM32(e + 0x20) == this.nextDialogStageId ? 1 : 0);
        L_1DACA84:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1DACA88 Offset: 0x1DACA88
    internal bool <ReadDialog>b__2(ModelDialogStage e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1DACAA8;
        }
        return (MEM32(e + 0x20) == this.newDialogStageId ? 1 : 0);
        L_1DACAA8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
