// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1469
// ============================================================================
private sealed class CreateShipsSeeder.<>c__DisplayClass12_0
{
    // ---- Fields ----
    public int creditsPerShip; // 0x10

    // ---- Methods ----

    // RVA: 0x1FF4354 Offset: 0x1FF4354
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FF53EC Offset: 0x1FF53EC
    internal bool <BuildShipsForFixedCountFactions>b__0(CreateShipsSeeder.ShipBuildLocationItem e)
    {
        if (MEM64(e) == 0) {
            x0 = this;
            x1 = e;
            goto L_1FF5410;
        }
        return (MEM32(MEM64(e) + 0xC0) <= this.creditsPerShip ? 1 : 0);
        L_1FF5410:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
