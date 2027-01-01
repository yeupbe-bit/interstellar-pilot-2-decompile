// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1472
// ============================================================================
private sealed class CreateShipsSeeder.<>c__DisplayClass14_0
{
    // ---- Fields ----
    public FactionStrategy nextShipBuildStrategy; // 0x10
    public int availableRp; // 0x14

    // ---- Methods ----

    // RVA: 0x1FF4738 Offset: 0x1FF4738
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FF5554 Offset: 0x1FF5554
    internal bool <BuildShips>b__0(CreateShipsSeeder.ShipBuildLocationItem e)
    {
        if ((*(0x3B0B3C2) & 1) != 0) {
            x1 = e;
            x19 = e;
            x20 = this;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_1FF5590;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B0B3C2) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_1FF5590:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = this.nextShipBuildStrategy;
            goto L_1FF55A4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = this.nextShipBuildStrategy;
        L_1FF55A4:
        if (*(0x3B067FB) != 0) goto L_1FF55C4;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_1FF55C4:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x0 = MEM64(x21);
            goto L_1FF55D8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x0 = MEM64(x21);
        L_1FF55D8:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_1FF5608;
        }
        t1 = Pixelfactor.IP.Engine.EngineASX.GetUnitClassShipStrategyFlags(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(e));
        return ((t1 & x20) != 0 ? 1 : 0);
        L_1FF5608:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1FF560C Offset: 0x1FF560C
    internal bool <BuildShips>b__1(CreateShipsSeeder.ShipBuildLocationItem e)
    {
        if (MEM64(e) == 0) {
            x0 = this;
            x1 = e;
            goto L_1FF5630;
        }
        return (MEM32(MEM64(e) + 0xBC) <= this.availableRp ? 1 : 0);
        L_1FF5630:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
