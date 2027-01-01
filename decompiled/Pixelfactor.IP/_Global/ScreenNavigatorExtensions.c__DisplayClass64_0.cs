// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 222
// ============================================================================
private sealed class ScreenNavigatorExtensions.<>c__DisplayClass64_0
{
    // ---- Fields ----
    public Unit unit; // 0x10

    // ---- Methods ----

    // RVA: 0x20A3050 Offset: 0x20A3050
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20A3058 Offset: 0x20A3058
    internal void <ShowSectorMapScreenShowingUnit>b__0(SectorMapScreen sectorMapScreen)
    {
        if (sectorMapScreen == 0) {
            x0 = this;
            x1 = sectorMapScreen;
            goto L_20A307C;
        }
        if (MEM64(sectorMapScreen + 0xB8) == 0) goto L_20A307C;
        Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.SelectAndCenterOnUnit(MEM64(sectorMapScreen + 0xB8), this.unit); // tail call
        return;
        L_20A307C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
