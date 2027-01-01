// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1001
// ============================================================================
private sealed class WorldUnitDebrisSeeder.<>c
{
    // ---- Fields ----
    public static readonly WorldUnitDebrisSeeder.<>c <>9; // 0x0
    public static Func<CargoClass, bool> <>9__6_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1EDA9E4 Offset: 0x1EDA9E4
    private static void .cctor()
    {
        if ((*(0x3B0A8ED) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Scenarios.WorldUnitDebrisSeeder.<>c));
            goto L_1EDAA14;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.WorldUnitDebrisSeeder.<>c));
        *(0x3B0A8ED) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Scenarios.WorldUnitDebrisSeeder.<>c));
        L_1EDAA14:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1EDAA50;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1EDAA50:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EDAA54 Offset: 0x1EDAA54
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EDAA5C Offset: 0x1EDAA5C
    internal bool <CreateShipDebris>b__6_0(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EDAA88;
        }
        if (MEM8(e + 0x25) == 0) goto L_1EDAA74;
        x0 = 0;
        goto L_1EDAA80;
        L_1EDAA74:
        x0 = (MEM8(e + 0x4A) != 0 ? 1 : 0);
        L_1EDAA80:
        return x0;
        L_1EDAA88:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
