// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1732
// ============================================================================
private sealed class OutlawNamesController.<>c__DisplayClass7_0
{
    // ---- Fields ----
    public int count; // 0x10

    // ---- Methods ----

    // RVA: 0x206732C Offset: 0x206732C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2067BA4 Offset: 0x2067BA4
    internal PirateName <Load>b__1(string e)
    {
        if ((*(0x3B0B69E) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_2067C14;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Enum.Parse<GenderChoice>()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Enum.Parse<PirateNamePrefixType>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateName));
        IL2CPP_RUNTIME_CLASS_INIT("," /* string literal */);
        *(0x3B0B69E) = 1;
        L_2067C14:
        local_c = 0;
        if (e == 0) goto L_2067D60;
        t1 = System.String.Split(e, "," /* string literal */, 0);
        if (t1 == 0) {
            x0 = t1;
            goto L_2067D60;
        }
        if (MEM32(t1 + 0x18) != 5) goto L_2067D64;
        local_c = 0;
        if (MEM32(typeof(bool) + 0xE0) != 0) {
            x19 = t1;
            x21 = MEM64(t1 + 0x40);
            x22 = &slot(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateName));
            goto L_2067C74;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(bool));
        x19 = t1;
        x21 = MEM64(t1 + 0x40);
        x22 = &slot(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateName));
        L_2067C74:
        System.Boolean.TryParse(x21, (sp + 12));
        this.count = (this.count + 1);
        il2cpp_helper_0xB0EBB0(MEM64(x22));
        if (x0 == 0) goto L_2067D60;
        Pixelfactor.IP.OutlawNamesGenerator.PirateName.ctor(x0);
        if (MEM32(x19 + 0x18) == 0) {
            x20 = x0;
            goto L_2067D5C;
        }
        MEM64(x0 + 0x18) = MEM64(x19 + 0x20);
        IL2CPP_WRITE_BARRIER((x0 + 0x18), MEM64(x19 + 0x20));
        if (MEM32(x19 + 0x18) <= 1) {
            x20 = x0;
            goto L_2067D5C;
        }
        MEM64(x0 + 0x20) = MEM64(x19 + 0x28);
        IL2CPP_WRITE_BARRIER((x0 + 0x20), MEM64(x19 + 0x28));
        if (MEM32(x19 + 0x18) <= 2) {
            x20 = x0;
            goto L_2067D5C;
        }
        if (MEM32(typeof(System.Enum) + 0xE0) != 0) {
            x20 = x0;
            x21 = MEM64(x19 + 0x30);
            x22 = &slot(methodof(System.Enum.Parse<GenderChoice>()));
            goto L_2067D0C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Enum));
        x20 = x0;
        x21 = MEM64(x19 + 0x30);
        x22 = &slot(methodof(System.Enum.Parse<GenderChoice>()));
        L_2067D0C:
        t2 = System.Enum.Parse<Int32Enum>(x21);
        MEM32(x20 + 0x28) = t2;
        MEM8(x20 + 0x2C) = 0;
        if (MEM32(x19 + 0x18) <= 3) {
            x0 = t2;
            goto L_2067D5C;
        }
        t3 = System.Enum.Parse<Int32Enum>(MEM64(x19 + 0x38));
        MEM32(x20 + 0x10) = t3;
        return x20;
        L_2067D5C:
        il2cpp_helper_0xB0EBC8(x0);
        L_2067D60:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_2067D64:
        local_8 = (MEM32(x20 + 0x10) + 2);
        il2cpp_helper_0xB0E95C(typeof(int));
        il2cpp_helper_0xB0EA88(x0);
        il2cpp_helper_0xB0E95C("Invalid data on line {0}" /* string literal */);
        t4 = System.String.Format(x0, x0);
        il2cpp_helper_0xB0E95C(typeof(System.Exception));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.Exception.ctor(x0, t4);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c__DisplayClass7_0.<Load>b__1()));
        il2cpp_helper_0xB0EA70(x0);
    }
}
