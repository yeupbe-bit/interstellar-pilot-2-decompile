// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 459
// ============================================================================
private sealed class SpawnCargoContainerOptions.<>c
{
    // ---- Fields ----
    public static readonly SpawnCargoContainerOptions.<>c <>9; // 0x0
    public static Func<CargoClass, bool> <>9__16_0; // 0x8
    public static Func<CargoClass, string> <>9__16_1; // 0x10

    // ---- Methods ----

    // RVA: 0x21A1A68 Offset: 0x21A1A68
    private static void .cctor()
    {
        if ((*(0x3B0C284) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.<>c));
            goto L_21A1A98;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.<>c));
        *(0x3B0C284) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.<>c));
        L_21A1A98:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21A1AD4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21A1AD4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21A1AD8 Offset: 0x21A1AD8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21A1AE0 Offset: 0x21A1AE0
    internal bool <GetSpawnableCargoClasses>b__16_0(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21A1AFC;
        }
        return (MEM8(e + 0x25) == 0 ? 1 : 0);
        L_21A1AFC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21A1B00 Offset: 0x21A1B00
    internal string <GetSpawnableCargoClasses>b__16_1(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21A1B14;
        }
        return MEM64(e + 0x30);
        L_21A1B14:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
