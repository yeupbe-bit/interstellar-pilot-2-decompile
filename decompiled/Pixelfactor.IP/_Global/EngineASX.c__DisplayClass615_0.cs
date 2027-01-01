// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1088
// ============================================================================
private sealed class EngineASX.<>c__DisplayClass615_0
{
    // ---- Fields ----
    public MissionType missionType; // 0x10

    // ---- Methods ----

    // RVA: 0x1F10400 Offset: 0x1F10400
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F10408 Offset: 0x1F10408
    internal bool <InstantiateMission>b__0(Mission e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F1043C;
        }
        t1 = INDIRECT_CALL(MEM64(MEM64(e) + 0x198))(e, MEM64(MEM64(e) + 0x1A0), x2, x3, x4, x5, x6, x7);
        return (t1 == this.missionType ? 1 : 0);
        L_1F1043C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
