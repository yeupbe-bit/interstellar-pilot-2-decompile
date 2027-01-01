// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 254
// ============================================================================
private sealed class ShipStatsGenerator.<>c
{
    // ---- Fields ----
    public static readonly ShipStatsGenerator.<>c <>9; // 0x0
    public static Func<ComponentBay, bool> <>9__0_0; // 0x8
    public static Func<ComponentBay, bool> <>9__0_5; // 0x10
    public static Func<ComponentBay, bool> <>9__0_1; // 0x18
    public static Func<ComponentBay, bool> <>9__0_2; // 0x20
    public static Func<ComponentBay, bool> <>9__0_3; // 0x28
    public static Func<ComponentBay, PassengerModuleClass> <>9__0_4; // 0x30

    // ---- Methods ----

    // RVA: 0x20AB9B8 Offset: 0x20AB9B8
    private static void .cctor()
    {
        if ((*(0x3B0B95F) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c));
            goto L_20AB9E8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c));
        *(0x3B0B95F) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c));
        L_20AB9E8:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_20ABA24;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_20ABA24:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20ABA28 Offset: 0x20ABA28
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20ABA30 Offset: 0x20ABA30
    internal bool <refresh>b__0_0(ComponentBay e)
    {
        if ((*(0x3B0B960) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_20ABA5C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass));
        *(0x3B0B960) = 1;
        L_20ABA5C:
        if (e == 0) goto L_20ABAB0;
        if (MEM64(e + 0x30) == 0) goto L_20ABA88;
        if (MEM8(MEM64(MEM64(e + 0x30)) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass) + 0x12C)) {
            x10 = MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass) + 0x12C);
            x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass);
            x9 = MEM64(MEM64(e + 0x30));
            goto L_20ABA90;
        }
        L_20ABA88:
        x0 = 0;
        goto L_20ABAA4;
        L_20ABA90:
        x0 = (MEM64((MEM64(x9 + 0xC8) + x10) - 0x8) == x8 ? 1 : 0);
        L_20ABAA4:
        return x0;
        L_20ABAB0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20ABAB4 Offset: 0x20ABAB4
    internal bool <refresh>b__0_5(ComponentBay e)
    {
        if ((*(0x3B0B961) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_20ABAE0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass));
        *(0x3B0B961) = 1;
        L_20ABAE0:
        if (e == 0) goto L_20ABB34;
        if (MEM64(e + 0x30) == 0) goto L_20ABB0C;
        if (MEM8(MEM64(MEM64(e + 0x30)) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass) + 0x12C)) {
            x10 = MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass) + 0x12C);
            x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass);
            x9 = MEM64(MEM64(e + 0x30));
            goto L_20ABB14;
        }
        L_20ABB0C:
        x0 = 0;
        goto L_20ABB28;
        L_20ABB14:
        x0 = (MEM64((MEM64(x9 + 0xC8) + x10) - 0x8) == x8 ? 1 : 0);
        L_20ABB28:
        return x0;
        L_20ABB34:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20ABB38 Offset: 0x20ABB38
    internal bool <refresh>b__0_1(ComponentBay e)
    {
        if ((*(0x3B0B962) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_20ABB64;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass));
        *(0x3B0B962) = 1;
        L_20ABB64:
        if (e == 0) goto L_20ABBB8;
        if (MEM64(e + 0x30) == 0) goto L_20ABB90;
        if (MEM8(MEM64(MEM64(e + 0x30)) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass) + 0x12C)) {
            x10 = MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass) + 0x12C);
            x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass);
            x9 = MEM64(MEM64(e + 0x30));
            goto L_20ABB98;
        }
        L_20ABB90:
        x0 = 0;
        goto L_20ABBAC;
        L_20ABB98:
        x0 = (MEM64((MEM64(x9 + 0xC8) + x10) - 0x8) == x8 ? 1 : 0);
        L_20ABBAC:
        return x0;
        L_20ABBB8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20ABBBC Offset: 0x20ABBBC
    internal bool <refresh>b__0_2(ComponentBay e)
    {
        if ((*(0x3B0B963) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_20ABBE8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass));
        *(0x3B0B963) = 1;
        L_20ABBE8:
        if (e == 0) goto L_20ABC3C;
        if (MEM64(e + 0x30) == 0) goto L_20ABC14;
        if (MEM8(MEM64(MEM64(e + 0x30)) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass) + 0x12C)) {
            x10 = MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass) + 0x12C);
            x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass);
            x9 = MEM64(MEM64(e + 0x30));
            goto L_20ABC1C;
        }
        L_20ABC14:
        x0 = 0;
        goto L_20ABC30;
        L_20ABC1C:
        x0 = (MEM64((MEM64(x9 + 0xC8) + x10) - 0x8) == x8 ? 1 : 0);
        L_20ABC30:
        return x0;
        L_20ABC3C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20ABC40 Offset: 0x20ABC40
    internal bool <refresh>b__0_3(ComponentBay e)
    {
        if ((*(0x3B0B964) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_20ABC6C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.PassengerModuleClass));
        *(0x3B0B964) = 1;
        L_20ABC6C:
        if (e == 0) goto L_20ABCC0;
        if (MEM64(e + 0x30) == 0) goto L_20ABC98;
        if (MEM8(MEM64(MEM64(e + 0x30)) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.PassengerModuleClass) + 0x12C)) {
            x10 = MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.PassengerModuleClass) + 0x12C);
            x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.PassengerModuleClass);
            x9 = MEM64(MEM64(e + 0x30));
            goto L_20ABCA0;
        }
        L_20ABC98:
        x0 = 0;
        goto L_20ABCB4;
        L_20ABCA0:
        x0 = (MEM64((MEM64(x9 + 0xC8) + x10) - 0x8) == x8 ? 1 : 0);
        L_20ABCB4:
        return x0;
        L_20ABCC0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20ABCC4 Offset: 0x20ABCC4
    internal PassengerModuleClass <refresh>b__0_4(ComponentBay e)
    {
        if ((*(0x3B0B965) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_20ABCF0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.PassengerModuleClass));
        *(0x3B0B965) = 1;
        L_20ABCF0:
        if (e == 0) goto L_20ABD40;
        if (MEM64(e + 0x30) == 0) {
            x0 = MEM64(e + 0x30);
            goto L_20ABD30;
        }
        if (MEM8(MEM64(MEM64(e + 0x30)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.PassengerModuleClass) + 0x12C)) {
            x0 = MEM64(e + 0x30);
            x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.PassengerModuleClass);
            goto L_20ABD3C;
        }
        if (MEM64((MEM64(MEM64(MEM64(e + 0x30)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.PassengerModuleClass) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.UnitComponents.PassengerModuleClass)) {
            x0 = MEM64(e + 0x30);
            x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.PassengerModuleClass);
            goto L_20ABD3C;
        }
        x0 = MEM64(e + 0x30);
        L_20ABD30:
        return x0;
        L_20ABD3C:
        il2cpp_helper_0xB0EE7C(x0);
        L_20ABD40:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
