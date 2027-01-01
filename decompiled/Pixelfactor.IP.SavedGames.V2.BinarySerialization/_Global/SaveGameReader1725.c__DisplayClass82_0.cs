// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: (global)
// TypeDefIndex: 7794
// ============================================================================
private sealed class SaveGameReader1725.<>c__DisplayClass82_0
{
    // ---- Fields ----
    public int sectorId; // 0x10
    public int factionId; // 0x14

    // ---- Methods ----

    // RVA: 0x1DC34B0 Offset: 0x1DC34B0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1DC7384 Offset: 0x1DC7384
    internal bool <ReadUnit>b__0(ModelSector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1DC73A4;
        }
        return (MEM32(e + 0x10) == this.sectorId ? 1 : 0);
        L_1DC73A4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1DC73A8 Offset: 0x1DC73A8
    internal bool <ReadUnit>b__1(ModelFaction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1DC73C8;
        }
        return (MEM32(e + 0x10) == this.factionId ? 1 : 0);
        L_1DC73C8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
