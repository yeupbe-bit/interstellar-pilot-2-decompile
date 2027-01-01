// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 226
// ============================================================================
private sealed class ScreenNavigatorExtensions.<>c__DisplayClass67_0
{
    // ---- Fields ----
    public Sector sector; // 0x10
    public Vector3 worldPosition; // 0x18

    // ---- Methods ----

    // RVA: 0x20A3278 Offset: 0x20A3278
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20A3280 Offset: 0x20A3280
    internal void <ShowSectorMapScreenShowingWorldPosition>b__0(SectorMapScreen sectorMapScreen)
    {
        if (sectorMapScreen == 0) {
            x0 = this;
            x1 = sectorMapScreen;
            goto L_20A32D4;
        }
        t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.get_SectorMap(sectorMapScreen);
        if (this.sector == 0) {
            x0 = t1;
            goto L_20A32D4;
        }
        t2 = Pixelfactor.IP.Engine.Sector.ToLocalPosition(this.sector, 0);
        if (t1 == 0) {
            x0 = t2;
            goto L_20A32D4;
        }
        Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.SelectAndCenterOnSectorPosition(t1, 0); // tail call
        return;
        L_20A32D4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
