// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1214
// ============================================================================
private sealed class UnitExtensions.<>c__DisplayClass11_0
{
    // ---- Fields ----
    public Sector sourceSector; // 0x10

    // ---- Methods ----

    // RVA: 0x1F5C90C Offset: 0x1F5C90C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F60E44 Offset: 0x1F60E44
    internal int <OrderByDistanceFromSector>b__0(Unit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F60E64;
        }
        if (this.sourceSector == 0) {
            x0 = this.sourceSector;
            goto L_1F60E64;
        }
        return Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(this.sourceSector, MEM64(e + 0x20)); // tail call
        L_1F60E64:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
