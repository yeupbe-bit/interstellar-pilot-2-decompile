// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: (global)
// TypeDefIndex: 7875
// ============================================================================
private sealed class SaveGameReader2051.<>c__DisplayClass102_0
{
    // ---- Fields ----
    public int sectorId; // 0x10
    public int factionId; // 0x14

    // ---- Methods ----

    // RVA: 0x1E4E754 Offset: 0x1E4E754
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E4E75C Offset: 0x1E4E75C
    internal bool <ReadUnit>b__0(ModelSector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E4E77C;
        }
        return (MEM32(e + 0x10) == this.sectorId ? 1 : 0);
        L_1E4E77C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E4E780 Offset: 0x1E4E780
    internal bool <ReadUnit>b__1(ModelFaction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E4E7A0;
        }
        return (MEM32(e + 0x10) == this.factionId ? 1 : 0);
        L_1E4E7A0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
