// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 636
// ============================================================================
private sealed class RearmAtOrderButton.<>c__DisplayClass4_0
{
    // ---- Fields ----
    public RearmAtOrderButton <>4__this; // 0x10
    public Unit selectedUnit; // 0x18

    // ---- Methods ----

    // RVA: 0x21E08E4 Offset: 0x21E08E4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21E0D90 Offset: 0x21E0D90
    internal void <SectorMapItemPicked>b__0(EnterSliderIngameScreen handler, bool enteredValue, float newValue)
    {
        if ((*(0x3B0C52F) & 1) != 0) {
            f8 = f0;
            x0 = this;
            x19 = this;
            x2 = enteredValue;
            x20 = enteredValue;
            x3 = newValue;
            goto L_21E0DD0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
        *(0x3B0C52F) = 1;
        f8 = f0;
        L_21E0DD0:
        local_c = 0;
        if ((enteredValue & 1) == 0) goto L_21E0E6C;
        if (this.<>4__this == 0) {
            x1 = this.<>4__this;
            goto L_21E0E84;
        }
        local_c = 1;
        if (MEM64(this.<>4__this + 0x38) == 0) {
            x1 = this.<>4__this;
            goto L_21E0E0C;
        }
        t1 = INDIRECT_CALL(MEM64(MEM64(this.<>4__this + 0x38) + 0x18))(MEM64(MEM64(this.<>4__this + 0x38) + 0x40), this.<>4__this, (sp + 12), MEM64(MEM64(this.<>4__this + 0x38) + 0x28), x4, x5, x6, x7);
        if (this.<>4__this == 0) {
            x0 = t1;
            x1 = this.<>4__this;
            goto L_21E0E84;
        }
        x1 = this.<>4__this;
        L_21E0E0C:
        if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
            x20 = this.selectedUnit;
            x21 = MEM64(x1 + 0x28);
            goto L_21E0E30;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
        x20 = this.selectedUnit;
        x21 = MEM64(x1 + 0x28);
        L_21E0E30:
        Pixelfactor.IP.UI.Screens.OrdersHelper.OrderRearmAt(x21, x20, (x22 != 0 ? 1 : 0), 0);
        if (this.<>4__this == 0) {
            x1 = this.<>4__this;
            goto L_21E0E84;
        }
        if (MEM64(this.<>4__this + 0x30) == 0) goto L_21E0E6C;
        t2 = INDIRECT_CALL(MEM64(MEM64(this.<>4__this + 0x30) + 0x18))(MEM64(MEM64(this.<>4__this + 0x30) + 0x40), this.<>4__this, MEM64(MEM64(this.<>4__this + 0x30) + 0x28), x3, x4, x5, x6, x7);
        L_21E0E6C:
        return;
        L_21E0E84:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
