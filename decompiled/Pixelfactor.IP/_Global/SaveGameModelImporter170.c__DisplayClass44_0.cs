// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1709
// ============================================================================
private sealed class SaveGameModelImporter170.<>c__DisplayClass44_0
{
    // ---- Fields ----
    public Unit unit; // 0x10
    public ComponentBay bay; // 0x18

    // ---- Methods ----

    // RVA: 0x206139C Offset: 0x206139C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20613A4 Offset: 0x20613A4
    internal bool <GetModdedComponentClassId>b__0(ModdedComponent e)
    {
        if (this.unit == 0) {
            x0 = this;
            x1 = e;
            goto L_20613E4;
        }
        if (MEM32(this.unit + 0xD8) != e) goto L_20613D8;
        if (this.bay == 0) goto L_20613E4;
        x0 = (MEM32(this.bay + 0x2C) == (e >> 32) ? 1 : 0);
        goto L_20613DC;
        L_20613D8:
        x0 = 0;
        L_20613DC:
        return x0;
        L_20613E4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
