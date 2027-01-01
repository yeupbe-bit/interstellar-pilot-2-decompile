// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1500
// ============================================================================
private sealed class RenameSectorsSeeder.<>c
{
    // ---- Fields ----
    public static readonly RenameSectorsSeeder.<>c <>9; // 0x0
    public static Func<Sector, string> <>9__1_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1FFEF90 Offset: 0x1FFEF90
    private static void .cctor()
    {
        if ((*(0x3B0B3FF) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RenameSectorsSeeder.<>c));
            goto L_1FFEFC0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RenameSectorsSeeder.<>c));
        *(0x3B0B3FF) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RenameSectorsSeeder.<>c));
        L_1FFEFC0:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1FFEFFC;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1FFEFFC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FFF000 Offset: 0x1FFF000
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FFF008 Offset: 0x1FFF008
    internal string <NameSectorForEngine>b__1_0(Sector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1FFF01C;
        }
        return MEM64(e + 0xB0);
        L_1FFF01C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
