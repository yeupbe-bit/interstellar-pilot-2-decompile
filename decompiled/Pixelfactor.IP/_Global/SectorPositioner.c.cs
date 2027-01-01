// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1416
// ============================================================================
private sealed class SectorPositioner.<>c
{
    // ---- Fields ----
    public static readonly SectorPositioner.<>c <>9; // 0x0
    public static Func<Sector, int> <>9__0_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1FE4280 Offset: 0x1FE4280
    private static void .cctor()
    {
        if ((*(0x3B0B355) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SectorPositioner.<>c));
            goto L_1FE42B0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorPositioner.<>c));
        *(0x3B0B355) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.SectorPositioner.<>c));
        L_1FE42B0:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1FE42EC;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1FE42EC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FE42F0 Offset: 0x1FE42F0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FE42F8 Offset: 0x1FE42F8
    internal int <PositionSectors>b__0_0(Sector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1FE430C;
        }
        return MEM32(e + 0x70);
        L_1FE430C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
