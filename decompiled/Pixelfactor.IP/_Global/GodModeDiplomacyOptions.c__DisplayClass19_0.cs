// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 440
// ============================================================================
private sealed class GodModeDiplomacyOptions.<>c__DisplayClass19_0
{
    // ---- Fields ----
    public bool firstFaction; // 0x10
    public GodModeDiplomacyOptions <>4__this; // 0x18

    // ---- Methods ----

    // RVA: 0x2198714 Offset: 0x2198714
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2198DDC Offset: 0x2198DDC
    internal void <ShowFactionPicker>b__0(FactionPickerScreen factionPicker)
    {
        if ((*(0x3B0C241) & 1) != 0) {
            x1 = factionPicker;
            x20 = this;
            x21 = factionPicker;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<>c__DisplayClass19_1));
            goto L_2198E48;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Faction>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.FactionPickedHandler));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<>c__DisplayClass19_1.<ShowFactionPicker>b__1()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<>c__DisplayClass19_1));
        *(0x3B0C241) = 1;
        x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<>c__DisplayClass19_1));
        L_2198E48:
        il2cpp_helper_0xB0EBB0(MEM64(x22));
        if (x0 == 0) goto L_2198F6C;
        System.Object.ctor(x0);
        MEM64(x0 + 0x18) = this;
        IL2CPP_WRITE_BARRIER((x0 + 0x18), this);
        MEM64(x0 + 0x10) = factionPicker;
        IL2CPP_WRITE_BARRIER((x0 + 0x10), factionPicker);
        if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
            x19 = x0;
            x20 = (x0 + 0x10);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_2198E9C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
        x19 = x0;
        x20 = (x0 + 0x10);
        x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_2198E9C:
        if (*(0x3B067FB) != 0) goto L_2198EBC;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_2198EBC:
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x0 = MEM64(x22);
            goto L_2198ED0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x0 = MEM64(x22);
        L_2198ED0:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2198F6C;
        t1 = System.Linq.Enumerable.ToList<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
        if (MEM64(x20) == 0) {
            x0 = t1;
            goto L_2198F6C;
        }
        if (MEM64(MEM64(x20) + 0xE0) == 0) {
            x0 = t1;
            goto L_2198F6C;
        }
        MEM8(MEM64(MEM64(x20) + 0xE0) + 0x28) = 1;
        MEM64(MEM64(x20) + 0xF0) = t1;
        IL2CPP_WRITE_BARRIER((MEM64(x20) + 0xF0), t1);
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.FactionPickedHandler));
        if (x0 == 0) goto L_2198F6C;
        Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.FactionPickedHandler.ctor(x0, x19, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<>c__DisplayClass19_1.<ShowFactionPicker>b__1()));
        if (MEM64(x20) == 0) goto L_2198F6C;
        Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.add_FactionPicked(MEM64(x20), x0); // tail call
        return;
        L_2198F6C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
