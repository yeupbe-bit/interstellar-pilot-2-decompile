// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2282
// ============================================================================
private sealed class BarNamesController.<>c__DisplayClass6_0
{
    // ---- Fields ----
    public HashSet<string> namesInUse; // 0x10

    // ---- Methods ----

    // RVA: 0x2149B24 Offset: 0x2149B24
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x214A220 Offset: 0x214A220
    internal bool <CacheNewNames>b__0(BarName e)
    {
        if ((*(0x3B0BF32) & 1) != 0) {
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_214A250;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<string>.Contains()));
        *(0x3B0BF32) = 1;
        L_214A250:
        if (this.namesInUse == 0) {
            x0 = this.namesInUse;
            goto L_214A280;
        }
        t1 = System.Collections.Generic.HashSet<object>.Contains(this.namesInUse, e);
        return ((-t1) & 1);
        L_214A280:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
