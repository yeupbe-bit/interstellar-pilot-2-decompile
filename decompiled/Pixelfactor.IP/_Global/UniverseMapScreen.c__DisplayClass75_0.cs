// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 379
// ============================================================================
private sealed class UniverseMapScreen.<>c__DisplayClass75_0
{
    // ---- Fields ----
    public Sector sector; // 0x10

    // ---- Methods ----

    // RVA: 0x217F5F4 Offset: 0x217F5F4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x218381C Offset: 0x218381C
    internal bool <GetSectorHomeSectorsDescription>b__0(Faction e)
    {
        if ((*(0x3B0C169) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_2183858;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT(" Bandits" /* string literal */);
        *(0x3B0C169) = 1;
        L_2183858:
        if (this.sector == 0) goto L_2183910;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x21 = MEM64(this.sector + 0x110);
            goto L_218387C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x21 = MEM64(this.sector + 0x110);
        L_218387C:
        t1 = UnityEngine.Object.op_Inequality(x21, e);
        if ((t1 & 1) == 0) goto L_2183900;
        if (e == 0) {
            x0 = t1;
            goto L_2183910;
        }
        t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(e);
        if ((t2 & 1) != 0) goto L_2183900;
        t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(e);
        if ((t3 & 1) != 0) goto L_2183900;
        t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsKnownToPlayer(e);
        if ((t4 & 1) == 0) goto L_2183900;
        if (this.sector == 0) {
            x0 = t4;
            goto L_2183910;
        }
        t5 = System.String.Concat(MEM64(this.sector + 0xB0), " Bandits" /* string literal */);
        return System.String.op_Inequality(MEM64(e + 0x1C0), t5); // tail call
        L_2183900:
        return 0;
        L_2183910:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
