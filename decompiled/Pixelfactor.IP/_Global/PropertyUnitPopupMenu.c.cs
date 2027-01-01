// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 548
// ============================================================================
private sealed class PropertyUnitPopupMenu.<>c
{
    // ---- Fields ----
    public static readonly PropertyUnitPopupMenu.<>c <>9; // 0x0
    public static Func<Unit, bool> <>9__26_0; // 0x8
    public static Func<Unit, bool> <>9__31_0; // 0x10
    public static Func<Unit, bool> <>9__46_0; // 0x18
    public static Func<Unit, bool> <>9__48_0; // 0x20

    // ---- Methods ----

    // RVA: 0x21C8994 Offset: 0x21C8994
    private static void .cctor()
    {
        if ((*(0x3B0C417) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c));
            goto L_21C89C4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c));
        *(0x3B0C417) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyUnitPopupMenu.<>c));
        L_21C89C4:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21C8A00;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21C8A00:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21C8A04 Offset: 0x21C8A04
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21C8A0C Offset: 0x21C8A0C
    internal bool <ShouldShowAssignToFleetButton>b__26_0(Unit e)
    {
        if ((*(0x3B0C418) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            goto L_21C8A40;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
        *(0x3B0C418) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
        L_21C8A40:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21C8A50;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_21C8A50:
        return Pixelfactor.IP.UI.Screens.OrdersHelper.CanPlayerOrderUnit(e); // tail call
    }

    // RVA: 0x21C8A64 Offset: 0x21C8A64
    internal bool <ShouldShowRemoveFromFleetButton>b__31_0(Unit e)
    {
        if ((*(0x3B0C419) & 1) != 0) {
            x1 = e;
            x19 = e;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            goto L_21C8AA4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        *(0x3B0C419) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        L_21C8AA4:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x20 = &slot(typeof(UnityEngine.Object));
            goto L_21C8ABC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x20 = &slot(typeof(UnityEngine.Object));
        L_21C8ABC:
        t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(e);
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x19 = t1;
            goto L_21C8AE0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x19 = t1;
        L_21C8AE0:
        return UnityEngine.Object.op_Inequality(x19, 0); // tail call
    }

    // RVA: 0x21C8AF8 Offset: 0x21C8AF8
    internal bool <RemoveFromFleetButtonClick>b__46_0(Unit e)
    {
        if ((*(0x3B0C41A) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            goto L_21C8B44;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        *(0x3B0C41A) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        L_21C8B44:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = &slot(typeof(UnityEngine.Object));
            goto L_21C8B5C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = &slot(typeof(UnityEngine.Object));
        L_21C8B5C:
        t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(e);
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x20 = t1;
            goto L_21C8B80;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x20 = t1;
        L_21C8B80:
        t2 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t2 & 1) == 0) goto L_21C8BCC;
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21C8BA4;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_21C8BA4:
        t3 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(e);
        if (t3 == 0) {
            x0 = t3;
            goto L_21C8BDC;
        }
        if (MEM64(t3 + 0x128) == 0) {
            x0 = t3;
            goto L_21C8BDC;
        }
        x0 = (MEM32(MEM64(t3 + 0x128) + 0x18) > 1 ? 1 : 0);
        goto L_21C8BD0;
        L_21C8BCC:
        x0 = 0;
        L_21C8BD0:
        return x0;
        L_21C8BDC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21C8BE0 Offset: 0x21C8BE0
    internal bool <GetUnitsToAssignToFleet>b__48_0(Unit e)
    {
        if ((*(0x3B0C41B) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            goto L_21C8C14;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
        *(0x3B0C41B) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
        L_21C8C14:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21C8C24;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_21C8C24:
        return Pixelfactor.IP.UI.Screens.OrdersHelper.CanPlayerOrderUnit(e); // tail call
    }
}
