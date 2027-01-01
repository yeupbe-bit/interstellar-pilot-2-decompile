// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: (global)
// TypeDefIndex: 7839
// ============================================================================
private sealed class SaveGameReader2016.<>c__DisplayClass98_0
{
    // ---- Fields ----
    public int sectorId; // 0x10
    public int factionId; // 0x14

    // ---- Methods ----

    // RVA: 0x1E105D4 Offset: 0x1E105D4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E105DC Offset: 0x1E105DC
    internal bool <ReadUnit>b__0(ModelSector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E105FC;
        }
        return (MEM32(e + 0x10) == this.sectorId ? 1 : 0);
        L_1E105FC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E10600 Offset: 0x1E10600
    internal bool <ReadUnit>b__1(ModelFaction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E10620;
        }
        return (MEM32(e + 0x10) == this.factionId ? 1 : 0);
        L_1E10620:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
