// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1439
// ============================================================================
private sealed class AbandonedShipsSeeder.<>c__DisplayClass5_0
{
    // ---- Fields ----
    public AbandonedShipsSeederSettings settings; // 0x10

    // ---- Methods ----

    // RVA: 0x1FEA5C4 Offset: 0x1FEA5C4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1FEA74C Offset: 0x1FEA74C
    internal bool <GetSectorPosition>b__0(Unit e)
    {
        if ((*(0x3B0B381) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_1FEA788;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitGasCloud>()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GasCloudClass>.Contains()));
        *(0x3B0B381) = 1;
        L_1FEA788:
        if (this.settings == 0) goto L_1FEA7D4;
        if (e == 0) goto L_1FEA7D4;
        t1 = UnityEngine.Component.GetComponent<object>(e);
        if (t1 == 0) {
            x0 = t1;
            goto L_1FEA7D4;
        }
        if (MEM64(this.settings + 0x18) == 0) {
            x0 = t1;
            goto L_1FEA7D4;
        }
        return System.Collections.Generic.List<object>.Contains(MEM64(this.settings + 0x18), MEM64(t1 + 0x18)); // tail call
        L_1FEA7D4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
