// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 224
// ============================================================================
private sealed class ScreenNavigatorExtensions.<>c__DisplayClass65_1
{
    // ---- Fields ----
    public float maxDiscoveryAge; // 0x10
    public Nullable<FactionIntel.DiscoveredUnitData> discoveryData; // 0x18
    public ScreenNavigatorExtensions.<>c__DisplayClass65_0 CS$<>8__locals1; // 0x50

    // ---- Methods ----

    // RVA: 0x20A30BC Offset: 0x20A30BC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20A30C4 Offset: 0x20A30C4
    internal void <ShowSectorMapScreenForUnitRespectingIntel>b__1(SectorMapScreen sectorMapScreen)
    {
        if ((*(0x3B0B909) & 1) != 0) {
            x1 = sectorMapScreen;
            x19 = this;
            x20 = sectorMapScreen;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_20A311C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value()));
        *(0x3B0B909) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_20A311C:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20A312C;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_20A312C:
        if (*(0x3B067FB) != 0) goto L_20A314C;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_20A314C:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x0 = MEM64(x21);
            goto L_20A3160;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x0 = MEM64(x21);
        L_20A3160:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_20A3238;
        }
        t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
        if (t1 == 0) {
            x0 = t1;
            goto L_20A3238;
        }
        if (this.<>8__locals1 == 0) {
            x0 = t1;
            goto L_20A3238;
        }
        local_0 = 0;
        System.Nullable<float>.ctor(sp, methodof(System.Nullable<float>..ctor()));
        if (MEM64(t1 + 0xA0) == 0) goto L_20A3238;
        t2 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(MEM64(t1 + 0xA0), MEM64(this.<>8__locals1 + 0x10), 0);
        if (sectorMapScreen == 0) {
            x0 = t2;
            goto L_20A3238;
        }
        if ((t2 & 1) == 0) goto L_20A31E4;
        if (this.<>8__locals1 == 0) {
            x0 = t2;
            goto L_20A3238;
        }
        if (MEM64(sectorMapScreen + 0xB8) == 0) {
            x0 = MEM64(sectorMapScreen + 0xB8);
            goto L_20A3238;
        }
        Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.SelectAndCenterOnUnit(MEM64(sectorMapScreen + 0xB8), MEM64(this.<>8__locals1 + 0x10));
        goto L_20A3224;
        L_20A31E4:
        t3 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.get_SectorMap(sectorMapScreen);
        t4 = System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value((this + 0x18));
        if (t3 == 0) {
            x0 = t4;
            goto L_20A3238;
        }
        Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.SelectAndCenterOnSectorPosition(t3, 0);
        L_20A3224:
        return;
        L_20A3238:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
