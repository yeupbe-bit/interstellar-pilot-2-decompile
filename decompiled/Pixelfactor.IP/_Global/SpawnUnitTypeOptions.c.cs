// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 465
// ============================================================================
private sealed class SpawnUnitTypeOptions.<>c
{
    // ---- Fields ----
    public static readonly SpawnUnitTypeOptions.<>c <>9; // 0x0
    public static Func<UnitClass, SpawnUnitTypeOptions.SpawnUnitWrapper> <>9__26_1; // 0x8
    public static Func<SpawnUnitTypeOptions.SpawnUnitWrapper, int> <>9__26_2; // 0x10
    public static Func<SpawnUnitTypeOptions.SpawnUnitWrapper, int> <>9__26_3; // 0x18

    // ---- Methods ----

    // RVA: 0x21A6168 Offset: 0x21A6168
    private static void .cctor()
    {
        if ((*(0x3B0C2A2) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c));
            goto L_21A6198;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c));
        *(0x3B0C2A2) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c));
        L_21A6198:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21A61D4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21A61D4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21A61D8 Offset: 0x21A61D8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21A61E0 Offset: 0x21A61E0
    internal SpawnUnitTypeOptions.SpawnUnitWrapper <GetSpawnableUnitClasses>b__26_1(UnitClass e)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = e;
        IL2CPP_WRITE_BARRIER(sp, e);
        return e;
    }

    // RVA: 0x21A6204 Offset: 0x21A6204
    internal int <GetSpawnableUnitClasses>b__26_2(SpawnUnitTypeOptions.SpawnUnitWrapper e)
    {
        if ((*(0x3B0C2A3) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_21A6230;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C2A3) = 1;
        L_21A6230:
        if (e == 0) goto L_21A6284;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = MEM64(e + 0xD8);
            goto L_21A6250;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = MEM64(e + 0xD8);
        L_21A6250:
        t1 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t1 & 1) == 0) goto L_21A6274;
        if (MEM64(e + 0xD8) == 0) {
            x0 = t1;
            goto L_21A6284;
        }
        x0 = MEM32(MEM64(e + 0xD8) + 0x38);
        goto L_21A6278;
        L_21A6274:
        x0 = 0;
        L_21A6278:
        return x0;
        L_21A6284:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21A6288 Offset: 0x21A6288
    internal int <GetSpawnableUnitClasses>b__26_3(SpawnUnitTypeOptions.SpawnUnitWrapper e)
    {
        local_8 = x2;
        local_10 = x30;
        local_0 = e;
        t1 = Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.SpawnUnitWrapper.GetCost(sp, 0, 0);
        return t1;
    }
}
