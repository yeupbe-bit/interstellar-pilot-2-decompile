// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 225
// ============================================================================
private sealed class ScreenNavigatorExtensions.<>c__DisplayClass66_0
{
    // ---- Fields ----
    public Vector3 sectorPosition; // 0x10

    // ---- Methods ----

    // RVA: 0x20A323C Offset: 0x20A323C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20A3244 Offset: 0x20A3244
    internal void <ShowSectorMapScreenShowingSectorPosition>b__0(SectorMapScreen sectorMapScreen)
    {
        if (sectorMapScreen == 0) {
            x0 = this;
            x1 = sectorMapScreen;
            goto L_20A3274;
        }
        t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.get_SectorMap(sectorMapScreen);
        if (t1 == 0) {
            x0 = t1;
            goto L_20A3274;
        }
        Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.SelectAndCenterOnSectorPosition(t1, 0); // tail call
        return;
        L_20A3274:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
