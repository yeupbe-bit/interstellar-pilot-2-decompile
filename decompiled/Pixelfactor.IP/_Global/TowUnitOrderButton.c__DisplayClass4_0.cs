// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 650
// ============================================================================
private sealed class TowUnitOrderButton.<>c__DisplayClass4_0
{
    // ---- Fields ----
    public string title; // 0x10
    public Action<UniverseMapScreen, Sector> callback; // 0x18
    public TowUnitOrderButton <>4__this; // 0x20

    // ---- Methods ----

    // RVA: 0x21E2750 Offset: 0x21E2750
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21E3098 Offset: 0x21E3098
    internal void <ShowUniverseMap>b__0(UniverseMapScreen universeMap)
    {
        if ((*(0x3B0C552) & 1) != 0) {
            x0 = this;
            x1 = universeMap;
            x19 = universeMap;
            x20 = this;
            goto L_21E30C8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
        *(0x3B0C552) = 1;
        L_21E30C8:
        if (universeMap == 0) goto L_21E3154;
        Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(universeMap, this.title);
        MEM8(universeMap + 0x158) = 1;
        if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) goto L_21E30FC;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
        L_21E30FC:
        t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetPlayerUniverseMapPickableSectors();
        MEM64(universeMap + 0x108) = t1;
        IL2CPP_WRITE_BARRIER((universeMap + 0x108), t1);
        MEM8(universeMap + 0x118) = 0;
        MEM64(universeMap + 0x120) = this.callback;
        IL2CPP_WRITE_BARRIER((universeMap + 0x120), this.callback);
        if (this.<>4__this == 0) goto L_21E3154;
        Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SetSectorFromOrderTarget(universeMap, MEM64(this.<>4__this + 0x28));
        Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictNavigationAway(universeMap); // tail call
        return;
        L_21E3154:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
