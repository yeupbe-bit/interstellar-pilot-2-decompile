// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1295
// ============================================================================
private sealed class FleetSpawn.<>c
{
    // ---- Fields ----
    public static readonly FleetSpawn.<>c <>9; // 0x0
    public static Func<FleetSpawnShipParams, ShipHullType> <>9__0_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1FA5654 Offset: 0x1FA5654
    private static void .cctor()
    {
        if ((*(0x3B0B133) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.FleetSpawn.<>c));
            goto L_1FA5684;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FleetSpawn.<>c));
        *(0x3B0B133) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.FleetSpawn.<>c));
        L_1FA5684:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1FA56C0;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1FA56C0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FA56C4 Offset: 0x1FA56C4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FA56CC Offset: 0x1FA56CC
    internal ShipHullType <SpawnGroupFromParams>b__0_0(FleetSpawnShipParams e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1FA56E8;
        }
        if (MEM64(e + 0x20) == 0) goto L_1FA56E8;
        return MEM32(MEM64(e + 0x20) + 0x9C);
        L_1FA56E8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
