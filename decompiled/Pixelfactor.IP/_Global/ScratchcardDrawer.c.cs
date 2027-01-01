// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 973
// ============================================================================
private sealed class ScratchcardDrawer.<>c
{
    // ---- Fields ----
    public static readonly ScratchcardDrawer.<>c <>9; // 0x0
    public static Func<ScratchcardPrize, int> <>9__0_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1ED25A4 Offset: 0x1ED25A4
    private static void .cctor()
    {
        if ((*(0x3B0A8A4) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardDrawer.<>c));
            goto L_1ED25D4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardDrawer.<>c));
        *(0x3B0A8A4) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardDrawer.<>c));
        L_1ED25D4:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1ED2610;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1ED2610:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ED2614 Offset: 0x1ED2614
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1ED261C Offset: 0x1ED261C
    internal int <Draw>b__0_0(ScratchcardPrize e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1ED2630;
        }
        return MEM32(e + 0x18);
        L_1ED2630:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
