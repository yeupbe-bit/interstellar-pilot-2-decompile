// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 998
// ============================================================================
private sealed class UniverseWorldSpawnData.<>c
{
    // ---- Fields ----
    public static readonly UniverseWorldSpawnData.<>c <>9; // 0x0
    public static Func<ComponentBay, bool> <>9__8_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1EDA070 Offset: 0x1EDA070
    private static void .cctor()
    {
        if ((*(0x3B0A8E6) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.<>c));
            goto L_1EDA0A0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.<>c));
        *(0x3B0A8E6) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.<>c));
        L_1EDA0A0:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1EDA0DC;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1EDA0DC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EDA0E0 Offset: 0x1EDA0E0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EDA0E8 Offset: 0x1EDA0E8
    internal bool <SetupScavenengerGameType>b__8_0(ComponentBay e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EDA10C;
        }
        if (MEM64(e + 0x18) == 0) goto L_1EDA10C;
        return (MEM32(MEM64(e + 0x18) + 0x20) == 9 ? 1 : 0);
        L_1EDA10C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
