// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 441
// ============================================================================
private sealed class GodModeDiplomacyOptions.<>c__DisplayClass19_1
{
    // ---- Fields ----
    public FactionPickerScreen factionPicker; // 0x10
    public GodModeDiplomacyOptions.<>c__DisplayClass19_0 CS$<>8__locals1; // 0x18

    // ---- Methods ----

    // RVA: 0x2198F70 Offset: 0x2198F70
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2198F78 Offset: 0x2198F78
    internal void <ShowFactionPicker>b__1(FactionPickerScreen picker, List<Faction> selectedFactions)
    {
        if ((*(0x3B0C242) & 1) != 0) {
            x0 = this;
            x1 = picker;
            x19 = this;
            x2 = selectedFactions;
            x20 = selectedFactions;
            goto L_2198FB8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Faction>()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.IsScreenOfTypeInNavigationStack<GodModeScreen>()));
        *(0x3B0C242) = 1;
        L_2198FB8:
        local_8 = 0;
        if (this.<>8__locals1 == 0) goto L_21990E4;
        t1 = System.Linq.Enumerable.ToList<object>(selectedFactions);
        if (MEM64(this.<>8__locals1 + 0x18) == 0) {
            x0 = t1;
            goto L_21990E4;
        }
        MEM64((MEM8(this.<>8__locals1 + 0x10) == 0 ? (MEM64(this.<>8__locals1 + 0x18) + 0x28) : (MEM64(this.<>8__locals1 + 0x18) + 0x20))) = t1;
        IL2CPP_WRITE_BARRIER((MEM8(this.<>8__locals1 + 0x10) == 0 ? (MEM64(this.<>8__locals1 + 0x18) + 0x28) : (MEM64(this.<>8__locals1 + 0x18) + 0x20)), t1);
        if (this.<>8__locals1 == 0) goto L_21990E4;
        if (MEM64(this.<>8__locals1 + 0x18) == 0) {
            x0 = MEM64(this.<>8__locals1 + 0x18);
            goto L_21990E4;
        }
        Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.OnFactionsPicked(MEM64(this.<>8__locals1 + 0x18));
        if (this.<>8__locals1 == 0) goto L_21990E4;
        if (MEM64(this.<>8__locals1 + 0x18) == 0) {
            x0 = MEM64(this.<>8__locals1 + 0x18);
            goto L_21990E4;
        }
        Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.Refresh(MEM64(this.<>8__locals1 + 0x18));
        if (this.factionPicker == 0) {
            x0 = this.factionPicker;
            goto L_21990E4;
        }
        t2 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(this.factionPicker);
        if ((t2 & 1) == 0) goto L_21990D4;
        if (*(0x3B067FC) != 0) {
            x0 = t2;
            x19 = 0x3b06000;
            goto L_219905C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        x19 = 0x3b06000;
        L_219905C:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21990E4;
        if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
            x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            goto L_21990E4;
        }
        t3 = Pixelfactor.IP.UI.Screens.ScreenNavigator.IsScreenOfTypeInNavigationStack<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), (sp + 8));
        if ((t3 & 1) == 0) goto L_21990D4;
        if (MEM8(x19 + 0x7FC) != 0) {
            x0 = t3;
            x20 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            goto L_21990B0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        MEM8(x19 + 0x7FC) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.UIController));
        L_21990B0:
        if (MEM64(MEM64(MEM64(x20) + 0xB8)) == 0) goto L_21990E4;
        if (MEM64(MEM64(MEM64(MEM64(x20) + 0xB8)) + 0x58) == 0) {
            x0 = MEM64(MEM64(MEM64(MEM64(x20) + 0xB8)) + 0x58);
            goto L_21990E4;
        }
        Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateBackTo(MEM64(MEM64(MEM64(MEM64(x20) + 0xB8)) + 0x58), 0);
        L_21990D4:
        return;
        L_21990E4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
