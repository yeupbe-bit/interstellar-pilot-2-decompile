// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1502
// ============================================================================
private sealed class SpawnPointSeeder.<>c__DisplayClass8_0
{
    // ---- Fields ----
    public SpawnPointSeeder <>4__this; // 0x10
    public Faction randomEmpire; // 0x18

    // ---- Methods ----

    // RVA: 0x2002680 Offset: 0x2002680
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2004318 Offset: 0x2004318
    internal bool <SetupEmpireGameMode>b__1(Faction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2004370;
        }
        if (MEM32(e + 0x1B4) != 0x20) goto L_2004348;
        t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(e);
        if ((t1 & 1) == 0) {
            x0 = t1;
            x19 = e;
            x20 = this;
            goto L_2004358;
        }
        L_2004348:
        return 0;
        L_2004358:
        if (this.<>4__this == 0) goto L_2004370;
        return Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.CanTakeControlOfEmpireFaction(x0, e); // tail call
        L_2004370:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2004374 Offset: 0x2004374
    internal bool <SetupEmpireGameMode>b__2(Faction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2004398;
        }
        if (this.randomEmpire == 0) goto L_2004398;
        return System.String.op_Equality(MEM64(e + 0x1C0), MEM64(this.randomEmpire + 0x1C0)); // tail call
        L_2004398:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
