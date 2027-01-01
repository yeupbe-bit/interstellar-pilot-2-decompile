// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2304
// ============================================================================
private sealed class IAPInGameMessageGenerator.<>c__DisplayClass5_0
{
    // ---- Fields ----
    public IPProduct product; // 0x10

    // ---- Methods ----

    // RVA: 0x2150A38 Offset: 0x2150A38
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2150A48 Offset: 0x2150A48
    internal bool <AttemptToFindSellerOfProduct>b__0(UnitClass e)
    {
        if ((*(0x3B0BF73) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_2150A78;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0BF73) = 1;
        L_2150A78:
        if (e == 0) goto L_2150ACC;
        if (MEM8(e + 0xA8) == 0) goto L_2150ABC;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(e + 0x58);
            x20 = this.product;
            goto L_2150AA4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(e + 0x58);
        x20 = this.product;
        L_2150AA4:
        return UnityEngine.Object.op_Equality(x19, x20); // tail call
        L_2150ABC:
        return 0;
        L_2150ACC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
