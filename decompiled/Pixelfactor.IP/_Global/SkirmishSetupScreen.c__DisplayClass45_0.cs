// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 498
// ============================================================================
private sealed class SkirmishSetupScreen.<>c__DisplayClass45_0
{
    // ---- Fields ----
    public int classId; // 0x10

    // ---- Methods ----

    // RVA: 0x21B440C Offset: 0x21B440C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21B6D2C Offset: 0x21B6D2C
    internal bool <LoadShipSelection>b__0(UnitClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21B6D4C;
        }
        return (MEM32(e + 0xC4) == this.classId ? 1 : 0);
        L_21B6D4C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
