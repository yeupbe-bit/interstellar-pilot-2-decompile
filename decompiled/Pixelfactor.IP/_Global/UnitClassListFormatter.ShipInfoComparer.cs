// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1198
// ============================================================================
private class UnitClassListFormatter.ShipInfoComparer : IComparer<UnitClassListFormatter.UnitClassCountItem>
{
    // ---- Methods ----

    // RVA: 0x1F4C5A0 Offset: 0x1F4C5A0
    public int Compare(UnitClassListFormatter.UnitClassCountItem x, UnitClassListFormatter.UnitClassCountItem y)
    {
        local_c = 0;
        if (x == 0) {
            x0 = this;
            x1 = x;
            x2 = y;
            goto L_1F4C5F0;
        }
        t1 = Pixelfactor.IP.Engine.UnitClass.GetMaxHealth(x);
        local_c = t1;
        if (x3 == 0) goto L_1F4C5F0;
        Pixelfactor.IP.Engine.UnitClass.GetMaxHealth(x3);
        t2 = System.Single.CompareTo((sp + 12), 0);
        return (-t2);
        L_1F4C5F0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F4C598 Offset: 0x1F4C598
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }
}
