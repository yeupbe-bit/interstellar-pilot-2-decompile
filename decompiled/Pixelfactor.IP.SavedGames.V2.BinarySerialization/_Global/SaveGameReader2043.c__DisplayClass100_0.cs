// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: (global)
// TypeDefIndex: 7866
// ============================================================================
private sealed class SaveGameReader2043.<>c__DisplayClass100_0
{
    // ---- Fields ----
    public int sectorId; // 0x10
    public int factionId; // 0x14

    // ---- Methods ----

    // RVA: 0x1E39DF0 Offset: 0x1E39DF0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E3DF94 Offset: 0x1E3DF94
    internal bool <ReadUnit>b__0(ModelSector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E3DFB4;
        }
        return (MEM32(e + 0x10) == this.sectorId ? 1 : 0);
        L_1E3DFB4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E3DFB8 Offset: 0x1E3DFB8
    internal bool <ReadUnit>b__1(ModelFaction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E3DFD8;
        }
        return (MEM32(e + 0x10) == this.factionId ? 1 : 0);
        L_1E3DFD8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
