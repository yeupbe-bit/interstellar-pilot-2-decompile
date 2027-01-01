// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: (global)
// TypeDefIndex: 7753
// ============================================================================
private sealed class SaveGameWriter.<>c__DisplayClass113_0
{
    // ---- Fields ----
    public ModelFaction e; // 0x10

    // ---- Methods ----

    // RVA: 0x1D97E3C Offset: 0x1D97E3C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1D983F0 Offset: 0x1D983F0
    internal bool <WriteAllFactionOpinions>b__3(ModelFactionOpinionDataItem item)
    {
        if (item == 0) {
            x0 = this;
            x1 = item;
            goto L_1D98410;
        }
        return (MEM64(item + 0x10) != this.e ? 1 : 0);
        L_1D98410:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
