// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2243
// ============================================================================
private sealed class IntelOptionsController.<>c__DisplayClass1_0
{
    // ---- Fields ----
    public Faction sellingFaction; // 0x10
    public Func<Unit, bool> <>9__0; // 0x18

    // ---- Methods ----

    // RVA: 0x213C498 Offset: 0x213C498
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x213C4A0 Offset: 0x213C4A0
    internal bool <GetSectorsForWhileIntelCanBeBought>b__0(Unit intelUnit)
    {
        if ((*(0x3B0BE9F) & 1) != 0) {
            x19 = intelUnit;
            x20 = this;
            goto L_213C4D4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B0BE9F) = 1;
        L_213C4D4:
        t1 = Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.CanPlayerBuySectorIntelOnUnit(intelUnit);
        if ((t1 & 1) == 0) goto L_213C578;
        if (this.sellingFaction == 0) {
            x0 = t1;
            goto L_213C58C;
        }
        if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
            x20 = MEM64(this.sellingFaction + 0x1A0);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_213C508;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
        x20 = MEM64(this.sellingFaction + 0x1A0);
        x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_213C508:
        if (*(0x3B067FB) != 0) goto L_213C528;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_213C528:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x0 = MEM64(x21);
            goto L_213C53C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x0 = MEM64(x21);
        L_213C53C:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_213C58C;
        }
        t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
        if (x20 == 0) {
            x0 = t2;
            goto L_213C58C;
        }
        goto MEM64(MEM64(x20) + 0x1B8); // indirect jump / switch
        L_213C578:
        return 0;
        L_213C58C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
