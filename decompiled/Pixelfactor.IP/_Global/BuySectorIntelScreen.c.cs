// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 847
// ============================================================================
private sealed class BuySectorIntelScreen.<>c
{
    // ---- Fields ----
    public static readonly BuySectorIntelScreen.<>c <>9; // 0x0
    public static Func<Unit, bool> <>9__6_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1EA2ACC Offset: 0x1EA2ACC
    private static void .cctor()
    {
        if ((*(0x3B0A6DA) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.<>c));
            goto L_1EA2AFC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.<>c));
        *(0x3B0A6DA) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.<>c));
        L_1EA2AFC:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1EA2B38;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1EA2B38:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EA2B3C Offset: 0x1EA2B3C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EA2B44 Offset: 0x1EA2B44
    internal bool <GetTotalCost>b__6_0(Unit e)
    {
        return Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.CanPlayerBuySectorIntelOnUnit(e); // tail call
    }
}
