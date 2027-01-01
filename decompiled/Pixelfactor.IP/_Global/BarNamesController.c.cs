// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2281
// ============================================================================
private sealed class BarNamesController.<>c
{
    // ---- Fields ----
    public static readonly BarNamesController.<>c <>9; // 0x0
    public static Func<string, bool> <>9__4_0; // 0x8

    // ---- Methods ----

    // RVA: 0x214A188 Offset: 0x214A188
    private static void .cctor()
    {
        if ((*(0x3B0BF31) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Bars.BarNamesController.<>c));
            goto L_214A1B8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Bars.BarNamesController.<>c));
        *(0x3B0BF31) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.Bars.BarNamesController.<>c));
        L_214A1B8:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_214A1F4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_214A1F4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x214A1F8 Offset: 0x214A1F8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x214A200 Offset: 0x214A200
    internal bool <LoadNames>b__4_0(string e)
    {
        t1 = System.String.IsNullOrWhiteSpace(e);
        return ((-t1) & 1);
    }
}
