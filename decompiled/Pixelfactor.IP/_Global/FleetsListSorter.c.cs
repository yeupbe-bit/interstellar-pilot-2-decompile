// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 741
// ============================================================================
private sealed class FleetsListSorter.<>c
{
    // ---- Fields ----
    public static readonly FleetsListSorter.<>c <>9; // 0x0
    public static Func<string, string> <>9__3_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1E7FE00 Offset: 0x1E7FE00
    private static void .cctor()
    {
        if ((*(0x3B0A524) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsListSorter.<>c));
            goto L_1E7FE30;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsListSorter.<>c));
        *(0x3B0A524) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsListSorter.<>c));
        L_1E7FE30:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E7FE6C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E7FE6C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E7FE70 Offset: 0x1E7FE70
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E7FE78 Offset: 0x1E7FE78
    internal string <GetSortOptionNames>b__3_0(string e)
    {
        if ((*(0x3B0A525) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.TextUtils));
            goto L_1E7FEAC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextUtils));
        *(0x3B0A525) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.TextUtils));
        L_1E7FEAC:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E7FEBC;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_1E7FEBC:
        return Pixelfactor.IP.Engine.TextUtils.FromTitleCase(e); // tail call
    }
}
