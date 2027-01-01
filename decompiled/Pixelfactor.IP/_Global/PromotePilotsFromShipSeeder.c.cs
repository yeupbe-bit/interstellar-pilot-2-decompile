// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1531
// ============================================================================
private sealed class PromotePilotsFromShipSeeder.<>c
{
    // ---- Fields ----
    public static readonly PromotePilotsFromShipSeeder.<>c <>9; // 0x0
    public static Func<Person, bool> <>9__5_0; // 0x8

    // ---- Methods ----

    // RVA: 0x200A0E8 Offset: 0x200A0E8
    private static void .cctor()
    {
        if ((*(0x3B0B440) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking.PromotePilotsFromShipSeeder.<>c));
            goto L_200A118;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking.PromotePilotsFromShipSeeder.<>c));
        *(0x3B0B440) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking.PromotePilotsFromShipSeeder.<>c));
        L_200A118:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_200A154;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_200A154:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x200A158 Offset: 0x200A158
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x200A160 Offset: 0x200A160
    internal bool <AssignRanksForFaction>b__5_0(Person e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_200A194;
        }
        if (MEM8(e + 0xC0) == 0) goto L_200A178;
        x8 = 0;
        goto L_200A188;
        L_200A178:
        t1 = Pixelfactor.IP.Engine.Person.get_IsLocalPlayer(e);
        x0 = t1;
        x8 = (t1 ^ 1);
        L_200A188:
        return (x8 & 1);
        L_200A194:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
