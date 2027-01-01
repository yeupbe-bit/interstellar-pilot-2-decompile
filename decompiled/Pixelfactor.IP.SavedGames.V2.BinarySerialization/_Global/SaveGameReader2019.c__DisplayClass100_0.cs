// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: (global)
// TypeDefIndex: 7857
// ============================================================================
private sealed class SaveGameReader2019.<>c__DisplayClass100_0
{
    // ---- Fields ----
    public int sectorId; // 0x10
    public int factionId; // 0x14

    // ---- Methods ----

    // RVA: 0x1E2F090 Offset: 0x1E2F090
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E2F098 Offset: 0x1E2F098
    internal bool <ReadUnit>b__0(ModelSector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E2F0B8;
        }
        return (MEM32(e + 0x10) == this.sectorId ? 1 : 0);
        L_1E2F0B8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E2F0BC Offset: 0x1E2F0BC
    internal bool <ReadUnit>b__1(ModelFaction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E2F0DC;
        }
        return (MEM32(e + 0x10) == this.factionId ? 1 : 0);
        L_1E2F0DC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
