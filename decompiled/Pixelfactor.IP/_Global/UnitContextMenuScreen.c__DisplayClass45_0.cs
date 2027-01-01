// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 403
// ============================================================================
private sealed class UnitContextMenuScreen.<>c__DisplayClass45_0
{
    // ---- Fields ----
    public UnitContextMenuScreen <>4__this; // 0x10
    public List<FactionBountyItem> bounties; // 0x18
    public int totalCost; // 0x20

    // ---- Methods ----

    // RVA: 0x218BBA8 Offset: 0x218BBA8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x218D0E8 Offset: 0x218D0E8
    internal void <PayBountyButtonClick>b__0(MessageBoxScreen screen, MessageBoxResult result)
    {
        if (result != 1) goto L_218D110;
        if (this.<>4__this == 0) {
            x0 = this;
            x1 = screen;
            x2 = result;
            goto L_218D118;
        }
        Pixelfactor.IP.UI.Screens.UnitContextMenu.UnitContextMenuScreen.OnPayOffBountyItems(this.<>4__this, this.bounties, this.totalCost); // tail call
        return;
        L_218D110:
        return;
        L_218D118:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
