// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 431
// ============================================================================
private sealed class CreditsOptions.<>c__DisplayClass10_0
{
    // ---- Fields ----
    public Faction targetFaction; // 0x10
    public CreditsOptions <>4__this; // 0x18

    // ---- Methods ----

    // RVA: 0x2195B84 Offset: 0x2195B84
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x219641C Offset: 0x219641C
    internal void <SetCreditsButtonClick>b__0(EnterNumberScreen handler, bool enteredValue, Nullable<int> newValue)
    {
        local_20 = x22;
        local_28 = newValue;
        if ((*(0x3B0C228) & 1) != 0) {
            x0 = this;
            x1 = handler;
            x19 = this;
            x2 = enteredValue;
            x20 = enteredValue;
            x21 = newValue;
            x3 = newValue;
            goto L_2196464;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
        *(0x3B0C228) = 1;
        L_2196464:
        if ((newValue & 0xff) == 0) goto L_21964F0;
        if ((enteredValue & 1) == 0) goto L_21964F0;
        if (this.targetFaction == 0) goto L_2196504;
        t1 = System.Nullable<int>.get_Value((sp + 0x28));
        if (MEM32(this.targetFaction + 0x160) == t1) goto L_21964F0;
        t2 = System.Nullable<int>.get_Value((sp + 0x28));
        if (this.targetFaction == 0) {
            x0 = t2;
            goto L_2196504;
        }
        if (this.targetFaction == 0) {
            x0 = t2;
            goto L_2196504;
        }
        local_0 = 0;
        local_8 = 0;
        local_10 = 0;
        Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(this.targetFaction, (t2 - MEM32(this.targetFaction + 0x160)), 6, 0, 0, 0, 0, 0);
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_2196504;
        }
        Pixelfactor.IP.UI.Screens.Test.CreditsOptions.RefreshCreditsLabel(this.<>4__this);
        L_21964F0:
        return;
        L_2196504:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
