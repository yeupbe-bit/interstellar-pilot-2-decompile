// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 227
// ============================================================================
private sealed class ScreenNavigatorExtensions.<>c__DisplayClass88_0
{
    // ---- Fields ----
    public Unit unit; // 0x10

    // ---- Methods ----

    // RVA: 0x20A32D8 Offset: 0x20A32D8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20A32E0 Offset: 0x20A32E0
    internal void <ShowRenameUnitScreen>b__0(RenameUnitScreen handler, bool rename, string newName)
    {
        if ((*(0x3B0B90A) & 1) != 0) {
            x1 = handler;
            x19 = newName;
            x2 = rename;
            x20 = this;
            x21 = rename;
            x3 = newName;
            goto L_20A3318;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B0B90A) = 1;
        L_20A3318:
        if ((rename & 1) == 0) goto L_20A3390;
        if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_20A3334;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
        x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_20A3334:
        if (*(0x3B067FB) != 0) goto L_20A3354;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_20A3354:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x0 = MEM64(x21);
            goto L_20A3368;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x0 = MEM64(x21);
        L_20A3368:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_20A33A0;
        }
        Pixelfactor.IP.Engine.EngineASX.RenameUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), this.unit, newName); // tail call
        return;
        L_20A3390:
        return;
        L_20A33A0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
