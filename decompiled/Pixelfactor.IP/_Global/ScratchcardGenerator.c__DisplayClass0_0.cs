// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 975
// ============================================================================
private sealed class ScratchcardGenerator.<>c__DisplayClass0_0
{
    // ---- Fields ----
    public ScratchcardPrize prize; // 0x10

    // ---- Methods ----

    // RVA: 0x1ED2740 Offset: 0x1ED2740
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1ED2750 Offset: 0x1ED2750
    internal bool <Generate>b__0(ScratchcardPrize e)
    {
        if ((*(0x3B0A8A7) & 1) != 0) {
            x1 = e;
            x19 = e;
            x20 = this;
            x22 = &slot(typeof(UnityEngine.Object));
            goto L_1ED278C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0A8A7) = 1;
        x22 = &slot(typeof(UnityEngine.Object));
        L_1ED278C:
        if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1ED279C;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        L_1ED279C:
        t1 = UnityEngine.Object.op_Inequality(e, 0);
        if ((t1 & 1) == 0) goto L_1ED27D0;
        if (e == 0) {
            x0 = t1;
            goto L_1ED27E4;
        }
        if (this.prize == 0) {
            x0 = t1;
            goto L_1ED27E4;
        }
        x0 = (MEM32(e + 0x18) == MEM32(this.prize + 0x18) ? 1 : 0);
        goto L_1ED27D4;
        L_1ED27D0:
        x0 = 0;
        L_1ED27D4:
        return x0;
        L_1ED27E4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
