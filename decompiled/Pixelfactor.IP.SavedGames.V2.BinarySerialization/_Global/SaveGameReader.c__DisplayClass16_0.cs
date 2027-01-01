// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: (global)
// TypeDefIndex: 7770
// ============================================================================
private sealed class SaveGameReader.<>c__DisplayClass16_0
{
    // ---- Fields ----
    public int entryStageId; // 0x10

    // ---- Methods ----

    // RVA: 0x1DA4E3C Offset: 0x1DA4E3C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1DACA40 Offset: 0x1DACA40
    internal bool <ReadDialog>b__0(ModelDialogStage e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1DACA60;
        }
        return (MEM32(e + 0x20) == this.entryStageId ? 1 : 0);
        L_1DACA60:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
