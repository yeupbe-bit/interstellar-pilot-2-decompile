// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 587
// ============================================================================
private sealed class ClaimUnitOrderButton.<>c
{
    // ---- Fields ----
    public static readonly ClaimUnitOrderButton.<>c <>9; // 0x0
    public static Func<Unit, bool> <>9__3_2; // 0x8
    public static Func<SectorMapSelectionItem, bool> <>9__3_3; // 0x10

    // ---- Methods ----

    // RVA: 0x21D7058 Offset: 0x21D7058
    private static void .cctor()
    {
        if ((*(0x3B0C49E) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<>c));
            goto L_21D7088;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<>c));
        *(0x3B0C49E) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<>c));
        L_21D7088:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21D70C4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21D70C4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21D70C8 Offset: 0x21D70C8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21D70D0 Offset: 0x21D70D0
    internal bool <ShowSectorMap>b__3_2(Unit unit)
    {
        return Pixelfactor.IP.Engine.Claiming.ClaimUnitHelper.CanClaimUnit(unit); // tail call
    }

    // RVA: 0x21D70DC Offset: 0x21D70DC
    internal bool <ShowSectorMap>b__3_3(SectorMapSelectionItem item)
    {
        if ((*(0x3B0C49F) & 1) != 0) {
            x1 = item;
            x19 = item;
            x20 = &slot(typeof(UnityEngine.Object));
            goto L_21D7110;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C49F) = 1;
        x20 = &slot(typeof(UnityEngine.Object));
        L_21D7110:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x20 = MEM64(item);
            goto L_21D7124;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x20 = MEM64(item);
        L_21D7124:
        t1 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t1 & 1) == 0) goto L_21D714C;
        return Pixelfactor.IP.Engine.Claiming.ClaimUnitHelper.CanClaimUnit(MEM64(item)); // tail call
        L_21D714C:
        return 0;
    }
}
