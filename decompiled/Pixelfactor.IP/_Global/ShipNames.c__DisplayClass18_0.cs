// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1254
// ============================================================================
private sealed class ShipNames.<>c__DisplayClass18_0
{
    // ---- Fields ----
    public string value; // 0x10

    // ---- Methods ----

    // RVA: 0x1F6BB24 Offset: 0x1F6BB24
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F6BCDC Offset: 0x1F6BCDC
    internal bool <ContainsShipName>b__0(ShipName e)
    {
        return System.String.Equals(this.value, MEM64(e + 0x8), 3); // tail call
    }
}
