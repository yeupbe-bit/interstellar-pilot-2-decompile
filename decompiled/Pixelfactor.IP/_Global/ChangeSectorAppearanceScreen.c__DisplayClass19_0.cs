// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 429
// ============================================================================
private sealed class ChangeSectorAppearanceScreen.<>c__DisplayClass19_0
{
    // ---- Fields ----
    public NebulaColour nebulaColour; // 0x10

    // ---- Methods ----

    // RVA: 0x2194804 Offset: 0x2194804
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2195344 Offset: 0x2195344
    internal void <CreateNebulaColourToggles>b__0(bool value)
    {
        if ((*(0x3B0C21F) & 1) != 0) {
            x1 = value;
            x19 = this;
            x20 = value;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_2195380;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B0C21F) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_2195380:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2195390;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_2195390:
        if (*(0x3B067FB) != 0) goto L_21953B0;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_21953B0:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x0 = MEM64(x21);
            goto L_21953C4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x0 = MEM64(x21);
        L_21953C4:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2195424;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) {
            x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            goto L_2195424;
        }
        t1 = Pixelfactor.IP.Engine.Sector.GetOrCreateCustomAppearanceSettings(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8));
        if (t1 == 0) {
            x0 = t1;
            goto L_2195424;
        }
        if ((value & 1) == 0) {
            x0 = t1;
            x8 = MEM64(t1 + 0x18);
            goto L_2195400;
        }
        if (MEM64(t1 + 0x18) == 0) {
            x0 = t1;
            goto L_2195424;
        }
        x8 = MEM64(t1 + 0x18);
        x9 = (this.nebulaColour | MEM32(MEM64(t1 + 0x18) + 0x14));
        goto L_2195410;
        L_2195400:
        if (x8 == 0) goto L_2195424;
        x9 = (MEM32(x8 + 0x14) & ~ this.nebulaColour);
        L_2195410:
        MEM32(x8 + 0x14) = x9;
        return;
        L_2195424:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
