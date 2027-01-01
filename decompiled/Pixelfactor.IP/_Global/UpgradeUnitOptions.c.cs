// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 479
// ============================================================================
private sealed class UpgradeUnitOptions.<>c
{
    // ---- Fields ----
    public static readonly UpgradeUnitOptions.<>c <>9; // 0x0
    public static Func<ComponentClass, bool> <>9__7_0; // 0x8
    public static Func<Component, bool> <>9__7_2; // 0x10
    public static Func<Unit, bool> <>9__10_0; // 0x18
    public static Func<SectorMapSelectionItem, bool> <>9__10_1; // 0x20
    public static Action<ComponentTradeScreen> <>9__11_0; // 0x28

    // ---- Methods ----

    // RVA: 0x21AA8F0 Offset: 0x21AA8F0
    private static void .cctor()
    {
        if ((*(0x3B0C2D1) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c));
            goto L_21AA920;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c));
        *(0x3B0C2D1) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c));
        L_21AA920:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21AA95C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21AA95C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21AA960 Offset: 0x21AA960
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21AA968 Offset: 0x21AA968
    internal bool <Awake>b__7_0(ComponentClass e)
    {
        if ((*(0x3B0C2D2) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_21AA994;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass));
        *(0x3B0C2D2) = 1;
        L_21AA994:
        if (e == 0) goto L_21AAA1C;
        if (MEM8(e + 0x30) == 0) goto L_21AA9D8;
        if (MEM8(MEM64(e) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass) + 0x12C)) goto L_21AA9D8;
        if (MEM64((MEM64(MEM64(e) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass)) {
            x19 = (MEM64((MEM64(MEM64(e) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass) ? e : 0);
            goto L_21AA9E8;
        }
        L_21AA9D8:
        x0 = 0;
        L_21AA9DC:
        return x0;
        L_21AA9E8:
        if (x19 == 0) goto L_21AAA1C;
        if (MEM8(x19 + 0x9D) != 0) goto L_21AAA04;
        t1 = Pixelfactor.IP.Engine.UnitComponents.TurretClass.get_IsMiningLaser(x19);
        if ((t1 & 1) == 0) goto L_21AAA0C;
        L_21AAA04:
        x0 = 1;
        goto L_21AA9DC;
        L_21AAA0C:
        x0 = (MEM8(x19 + 0x88) != 0 ? 1 : 0);
        goto L_21AA9DC;
        L_21AAA1C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21AAA20 Offset: 0x21AAA20
    internal bool <Awake>b__7_2(Component icon)
    {
        if ((*(0x3B0C2D3) & 1) != 0) {
            x0 = this;
            x1 = icon;
            x19 = icon;
            goto L_21AAA4C;
        }
        IL2CPP_RUNTIME_CLASS_INIT("icon" /* string literal */);
        *(0x3B0C2D3) = 1;
        L_21AAA4C:
        if (icon == 0) goto L_21AAA7C;
        UnityEngine.Object.get_name(icon);
        return System.String.Equals(x0, "icon" /* string literal */, 3); // tail call
        L_21AAA7C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21AAA80 Offset: 0x21AAA80
    internal bool <TargetUnitOptions_SetupSectorMap>b__10_0(Unit unit)
    {
        if ((*(0x3B0C2D4) & 1) != 0) {
            x19 = unit;
            goto L_21AAABC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C2D4) = 1;
        L_21AAABC:
        t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.AlwaysShowUnitOnMap(unit);
        if ((t1 & 1) == 0) goto L_21AAAE0;
        L_21AAACC:
        return 1;
        L_21AAAE0:
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_21AAAF8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x21 = &slot(typeof(UnityEngine.Object));
        L_21AAAF8:
        t2 = UnityEngine.Object.op_Inequality(unit, 0);
        if ((t2 & 1) == 0) {
            x0 = t2;
            goto L_21AAB98;
        }
        if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_21AAB24;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_21AAB24:
        if (*(0x3B067FB) != 0) goto L_21AAB44;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_21AAB44:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_21AAB58;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_21AAB58:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_21AABDC;
        }
        t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = t3;
            goto L_21AAB84;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = t3;
        L_21AAB84:
        t4 = UnityEngine.Object.op_Equality(unit, x20);
        if ((t4 & 1) != 0) goto L_21AAACC;
        x0 = t4;
        L_21AAB98:
        if (unit == 0) goto L_21AABDC;
        t5 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x19 = t5;
            goto L_21AABC0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x19 = t5;
        L_21AABC0:
        return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        L_21AABDC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21AABE0 Offset: 0x21AABE0
    internal bool <TargetUnitOptions_SetupSectorMap>b__10_1(SectorMapSelectionItem item)
    {
        if ((*(0x3B0C2D5) & 1) != 0) {
            x1 = item;
            x19 = item;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_21AAC14;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C2D5) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_21AAC14:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = MEM64(item);
            goto L_21AAC28;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = MEM64(item);
        L_21AAC28:
        t1 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t1 & 1) == 0) goto L_21AAC98;
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = MEM64(item);
            goto L_21AAC50;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = MEM64(item);
        L_21AAC50:
        t2 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t2 & 1) == 0) goto L_21AAC98;
        if (MEM64(item) == 0) {
            x0 = t2;
            goto L_21AACA8;
        }
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x19 = MEM64(MEM64(item) + 0x88);
            goto L_21AAC80;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x19 = MEM64(MEM64(item) + 0x88);
        L_21AAC80:
        return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        L_21AAC98:
        return 0;
        L_21AACA8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21AACAC Offset: 0x21AACAC
    internal void <CustomUpgradeButtonClick>b__11_0(ComponentTradeScreen screen)
    {
        if (screen == 0) {
            x0 = this;
            x1 = screen;
            goto L_21AACD0;
        }
        MEM8(screen + 0x78) = 1;
        MEM8(screen + 0xC2) = 1;
        MEM16(screen + 0xC0) = 0x101;
        return;
        L_21AACD0:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }
}
