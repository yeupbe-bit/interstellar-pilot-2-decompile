// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 424
// ============================================================================
private sealed class CargoOptions.<>c
{
    // ---- Fields ----
    public static readonly CargoOptions.<>c <>9; // 0x0
    public static Func<Unit, bool> <>9__7_0; // 0x8
    public static Func<SectorMapSelectionItem, bool> <>9__7_1; // 0x10

    // ---- Methods ----

    // RVA: 0x2193184 Offset: 0x2193184
    private static void .cctor()
    {
        if ((*(0x3B0C20A) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.<>c));
            goto L_21931B4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.<>c));
        *(0x3B0C20A) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.CargoOptions.<>c));
        L_21931B4:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21931F0;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21931F0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21931F4 Offset: 0x21931F4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21931FC Offset: 0x21931FC
    internal bool <TargetUnitOptions_SetupSectorMap>b__7_0(Unit unit)
    {
        if ((*(0x3B0C20B) & 1) != 0) {
            x19 = unit;
            goto L_2193238;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C20B) = 1;
        L_2193238:
        t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.AlwaysShowUnitOnMap(unit);
        if ((t1 & 1) == 0) goto L_219325C;
        L_2193248:
        return 1;
        L_219325C:
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_2193274;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x21 = &slot(typeof(UnityEngine.Object));
        L_2193274:
        t2 = UnityEngine.Object.op_Inequality(unit, 0);
        if ((t2 & 1) == 0) {
            x0 = t2;
            goto L_2193314;
        }
        if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_21932A0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_21932A0:
        if (*(0x3B067FB) != 0) goto L_21932C0;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_21932C0:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_21932D4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_21932D4:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_2193358;
        }
        t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = t3;
            goto L_2193300;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = t3;
        L_2193300:
        t4 = UnityEngine.Object.op_Equality(unit, x20);
        if ((t4 & 1) != 0) goto L_2193248;
        x0 = t4;
        L_2193314:
        if (unit == 0) goto L_2193358;
        t5 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x19 = t5;
            goto L_219333C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x19 = t5;
        L_219333C:
        return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        L_2193358:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x219335C Offset: 0x219335C
    internal bool <TargetUnitOptions_SetupSectorMap>b__7_1(SectorMapSelectionItem item)
    {
        if ((*(0x3B0C20C) & 1) != 0) {
            x1 = item;
            x19 = item;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_2193390;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C20C) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_2193390:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = MEM64(item);
            goto L_21933A4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = MEM64(item);
        L_21933A4:
        t1 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t1 & 1) == 0) goto L_2193420;
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = MEM64(item);
            goto L_21933CC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = MEM64(item);
        L_21933CC:
        t2 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t2 & 1) == 0) goto L_2193420;
        if (MEM64(item) == 0) {
            x0 = MEM64(item);
            goto L_2193430;
        }
        t3 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(item));
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x19 = t3;
            goto L_2193408;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x19 = t3;
        L_2193408:
        return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        L_2193420:
        return 0;
        L_2193430:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
