// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 469
// ============================================================================
private sealed class TargetFactionOptions.<>c__DisplayClass15_0
{
    // ---- Fields ----
    public List<Faction> pickableFactions; // 0x10
    public TargetFactionOptions <>4__this; // 0x18
    public Action<FactionPickerScreen> <>9__2; // 0x20

    // ---- Methods ----

    // RVA: 0x21A6628 Offset: 0x21A6628
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21A76E8 Offset: 0x21A76E8
    internal void <Awake>b__1()
    {
        if ((*(0x3B0C2B0) & 1) != 0) {
            x0 = this;
            x19 = this;
            goto L_21A7724;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<FactionPickerScreen>));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<>c__DisplayClass15_0.<Awake>b__2()));
        *(0x3B0C2B0) = 1;
        L_21A7724:
        if (*(0x3B067FC) != 0) goto L_21A7744;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        L_21A7744:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21A77C8;
        if (this.<>9__2 != 0) {
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x21 = this.<>9__2;
            goto L_21A77AC;
        }
        il2cpp_helper_0xB0EBB0(typeof(System.Action<FactionPickerScreen>));
        if (x0 == 0) goto L_21A77C8;
        System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<>c__DisplayClass15_0.<Awake>b__2()));
        this.<>9__2 = x0;
        IL2CPP_WRITE_BARRIER((this + 0x20), x0);
        x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
        x21 = x0;
        L_21A77AC:
        Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFactionPickerScreen(x20, x21); // tail call
        return;
        L_21A77C8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21A77CC Offset: 0x21A77CC
    internal void <Awake>b__2(FactionPickerScreen factionPicker)
    {
        if ((*(0x3B0C2B1) & 1) != 0) {
            x0 = this;
            x1 = factionPicker;
            x19 = factionPicker;
            x20 = this;
            goto L_21A7810;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.FactionPickedHandler));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.FactionPickerItemPicked()));
        *(0x3B0C2B1) = 1;
        L_21A7810:
        if (factionPicker == 0) goto L_21A78B8;
        if (MEM64(factionPicker + 0xE0) == 0) goto L_21A78B8;
        MEM16(MEM64(factionPicker + 0xE0) + 0x28) = 0;
        MEM64(factionPicker + 0xF0) = this.pickableFactions;
        IL2CPP_WRITE_BARRIER((factionPicker + 0xF0), this.pickableFactions);
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.FactionPickedHandler));
        if (x0 == 0) goto L_21A78B8;
        Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.FactionPickedHandler.ctor(x0, this.<>4__this, methodof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.FactionPickerItemPicked()));
        Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.remove_FactionPicked(factionPicker, x0);
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.FactionPickedHandler));
        if (x0 == 0) goto L_21A78B8;
        Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.FactionPickedHandler.ctor(x0, this.<>4__this, methodof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.FactionPickerItemPicked()));
        Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.add_FactionPicked(factionPicker, x0); // tail call
        return;
        L_21A78B8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
