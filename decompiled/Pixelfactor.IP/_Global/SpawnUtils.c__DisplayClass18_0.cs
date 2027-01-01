// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 955
// ============================================================================
private sealed class SpawnUtils.<>c__DisplayClass18_0
{
    // ---- Fields ----
    public float minCombatRating; // 0x10
    public float maxCombatRating; // 0x14

    // ---- Methods ----

    // RVA: 0x1EC9B14 Offset: 0x1EC9B14
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EC9B1C Offset: 0x1EC9B1C
    internal bool <SpawnCombatShips>b__0(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EC9BA0;
        }
        if (MEM8(e + 0xA8) == 0) goto L_1EC9B80;
        t1 = Pixelfactor.IP.Engine.UnitClass.get_IsBarebonesShip(e);
        if ((t1 & 1) != 0) goto L_1EC9B80;
        if (MEM8(e + 0xAB) == 0) goto L_1EC9B80;
        if (MEM32(e + 0xE0) != 1) goto L_1EC9B80;
        if (MEM32(e + 0xA0) != 0) goto L_1EC9B80;
        if (MEM32(e + 0x54) < this.minCombatRating) goto L_1EC9B80;
        if (MEM32(e + 0x54) <= this.maxCombatRating) {
            x19 = e;
            goto L_1EC9B90;
        }
        L_1EC9B80:
        x0 = 0;
        L_1EC9B84:
        return x0;
        L_1EC9B90:
        x0 = (MEM8(e + 0x49) != 0 ? 1 : 0);
        goto L_1EC9B84;
        L_1EC9BA0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
