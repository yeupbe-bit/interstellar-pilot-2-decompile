// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1549
// ============================================================================
private sealed class BanditSprinklerSeeder.<>c__DisplayClass2_0
{
    // ---- Fields ----
    public float maxShipCombatRating; // 0x10

    // ---- Methods ----

    // RVA: 0x200F374 Offset: 0x200F374
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x200F624 Offset: 0x200F624
    internal bool <SeedInSector>b__0(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_200F644;
        }
        return (MEM32(e + 0x54) < 0 ? 1 : 0);
        L_200F644:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
