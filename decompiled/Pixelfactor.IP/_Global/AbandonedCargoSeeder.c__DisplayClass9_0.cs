// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1560
// ============================================================================
private sealed class AbandonedCargoSeeder.<>c__DisplayClass9_0
{
    // ---- Fields ----
    public AbandonedCargoSeederSettings settings; // 0x10

    // ---- Methods ----

    // RVA: 0x20121F8 Offset: 0x20121F8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2012924 Offset: 0x2012924
    internal bool <GetSectorPosition>b__0(Unit e)
    {
        if ((*(0x3B0B475) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_2012960;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitGasCloud>()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GasCloudClass>.Contains()));
        *(0x3B0B475) = 1;
        L_2012960:
        if (this.settings == 0) goto L_20129AC;
        if (e == 0) goto L_20129AC;
        t1 = UnityEngine.Component.GetComponent<object>(e);
        if (t1 == 0) {
            x0 = t1;
            goto L_20129AC;
        }
        if (MEM64(this.settings + 0x30) == 0) {
            x0 = t1;
            goto L_20129AC;
        }
        return System.Collections.Generic.List<object>.Contains(MEM64(this.settings + 0x30), MEM64(t1 + 0x18)); // tail call
        L_20129AC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
