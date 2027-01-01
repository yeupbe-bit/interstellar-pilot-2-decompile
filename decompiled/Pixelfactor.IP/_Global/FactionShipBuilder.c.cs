// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2000
// ============================================================================
private sealed class FactionShipBuilder.<>c
{
    // ---- Fields ----
    public static readonly FactionShipBuilder.<>c <>9; // 0x0
    public static Func<SectorFinder.SectorResult, Sector> <>9__17_0; // 0x8

    // ---- Methods ----

    // RVA: 0x2102B7C Offset: 0x2102B7C
    private static void .cctor()
    {
        if ((*(0x3B0BC7F) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder.<>c));
            goto L_2102BAC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder.<>c));
        *(0x3B0BC7F) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder.<>c));
        L_2102BAC:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2102BE8;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2102BE8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2102BEC Offset: 0x2102BEC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2102BF4 Offset: 0x2102BF4
    internal Sector <GetShipBuildSectorsNonAlloc>b__17_0(SectorFinder.SectorResult e)
    {
        return e;
    }
}
