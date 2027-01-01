// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1010
// ============================================================================
private sealed class NewDerilectShip.<>c
{
    // ---- Fields ----
    public static readonly NewDerilectShip.<>c <>9; // 0x0
    public static Func<UnitClass, int> <>9__16_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1EE2EB8 Offset: 0x1EE2EB8
    private static void .cctor()
    {
        if ((*(0x3B0A927) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.<>c));
            goto L_1EE2EE8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.<>c));
        *(0x3B0A927) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.<>c));
        L_1EE2EE8:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1EE2F24;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1EE2F24:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EE2F28 Offset: 0x1EE2F28
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EE2F30 Offset: 0x1EE2F30
    internal int <GetWeightedClasses>b__16_0(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EE2F44;
        }
        return MEM32(e + 0xC0);
        L_1EE2F44:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
