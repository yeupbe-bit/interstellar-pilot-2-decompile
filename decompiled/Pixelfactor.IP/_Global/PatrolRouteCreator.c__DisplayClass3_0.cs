// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2034
// ============================================================================
private sealed class PatrolRouteCreator.<>c__DisplayClass3_0
{
    // ---- Fields ----
    public Faction faction; // 0x10
    public Func<Unit, bool> stationNodeChecker; // 0x18

    // ---- Methods ----

    // RVA: 0x210CB60 Offset: 0x210CB60
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x210CB90 Offset: 0x210CB90
    internal bool <GetKnownFriendlyStationsInSector>b__0(Unit e)
    {
        if ((*(0x3B0BCCA) & 1) != 0) {
            x1 = e;
            x19 = e;
            x20 = this;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_210CBCC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0BCCA) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_210CBCC:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_210CBDC;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_210CBDC:
        t1 = UnityEngine.Object.op_Inequality(e, 0);
        if ((t1 & 1) == 0) goto L_210CC84;
        if (e == 0) {
            x0 = t1;
            goto L_210CCB8;
        }
        t2 = Pixelfactor.IP.Engine.Unit.get_IsDockable(e);
        if ((t2 & 1) == 0) goto L_210CC84;
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x21 = MEM64(e + 0xA8);
            goto L_210CC18;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x21 = MEM64(e + 0xA8);
        L_210CC18:
        t3 = UnityEngine.Object.op_Inequality(x21, 0);
        if ((t3 & 1) == 0) goto L_210CC84;
        if (this.faction == 0) {
            x0 = t3;
            goto L_210CCB8;
        }
        if (MEM64(this.faction + 0xA0) == 0) {
            x0 = MEM64(this.faction + 0xA0);
            goto L_210CCB8;
        }
        t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredOrOwned(MEM64(this.faction + 0xA0), e, 0);
        if ((t4 & 1) == 0) goto L_210CC84;
        if (this.stationNodeChecker == 0) goto L_210CC70;
        t5 = INDIRECT_CALL(MEM64(this.stationNodeChecker + 0x18))(MEM64(this.stationNodeChecker + 0x40), e, MEM64(this.stationNodeChecker + 0x28), x3, x4, x5, x6, x7);
        if ((t5 & 1) == 0) goto L_210CC84;
        L_210CC70:
        t6 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(e, this.faction);
        if ((t6 & 1) == 0) goto L_210CC98;
        L_210CC84:
        x0 = 0;
        L_210CC88:
        return x0;
        L_210CC98:
        if (this.faction == 0) {
            x0 = this.faction;
            goto L_210CCB8;
        }
        t7 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(this.faction, MEM64(e + 0xA8));
        x0 = (t7 >= 0 ? 1 : 0);
        goto L_210CC88;
        L_210CCB8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
