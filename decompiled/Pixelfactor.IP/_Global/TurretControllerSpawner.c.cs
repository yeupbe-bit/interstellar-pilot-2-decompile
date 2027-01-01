// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 995
// ============================================================================
private sealed class TurretControllerSpawner.<>c
{
    // ---- Fields ----
    public static readonly TurretControllerSpawner.<>c <>9; // 0x0
    public static Func<Unit, bool> <>9__0_1; // 0x8

    // ---- Methods ----

    // RVA: 0x1ED92D8 Offset: 0x1ED92D8
    private static void .cctor()
    {
        if ((*(0x3B0A8DC) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Scenarios.TurretControllerSpawner.<>c));
            goto L_1ED9308;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.TurretControllerSpawner.<>c));
        *(0x3B0A8DC) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Scenarios.TurretControllerSpawner.<>c));
        L_1ED9308:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1ED9344;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1ED9344:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ED9348 Offset: 0x1ED9348
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1ED9350 Offset: 0x1ED9350
    internal bool <SpawnTurretNpcs>b__0_1(Unit unit)
    {
        if ((*(0x3B0A8DD) & 1) != 0) {
            x1 = unit;
            x19 = unit;
            goto L_1ED937C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0A8DD) = 1;
        L_1ED937C:
        t1 = Pixelfactor.IP.Scenarios.TurretControllerSpawner.ShouldAutomateTurrets(unit);
        if ((t1 & 1) == 0) goto L_1ED93D0;
        if (unit == 0) {
            x0 = t1;
            goto L_1ED93E0;
        }
        t2 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(unit);
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = t2;
            goto L_1ED93B8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = t2;
        L_1ED93B8:
        return UnityEngine.Object.op_Equality(x19, 0); // tail call
        L_1ED93D0:
        return 0;
        L_1ED93E0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
