// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1213
// ============================================================================
private sealed class UnitExtensions.<>c__DisplayClass0_0
{
    // ---- Fields ----
    public StationPurpose stationPurpose; // 0x10

    // ---- Methods ----

    // RVA: 0x1F5C014 Offset: 0x1F5C014
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F60E18 Offset: 0x1F60E18
    internal bool <GetCountOfStationPurposeWithinRadius>b__0(Unit unit)
    {
        if (unit == 0) {
            x0 = this;
            x1 = unit;
            goto L_1F60E40;
        }
        if (MEM64(unit + 0xE0) == 0) goto L_1F60E40;
        return (MEM32(MEM64(unit + 0xE0) + 0x38) == this.stationPurpose ? 1 : 0);
        L_1F60E40:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
