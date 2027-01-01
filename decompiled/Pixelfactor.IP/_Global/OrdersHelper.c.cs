// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 337
// ============================================================================
private sealed class OrdersHelper.<>c
{
    // ---- Fields ----
    public static readonly OrdersHelper.<>c <>9; // 0x0
    public static Func<UnitComponentHolder, bool> <>9__27_0; // 0x8
    public static Func<FleetOrder, bool> <>9__51_0; // 0x10
    public static Func<Sector, bool> <>9__107_0; // 0x18

    // ---- Methods ----

    // RVA: 0x216950C Offset: 0x216950C
    private static void .cctor()
    {
        if ((*(0x3B0C06C) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c));
            goto L_216953C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c));
        *(0x3B0C06C) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c));
        L_216953C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2169578;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2169578:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x216957C Offset: 0x216957C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2169584 Offset: 0x2169584
    internal bool <OrderTransportPassengers>b__27_0(UnitComponentHolder e)
    {
        if ((*(0x3B0C06D) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_21695B0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        *(0x3B0C06D) = 1;
        L_21695B0:
        if (e == 0) goto L_21695E4;
        if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
            x19 = MEM64(e + 0x188);
            goto L_21695D0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        x19 = MEM64(e + 0x188);
        L_21695D0:
        return Pixelfactor.IP.Engine.UnitExtensions.UnitHasPassengerCapacity(x19); // tail call
        L_21695E4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21695E8 Offset: 0x21695E8
    internal bool <GetQueuedOrdersText>b__51_0(FleetOrder order)
    {
        if ((*(0x3B0C06E) & 1) != 0) {
            x1 = order;
            x19 = order;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_216961C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C06E) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_216961C:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_216962C;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_216962C:
        return UnityEngine.Object.op_Inequality(order, 0); // tail call
    }

    // RVA: 0x2169644 Offset: 0x2169644
    internal bool <GetPlayerUniverseMapPickableSectorsWithEnabledNavigation>b__107_0(Sector e)
    {
        t1 = Pixelfactor.IP.Engine.SectorExtensions.IsExcludedFromPlayerNavigation(e);
        return ((-t1) & 1);
    }
}
