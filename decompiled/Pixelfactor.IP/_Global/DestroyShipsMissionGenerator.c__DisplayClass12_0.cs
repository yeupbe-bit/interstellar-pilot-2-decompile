// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1776
// ============================================================================
private sealed class DestroyShipsMissionGenerator.<>c__DisplayClass12_0
{
    // ---- Fields ----
    public float maxEnemyShipNetWorth; // 0x10

    // ---- Methods ----

    // RVA: 0x20798F0 Offset: 0x20798F0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2079D0C Offset: 0x2079D0C
    internal bool <GetTargetShipsForFaction>b__0(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2079D64;
        }
        if (MEM8(e + 0xA8) == 0) goto L_2079D58;
        if (MEM8(e + 0xAB) == 0) goto L_2079D58;
        if (MEM32(e + 0xE0) != 1) goto L_2079D58;
        if (this.maxEnemyShipNetWorth <= (float)(MEM32(e + 0xC0))) goto L_2079D58;
        t1 = Pixelfactor.IP.Engine.UnitClass.get_Purposes(e);
        x0 = (t1 & 1);
        goto L_2079D5C;
        L_2079D58:
        x0 = 0;
        L_2079D5C:
        return x0;
        L_2079D64:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
