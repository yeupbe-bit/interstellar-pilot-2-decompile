// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 978
// ============================================================================
private sealed class ScratchcardSetup.<>c
{
    // ---- Fields ----
    public static readonly ScratchcardSetup.<>c <>9; // 0x0
    public static Func<ScratchcardPrize, int> <>9__3_0; // 0x8
    public static Func<ScratchcardPrize, int> <>9__7_0; // 0x10

    // ---- Methods ----

    // RVA: 0x1ED2954 Offset: 0x1ED2954
    private static void .cctor()
    {
        if ((*(0x3B0A8AA) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardSetup.<>c));
            goto L_1ED2984;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardSetup.<>c));
        *(0x3B0A8AA) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardSetup.<>c));
        L_1ED2984:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1ED29C0;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1ED29C0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ED29C4 Offset: 0x1ED29C4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1ED29CC Offset: 0x1ED29CC
    internal int <get_NumTickets>b__3_0(ScratchcardPrize e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1ED29E0;
        }
        return MEM32(e + 0x1C);
        L_1ED29E0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ED29E4 Offset: 0x1ED29E4
    internal int <get_TotalWinnings>b__7_0(ScratchcardPrize e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1ED29FC;
        }
        return (MEM32(e + 0x1C) * MEM32(e + 0x18));
        L_1ED29FC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
