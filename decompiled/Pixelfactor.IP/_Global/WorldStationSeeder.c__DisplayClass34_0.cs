// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1574
// ============================================================================
private sealed class WorldStationSeeder.<>c__DisplayClass34_0
{
    // ---- Fields ----
    public EngineASX engine; // 0x10
    public Nullable<StationPurpose> stationPurposeFilter; // 0x18
    public Func<UnitClass, bool> <>9__0; // 0x20

    // ---- Methods ----

    // RVA: 0x2016F74 Offset: 0x2016F74
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2017BD4 Offset: 0x2017BD4
    internal bool <GetPossibleStationsToBuild>b__0(UnitClass e)
    {
        if ((*(0x3B0B4A1) & 1) != 0) {
            x1 = e;
            x19 = e;
            x20 = this;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            goto L_2017C10;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
        *(0x3B0B4A1) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
        L_2017C10:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = this.stationPurposeFilter;
            goto L_2017C24;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = this.stationPurposeFilter;
        L_2017C24:
        return Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.CanBuildStation(x0, x20, e); // tail call
    }
}
