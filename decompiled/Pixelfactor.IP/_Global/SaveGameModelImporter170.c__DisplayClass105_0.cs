// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1710
// ============================================================================
private sealed class SaveGameModelImporter170.<>c__DisplayClass105_0
{
    // ---- Fields ----
    public ModelFaction modelFaction; // 0x10

    // ---- Methods ----

    // RVA: 0x20613E8 Offset: 0x20613E8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20613F0 Offset: 0x20613F0
    internal bool <ImportFaction>b__0(FleetFormationStyle e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2061418;
        }
        if (this.modelFaction == 0) goto L_2061418;
        return (MEM32(e + 0x18) == MEM32(this.modelFaction + 0xFC) ? 1 : 0);
        L_2061418:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
