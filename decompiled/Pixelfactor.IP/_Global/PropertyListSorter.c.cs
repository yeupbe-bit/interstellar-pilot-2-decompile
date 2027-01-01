// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 545
// ============================================================================
private sealed class PropertyListSorter.<>c
{
    // ---- Fields ----
    public static readonly PropertyListSorter.<>c <>9; // 0x0
    public static Func<string, string> <>9__3_0; // 0x8

    // ---- Methods ----

    // RVA: 0x21C624C Offset: 0x21C624C
    private static void .cctor()
    {
        if ((*(0x3B0C3FD) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyListSorter.<>c));
            goto L_21C627C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyListSorter.<>c));
        *(0x3B0C3FD) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyListSorter.<>c));
        L_21C627C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21C62B8;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21C62B8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21C62BC Offset: 0x21C62BC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21C62C4 Offset: 0x21C62C4
    internal string <GetSortOptionNames>b__3_0(string e)
    {
        if ((*(0x3B0C3FE) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.TextUtils));
            goto L_21C62F8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextUtils));
        *(0x3B0C3FE) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.TextUtils));
        L_21C62F8:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21C6308;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_21C6308:
        return Pixelfactor.IP.Engine.TextUtils.FromTitleCase(e); // tail call
    }
}
