// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1470
// ============================================================================
private sealed class CreateShipsSeeder.<>c__DisplayClass12_1
{
    // ---- Fields ----
    public FactionStrategy requiredShipStrategy; // 0x10

    // ---- Methods ----

    // RVA: 0x1FF435C Offset: 0x1FF435C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FF5414 Offset: 0x1FF5414
    internal bool <BuildShipsForFixedCountFactions>b__1(CreateShipsSeeder.ShipBuildLocationItem e)
    {
        if ((*(0x3B0B3C0) & 1) != 0) {
            x1 = e;
            x19 = e;
            x20 = this;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_1FF5450;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B0B3C0) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_1FF5450:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = this.requiredShipStrategy;
            goto L_1FF5464;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = this.requiredShipStrategy;
        L_1FF5464:
        if (*(0x3B067FB) != 0) goto L_1FF5484;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_1FF5484:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x0 = MEM64(x21);
            goto L_1FF5498;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x0 = MEM64(x21);
        L_1FF5498:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_1FF54C8;
        }
        t1 = Pixelfactor.IP.Engine.EngineASX.GetUnitClassShipStrategyFlags(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(e));
        return ((t1 & x20) != 0 ? 1 : 0);
        L_1FF54C8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
