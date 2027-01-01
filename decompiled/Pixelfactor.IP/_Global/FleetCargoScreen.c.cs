// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 762
// ============================================================================
private sealed class FleetCargoScreen.<>c
{
    // ---- Fields ----
    public static readonly FleetCargoScreen.<>c <>9; // 0x0
    public static Func<ValueTuple<Unit, int>, int> <>9__25_0; // 0x8
    public static Func<ValueTuple<Unit, int>, string> <>9__25_1; // 0x10

    // ---- Methods ----

    // RVA: 0x1E86D10 Offset: 0x1E86D10
    private static void .cctor()
    {
        if ((*(0x3B0A57E) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.<>c));
            goto L_1E86D40;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.<>c));
        *(0x3B0A57E) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetCargo.FleetCargoScreen.<>c));
        L_1E86D40:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E86D7C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E86D7C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E86D80 Offset: 0x1E86D80
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E86D88 Offset: 0x1E86D88
    internal int <GetShipCargoText>b__25_0(ValueTuple<Unit, int> e)
    {
        return x2;
    }

    // RVA: 0x1E86D90 Offset: 0x1E86D90
    internal string <GetShipCargoText>b__25_1(ValueTuple<Unit, int> e)
    {
        if ((*(0x3B0A57F) & 1) != 0) {
            x1 = e;
            x19 = x2;
            x20 = e;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            goto L_1E86DE4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        IL2CPP_RUNTIME_CLASS_INIT("{0} x {1:N0}" /* string literal */);
        *(0x3B0A57F) = 1;
        x19 = x2;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        L_1E86DE4:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x21 = &slot("{0} x {1:N0}" /* string literal */);
            x22 = &slot(typeof(int));
            goto L_1E86E04;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x21 = &slot("{0} x {1:N0}" /* string literal */);
        x22 = &slot(typeof(int));
        L_1E86E04:
        t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(e, 1);
        local_c = x19;
        il2cpp_helper_0xB0EA88(MEM64(x22));
        t2 = System.String.Format(MEM64(x21), t1, x0);
        return t2;
    }
}
