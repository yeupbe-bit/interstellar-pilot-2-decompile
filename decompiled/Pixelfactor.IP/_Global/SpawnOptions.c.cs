// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 461
// ============================================================================
private sealed class SpawnOptions.<>c
{
    // ---- Fields ----
    public static readonly SpawnOptions.<>c <>9; // 0x0
    public static Func<Unit, bool> <>9__18_0; // 0x8
    public static Func<Unit, bool> <>9__18_1; // 0x10

    // ---- Methods ----

    // RVA: 0x21A37B8 Offset: 0x21A37B8
    private static void .cctor()
    {
        if ((*(0x3B0C294) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.<>c));
            goto L_21A37E8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.<>c));
        *(0x3B0C294) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.<>c));
        L_21A37E8:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21A3824;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21A3824:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21A3828 Offset: 0x21A3828
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21A3830 Offset: 0x21A3830
    internal bool <ReportOnSpawnPlayerUnits>b__18_0(Unit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21A3854;
        }
        t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(e);
        return (t1 == 2 ? 1 : 0);
        L_21A3854:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21A3858 Offset: 0x21A3858
    internal bool <ReportOnSpawnPlayerUnits>b__18_1(Unit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21A387C;
        }
        t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(e);
        return (t1 == 1 ? 1 : 0);
        L_21A387C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
