// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1733
// ============================================================================
private sealed class OutlawNamesController.<>c
{
    // ---- Fields ----
    public static readonly OutlawNamesController.<>c <>9; // 0x0
    public static Func<string, PirateGroupName> <>9__7_0; // 0x8
    public static Func<string, bool> <>9__10_0; // 0x10

    // ---- Methods ----

    // RVA: 0x2067DE4 Offset: 0x2067DE4
    private static void .cctor()
    {
        if ((*(0x3B0B69F) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c));
            goto L_2067E14;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c));
        *(0x3B0B69F) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c));
        L_2067E14:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2067E50;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2067E50:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2067E54 Offset: 0x2067E54
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2067E5C Offset: 0x2067E5C
    internal PirateGroupName <Load>b__7_0(string e)
    {
        if ((*(0x3B0B6A0) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_2067EBC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Enum.Parse<GenderChoice>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateGroupName));
        IL2CPP_RUNTIME_CLASS_INIT("," /* string literal */);
        *(0x3B0B6A0) = 1;
        L_2067EBC:
        local_c = 0;
        if (e == 0) goto L_2067FB8;
        t1 = System.String.Split(e, "," /* string literal */, 0);
        local_c = 0;
        if (t1 == 0) {
            x0 = t1;
            goto L_2067FB8;
        }
        if (MEM32(t1 + 0x18) <= 1) {
            x0 = t1;
            goto L_2067FBC;
        }
        if (MEM32(typeof(bool) + 0xE0) != 0) {
            x19 = t1;
            x20 = MEM64(t1 + 0x28);
            x21 = &slot(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateGroupName));
            goto L_2067F1C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(bool));
        x19 = t1;
        x20 = MEM64(t1 + 0x28);
        x21 = &slot(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateGroupName));
        L_2067F1C:
        System.Boolean.TryParse(x20, (sp + 12));
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_2067FB8;
        Pixelfactor.IP.OutlawNamesGenerator.PirateGroupName.ctor(x0);
        if (MEM32(x19 + 0x18) == 0) goto L_2067FBC;
        MEM64(x0 + 0x10) = MEM64(x19 + 0x20);
        IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(x19 + 0x20));
        if (MEM32(x19 + 0x18) <= 2) goto L_2067FBC;
        if (MEM32(typeof(System.Enum) + 0xE0) != 0) {
            x19 = MEM64(x19 + 0x30);
            x20 = x0;
            x21 = &slot(methodof(System.Enum.Parse<GenderChoice>()));
            goto L_2067F8C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Enum));
        x19 = MEM64(x19 + 0x30);
        x20 = x0;
        x21 = &slot(methodof(System.Enum.Parse<GenderChoice>()));
        L_2067F8C:
        t2 = System.Enum.Parse<Int32Enum>(x19);
        MEM32(x20 + 0x1C) = t2;
        MEM8(x20 + 0x18) = 0;
        return x20;
        L_2067FB8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_2067FBC:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // RVA: 0x2067FC0 Offset: 0x2067FC0
    internal bool <LoadLines>b__10_0(string e)
    {
        t1 = System.String.IsNullOrWhiteSpace(e);
        return ((-t1) & 1);
    }
}
