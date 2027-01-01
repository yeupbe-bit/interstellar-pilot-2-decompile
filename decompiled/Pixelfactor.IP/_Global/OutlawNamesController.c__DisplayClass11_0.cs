// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1734
// ============================================================================
private sealed class OutlawNamesController.<>c__DisplayClass11_0
{
    // ---- Fields ----
    public HashSet<string> namesInUse; // 0x10

    // ---- Methods ----

    // RVA: 0x2067720 Offset: 0x2067720
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2067FE0 Offset: 0x2067FE0
    internal bool <CacheNewNames>b__0(GeneratedPirateName e)
    {
        if ((*(0x3B0B6A1) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_2068010;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<string>.Contains()));
        *(0x3B0B6A1) = 1;
        L_2068010:
        if (e == 0) goto L_2068044;
        if (this.namesInUse == 0) {
            x0 = this.namesInUse;
            goto L_2068044;
        }
        t1 = System.Collections.Generic.HashSet<object>.Contains(this.namesInUse, MEM64(e + 0x10));
        return ((-t1) & 1);
        L_2068044:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
