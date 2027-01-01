// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 515
// ============================================================================
private sealed class ShipScanScreen.<>c__DisplayClass34_0
{
    // ---- Fields ----
    public float totalYield; // 0x10

    // ---- Methods ----

    // RVA: 0x21BA280 Offset: 0x21BA280
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21BA42C Offset: 0x21BA42C
    internal string <GetAsteroidYieldTypes>b__2(AsteroidYieldItem e)
    {
        if ((*(0x3B0C372) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_21BA46C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
        IL2CPP_RUNTIME_CLASS_INIT("{0} {1:P0}" /* string literal */);
        *(0x3B0C372) = 1;
        L_21BA46C:
        if (e == 0) goto L_21BA4D0;
        if (MEM64(e + 0x10) == 0) goto L_21BA4D0;
        local_c = (MEM32(e + 0x18) / this.totalYield);
        il2cpp_helper_0xB0EA88(typeof(float));
        t1 = System.String.Format("{0} {1:P0}" /* string literal */, MEM64(MEM64(e + 0x10) + 0x30), x0);
        return t1;
        L_21BA4D0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
