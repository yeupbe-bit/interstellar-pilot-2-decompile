// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1297
// ============================================================================
private sealed class FleetSpawner.<>c
{
    // ---- Fields ----
    public static readonly FleetSpawner.<>c <>9; // 0x0
    public static Func<FleetOrder, string> <>9__37_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1FA6C78 Offset: 0x1FA6C78
    private static void .cctor()
    {
        if ((*(0x3B0B144) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.FleetSpawner.<>c));
            goto L_1FA6CA8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FleetSpawner.<>c));
        *(0x3B0B144) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.FleetSpawner.<>c));
        L_1FA6CA8:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1FA6CE4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1FA6CE4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FA6CE8 Offset: 0x1FA6CE8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FA6CF0 Offset: 0x1FA6CF0
    internal string <UpdateObjectives>b__37_0(FleetOrder e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1FA6D00;
        }
        return UnityEngine.Object.get_name(e); // tail call
        L_1FA6D00:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
