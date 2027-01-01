// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 651
// ============================================================================
private sealed class TowUnitOrderButton.<>c__DisplayClass7_0
{
    // ---- Fields ----
    public string title; // 0x10
    public Func<Unit, bool> displayPredicate; // 0x18
    public Func<SectorMapSelectionItem, bool> selectionPredicate; // 0x20
    public Action<SectorMapForm, SectorMapSelectionItem> callback; // 0x28
    public Func<Unit, bool> importantPredicate; // 0x30
    public TowUnitOrderButton <>4__this; // 0x38

    // ---- Methods ----

    // RVA: 0x21E2B40 Offset: 0x21E2B40
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21E3158 Offset: 0x21E3158
    internal void <ShowSectorMap>b__0(SectorMapScreen sectorMapScreen)
    {
        if (sectorMapScreen == 0) {
            x0 = this;
            x1 = sectorMapScreen;
            goto L_21E3218;
        }
        if (MEM64(sectorMapScreen + 0xB8) == 0) {
            x0 = MEM64(sectorMapScreen + 0xB8);
            goto L_21E3218;
        }
        Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.set_Title(MEM64(sectorMapScreen + 0xB8), this.title);
        if (MEM64(sectorMapScreen + 0xB8) == 0) goto L_21E3218;
        MEM8(MEM64(sectorMapScreen + 0xB8) + 0x68) = 1;
        if (MEM64(MEM64(sectorMapScreen + 0xB8) + 0x58) == 0) {
            x0 = MEM64(MEM64(sectorMapScreen + 0xB8) + 0x58);
            goto L_21E3218;
        }
        MEM64(MEM64(MEM64(sectorMapScreen + 0xB8) + 0x58) + 0xD0) = this.displayPredicate;
        IL2CPP_WRITE_BARRIER((MEM64(MEM64(sectorMapScreen + 0xB8) + 0x58) + 0xD0), this.displayPredicate);
        if (MEM64(sectorMapScreen + 0xB8) == 0) goto L_21E3218;
        if (MEM64(MEM64(sectorMapScreen + 0xB8) + 0x58) == 0) {
            x0 = MEM64(MEM64(sectorMapScreen + 0xB8) + 0x58);
            goto L_21E3218;
        }
        MEM64(MEM64(MEM64(sectorMapScreen + 0xB8) + 0x58) + 0xE0) = this.selectionPredicate;
        IL2CPP_WRITE_BARRIER((MEM64(MEM64(sectorMapScreen + 0xB8) + 0x58) + 0xE0), this.selectionPredicate);
        if (MEM64(sectorMapScreen + 0xB8) == 0) {
            x0 = MEM64(sectorMapScreen + 0xB8);
            goto L_21E3218;
        }
        MEM64(MEM64(sectorMapScreen + 0xB8) + 0x70) = this.callback;
        IL2CPP_WRITE_BARRIER((MEM64(sectorMapScreen + 0xB8) + 0x70), this.callback);
        Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.RestrictNavigationAway(sectorMapScreen);
        if (MEM64(sectorMapScreen + 0xB8) == 0) goto L_21E3218;
        if (MEM64(MEM64(sectorMapScreen + 0xB8) + 0x58) == 0) {
            x0 = MEM64(MEM64(sectorMapScreen + 0xB8) + 0x58);
            goto L_21E3218;
        }
        MEM64(MEM64(MEM64(sectorMapScreen + 0xB8) + 0x58) + 0xC8) = this.importantPredicate;
        IL2CPP_WRITE_BARRIER((MEM64(MEM64(sectorMapScreen + 0xB8) + 0x58) + 0xC8), this.importantPredicate);
        if (this.<>4__this == 0) goto L_21E3218;
        Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButtonHelper.OnShowedSectorMapForOrderTarget(MEM64(this.<>4__this + 0x28), sectorMapScreen); // tail call
        return;
        L_21E3218:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        return Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.ShouldBeInteractable(x0); // tail call
    }
}
