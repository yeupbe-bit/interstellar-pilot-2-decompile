// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2117
// ============================================================================
private sealed class CustomUnitVariantHelper.<>c__DisplayClass10_0
{
    // ---- Fields ----
    public ProjectileClass compatibleProjectile; // 0x10

    // ---- Methods ----

    // RVA: 0x211AE24 Offset: 0x211AE24
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x211BC34 Offset: 0x211BC34
    internal bool <GetDefaultCompatibleCargoItems>b__0(CargoBayItem e)
    {
        if ((*(0x3B0BD42) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_211BC64;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0BD42) = 1;
        L_211BC64:
        if (e == 0) goto L_211BCA8;
        if (this.compatibleProjectile == 0) goto L_211BCA8;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(e + 0x10);
            x20 = MEM64(this.compatibleProjectile + 0x38);
            goto L_211BC90;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(e + 0x10);
        x20 = MEM64(this.compatibleProjectile + 0x38);
        L_211BC90:
        return UnityEngine.Object.op_Equality(x19, x20); // tail call
        L_211BCA8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
