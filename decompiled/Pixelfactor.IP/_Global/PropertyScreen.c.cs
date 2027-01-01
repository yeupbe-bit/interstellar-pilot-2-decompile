// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 343
// ============================================================================
private sealed class PropertyScreen.<>c
{
    // ---- Fields ----
    public static readonly PropertyScreen.<>c <>9; // 0x0
    public static Func<Unit, Sector> <>9__35_0; // 0x8
    public static Func<IGrouping<Sector, Unit>, int> <>9__35_1; // 0x10
    public static Func<Unit, float> <>9__35_3; // 0x18
    public static Func<Unit, bool> <>9__43_1; // 0x20
    public static Func<Unit, Unit> <>9__45_0; // 0x28

    // ---- Methods ----

    // RVA: 0x216CCA8 Offset: 0x216CCA8
    private static void .cctor()
    {
        if ((*(0x3B0C088) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c));
            goto L_216CCD8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c));
        *(0x3B0C088) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen.<>c));
        L_216CCD8:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_216CD14;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_216CD14:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x216CD18 Offset: 0x216CD18
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x216CD20 Offset: 0x216CD20
    internal Sector <AssignUnitsToFleet>b__35_0(Unit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_216CD34;
        }
        return MEM64(e + 0x20);
        L_216CD34:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x216CD38 Offset: 0x216CD38
    internal int <AssignUnitsToFleet>b__35_1(IGrouping<Sector, Unit> e)
    {
        if ((*(0x3B0C089) & 1) != 0) {
            x19 = e;
            x21 = &slot(methodof(System.Linq.Enumerable.Count<Unit>()));
            goto L_216CD6C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Unit>()));
        *(0x3B0C089) = 1;
        x21 = &slot(methodof(System.Linq.Enumerable.Count<Unit>()));
        L_216CD6C:
        return System.Linq.Enumerable.Count<object>(e); // tail call
    }

    // RVA: 0x216CD80 Offset: 0x216CD80
    internal float <AssignUnitsToFleet>b__35_3(Unit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_216CD9C;
        }
        if (MEM64(e + 0xE0) == 0) goto L_216CD9C;
        return this;
        L_216CD9C:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }

    // RVA: 0x216CDA0 Offset: 0x216CDA0
    internal bool <CacheProperty>b__43_1(Unit e)
    {
        if ((*(0x3B0C08A) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            goto L_216CDD4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        *(0x3B0C08A) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        L_216CDD4:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_216CDE4;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_216CDE4:
        t1 = Pixelfactor.IP.Engine.UnitExtensions.IsImmediateDockOwnFaction(e);
        return ((-t1) & 1);
    }

    // RVA: 0x216CE04 Offset: 0x216CE04
    internal Unit <OrderPropertyNonAlloc>b__45_0(Unit e)
    {
        return e;
    }
}
