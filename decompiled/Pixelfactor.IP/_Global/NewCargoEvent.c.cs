// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1007
// ============================================================================
private sealed class NewCargoEvent.<>c
{
    // ---- Fields ----
    public static readonly NewCargoEvent.<>c <>9; // 0x0
    public static Func<Sector, bool> <>9__8_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1EE1EC0 Offset: 0x1EE1EC0
    private static void .cctor()
    {
        if ((*(0x3B0A91F) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewCargoEvent.<>c));
            goto L_1EE1EF0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewCargoEvent.<>c));
        *(0x3B0A91F) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewCargoEvent.<>c));
        L_1EE1EF0:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1EE1F2C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1EE1F2C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EE1F30 Offset: 0x1EE1F30
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EE1F38 Offset: 0x1EE1F38
    internal bool <Generate>b__8_0(Sector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EE1F5C;
        }
        t1 = Pixelfactor.IP.Engine.Sector.get_IsActive(e);
        return ((-t1) & 1);
        L_1EE1F5C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
