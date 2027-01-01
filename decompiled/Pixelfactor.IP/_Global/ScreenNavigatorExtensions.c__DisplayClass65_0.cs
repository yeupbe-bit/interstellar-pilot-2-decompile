// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 223
// ============================================================================
private sealed class ScreenNavigatorExtensions.<>c__DisplayClass65_0
{
    // ---- Fields ----
    public Unit unit; // 0x10
    public Vector3 fallBackSectorPosition; // 0x18

    // ---- Methods ----

    // RVA: 0x20A3080 Offset: 0x20A3080
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20A3088 Offset: 0x20A3088
    internal void <ShowSectorMapScreenForUnitRespectingIntel>b__0(SectorMapScreen sectorMapScreen)
    {
        if (sectorMapScreen == 0) {
            x0 = this;
            x1 = sectorMapScreen;
            goto L_20A30B8;
        }
        t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.get_SectorMap(sectorMapScreen);
        if (t1 == 0) {
            x0 = t1;
            goto L_20A30B8;
        }
        Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.SelectAndCenterOnSectorPosition(t1, 0); // tail call
        return;
        L_20A30B8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
