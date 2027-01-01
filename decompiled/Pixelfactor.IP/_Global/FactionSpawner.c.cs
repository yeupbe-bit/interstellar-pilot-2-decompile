// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 985
// ============================================================================
private sealed class FactionSpawner.<>c
{
    // ---- Fields ----
    public static readonly FactionSpawner.<>c <>9; // 0x0
    public static Func<Sector, bool> <>9__14_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1ED5F1C Offset: 0x1ED5F1C
    private static void .cctor()
    {
        if ((*(0x3B0A8C0) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Scenarios.FactionSpawner.<>c));
            goto L_1ED5F4C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.FactionSpawner.<>c));
        *(0x3B0A8C0) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Scenarios.FactionSpawner.<>c));
        L_1ED5F4C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1ED5F88;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1ED5F88:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ED5F8C Offset: 0x1ED5F8C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1ED5F94 Offset: 0x1ED5F94
    internal bool <GetRequiredFactionCountFromCountTYpe>b__14_0(Sector e)
    {
        if ((*(0x3B0A8C1) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1ED5FC0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0A8C1) = 1;
        L_1ED5FC0:
        if (e == 0) goto L_1ED6014;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = MEM64(e + 0x110);
            goto L_1ED5FE0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = MEM64(e + 0x110);
        L_1ED5FE0:
        t1 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t1 & 1) == 0) goto L_1ED6004;
        x0 = (MEM8(e + 0x118) != 0 ? 1 : 0);
        goto L_1ED6008;
        L_1ED6004:
        x0 = 0;
        L_1ED6008:
        return x0;
        L_1ED6014:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
