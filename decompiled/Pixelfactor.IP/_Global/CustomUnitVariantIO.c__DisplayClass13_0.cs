// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2120
// ============================================================================
private sealed class CustomUnitVariantIO.<>c__DisplayClass13_0
{
    // ---- Fields ----
    public CustomUnitVariant c; // 0x10

    // ---- Methods ----

    // RVA: 0x211D26C Offset: 0x211D26C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x211E380 Offset: 0x211E380
    internal bool <TryLoadValidCustomVariantOrError>b__0(CustomUnitVariant e)
    {
        if ((*(0x3B0BD5A) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_211E3B4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0BD5A) = 1;
        L_211E3B4:
        if (e == 0) goto L_211E42C;
        if (this.c == 0) goto L_211E42C;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x21 = MEM64(e + 0x20);
            x22 = MEM64(this.c + 0x20);
            goto L_211E3E0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x21 = MEM64(e + 0x20);
        x22 = MEM64(this.c + 0x20);
        L_211E3E0:
        t1 = UnityEngine.Object.op_Equality(x21, x22);
        if ((t1 & 1) == 0) goto L_211E418;
        if (this.c == 0) {
            x0 = t1;
            goto L_211E42C;
        }
        return System.String.op_Equality(MEM64(e + 0x10), MEM64(this.c + 0x10)); // tail call
        L_211E418:
        return 0;
        L_211E42C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
