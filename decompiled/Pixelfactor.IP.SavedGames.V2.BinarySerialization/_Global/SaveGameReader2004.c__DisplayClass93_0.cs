// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: (global)
// TypeDefIndex: 7830
// ============================================================================
private sealed class SaveGameReader2004.<>c__DisplayClass93_0
{
    // ---- Fields ----
    public int sectorId; // 0x10
    public int factionId; // 0x14

    // ---- Methods ----

    // RVA: 0x1DFDA10 Offset: 0x1DFDA10
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E01B9C Offset: 0x1E01B9C
    internal bool <ReadUnit>b__0(ModelSector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E01BBC;
        }
        return (MEM32(e + 0x10) == this.sectorId ? 1 : 0);
        L_1E01BBC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E01BC0 Offset: 0x1E01BC0
    internal bool <ReadUnit>b__1(ModelFaction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E01BE0;
        }
        return (MEM32(e + 0x10) == this.factionId ? 1 : 0);
        L_1E01BE0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
