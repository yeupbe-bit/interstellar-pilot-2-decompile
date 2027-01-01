// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1432
// ============================================================================
private sealed class WorldSeeder.<>c
{
    // ---- Fields ----
    public static readonly WorldSeeder.<>c <>9; // 0x0
    public static Func<Faction, bool> <>9__5_0; // 0x8
    public static Action<Unit> <>9__9_0; // 0x10

    // ---- Methods ----

    // RVA: 0x1FE6B94 Offset: 0x1FE6B94
    private static void .cctor()
    {
        if ((*(0x3B0B36C) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.<>c));
            goto L_1FE6BC4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.<>c));
        *(0x3B0B36C) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.<>c));
        L_1FE6BC4:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1FE6C00;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1FE6C00:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FE6C04 Offset: 0x1FE6C04
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FE6C0C Offset: 0x1FE6C0C
    internal bool <SetupFactions>b__5_0(Faction e)
    {
        if ((*(0x3B0B36D) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1FE6C38;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B36D) = 1;
        L_1FE6C38:
        if (e == 0) goto L_1FE6C70;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(e + 0x1A0);
            goto L_1FE6C58;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(e + 0x1A0);
        L_1FE6C58:
        return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        L_1FE6C70:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FE6C74 Offset: 0x1FE6C74
    internal void <AutoNameAllEngineUnits>b__9_0(Unit unit)
    {
        if (unit == 0) {
            x0 = this;
            x1 = unit;
            goto L_1FE6C84;
        }
        Pixelfactor.IP.Engine.Unit.AutoNameGameObject(unit); // tail call
        return;
        L_1FE6C84:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
