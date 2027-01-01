// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1983
// ============================================================================
private sealed class FactionLeaderPicker.<>c__DisplayClass1_0
{
    // ---- Fields ----
    public Person person; // 0x10

    // ---- Methods ----

    // RVA: 0x20FAC60 Offset: 0x20FAC60
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20FAC68 Offset: 0x20FAC68
    internal bool <PickBasedOnRank>b__0(PilotRankingSystemRank e)
    {
        if ((*(0x3B0BC3B) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_20FAC98;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0BC3B) = 1;
        L_20FAC98:
        if (e == 0) goto L_20FACDC;
        if (this.person == 0) goto L_20FACDC;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(e + 0x10);
            x20 = MEM64(this.person + 0x38);
            goto L_20FACC4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(e + 0x10);
        x20 = MEM64(this.person + 0x38);
        L_20FACC4:
        return UnityEngine.Object.op_Equality(x19, x20); // tail call
        L_20FACDC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
