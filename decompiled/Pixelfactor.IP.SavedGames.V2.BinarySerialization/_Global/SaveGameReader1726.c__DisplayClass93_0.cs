// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: (global)
// TypeDefIndex: 7803
// ============================================================================
private sealed class SaveGameReader1726.<>c__DisplayClass93_0
{
    // ---- Fields ----
    public int sectorId; // 0x10
    public int factionId; // 0x14

    // ---- Methods ----

    // RVA: 0x1DD5870 Offset: 0x1DD5870
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1DD5878 Offset: 0x1DD5878
    internal bool <ReadUnit>b__0(ModelSector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1DD5898;
        }
        return (MEM32(e + 0x10) == this.sectorId ? 1 : 0);
        L_1DD5898:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1DD589C Offset: 0x1DD589C
    internal bool <ReadUnit>b__1(ModelFaction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1DD58BC;
        }
        return (MEM32(e + 0x10) == this.factionId ? 1 : 0);
        L_1DD58BC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
