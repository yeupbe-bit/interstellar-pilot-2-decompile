// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 335
// ============================================================================
private sealed class OrdersScreen.<>c
{
    // ---- Fields ----
    public static readonly OrdersScreen.<>c <>9; // 0x0
    public static Func<UnitComponentHolder, Unit> <>9__29_0; // 0x8
    public static Func<Unit, bool> <>9__29_1; // 0x10
    public static Func<Unit, float> <>9__29_2; // 0x18

    // ---- Methods ----

    // RVA: 0x215C68C Offset: 0x215C68C
    private static void .cctor()
    {
        if ((*(0x3B0BFFA) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersScreen.<>c));
            goto L_215C6BC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersScreen.<>c));
        *(0x3B0BFFA) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersScreen.<>c));
        L_215C6BC:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_215C6F8;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_215C6F8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x215C6FC Offset: 0x215C6FC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x215C704 Offset: 0x215C704
    internal Unit <PopulateShipList>b__29_0(UnitComponentHolder e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_215C718;
        }
        return MEM64(e + 0x188);
        L_215C718:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x215C71C Offset: 0x215C71C
    internal bool <PopulateShipList>b__29_1(Unit e)
    {
        if ((*(0x3B0BFFB) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            goto L_215C750;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        *(0x3B0BFFB) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        L_215C750:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_215C760;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_215C760:
        return Pixelfactor.IP.Engine.UnitExtensions.IsFleetLeader(e); // tail call
    }

    // RVA: 0x215C774 Offset: 0x215C774
    internal float <PopulateShipList>b__29_2(Unit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_215C784;
        }
        return Pixelfactor.IP.Engine.Unit.get_CombatRating(e); // tail call
        L_215C784:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
