// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 432
// ============================================================================
private sealed class CreditsOptions.<>c
{
    // ---- Fields ----
    public static readonly CreditsOptions.<>c <>9; // 0x0
    public static Action<EnterNumberScreen> <>9__10_1; // 0x8

    // ---- Methods ----

    // RVA: 0x2196508 Offset: 0x2196508
    private static void .cctor()
    {
        if ((*(0x3B0C229) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c));
            goto L_2196538;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c));
        *(0x3B0C229) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.CreditsOptions.<>c));
        L_2196538:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2196574;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2196574:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2196578 Offset: 0x2196578
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2196580 Offset: 0x2196580
    internal void <SetCreditsButtonClick>b__10_1(EnterNumberScreen screen)
    {
        if (screen == 0) {
            x0 = this;
            x1 = screen;
            goto L_219659C;
        }
        MEM64(screen + 0xC8) = *(0x2B453F0);
        return;
        L_219659C:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }
}
