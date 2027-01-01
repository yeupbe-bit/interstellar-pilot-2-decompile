// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1563
// ============================================================================
private sealed class SectorCreator.<>c__DisplayClass1_0
{
    // ---- Fields ----
    public SectorBlueprint node; // 0x10

    // ---- Methods ----

    // RVA: 0x2012E50 Offset: 0x2012E50
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2012F60 Offset: 0x2012F60
    internal bool <LinkWormhole>b__0(SectorConnection e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2012F80;
        }
        return (MEM64(e + 0x10) == this.node ? 1 : 0);
        L_2012F80:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
