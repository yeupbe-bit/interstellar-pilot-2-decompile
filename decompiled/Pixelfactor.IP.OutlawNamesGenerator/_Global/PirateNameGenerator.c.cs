// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.OutlawNamesGenerator.dll
// Namespace: (global)
// TypeDefIndex: 11626
// ============================================================================
private sealed class PirateNameGenerator.<>c
{
    // ---- Fields ----
    public static readonly PirateNameGenerator.<>c <>9; // 0x0
    public static Func<string, char> <>9__3_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1D7FBC8 Offset: 0x1D7FBC8
    private static void .cctor()
    {
        if ((*(0x3B09DA2) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c));
            goto L_1D7FBF8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c));
        *(0x3B09DA2) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.<>c));
        L_1D7FBF8:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1D7FC34;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1D7FC34:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D7FC38 Offset: 0x1D7FC38
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1D7FC40 Offset: 0x1D7FC40
    internal char <CreateAbbeviatedShortName>b__3_0(string e)
    {
        if ((*(0x3B09DA3) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D7FC6C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(char));
        *(0x3B09DA3) = 1;
        L_1D7FC6C:
        if (e == 0) goto L_1D7FCB4;
        t1 = System.String.get_Chars(e, 0);
        if (MEM32(typeof(char) + 0xE0) != 0) {
            x19 = t1;
            goto L_1D7FCA0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(char));
        x19 = t1;
        L_1D7FCA0:
        return System.Char.ToUpper(x19); // tail call
        L_1D7FCB4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
