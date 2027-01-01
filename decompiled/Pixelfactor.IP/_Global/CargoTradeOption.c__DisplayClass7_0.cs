// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2251
// ============================================================================
private sealed class CargoTradeOption.<>c__DisplayClass7_0
{
    // ---- Fields ----
    public CargoPickerResult result; // 0x10

    // ---- Methods ----

    // RVA: 0x213F068 Offset: 0x213F068
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x213F36C Offset: 0x213F36C
    internal bool <TryPickItemFromCargoPicker>b__0(CommsTradeCargoItem e)
    {
        if ((*(0x3B0BEBF) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_213F39C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0BEBF) = 1;
        L_213F39C:
        if (e == 0) goto L_213F3E0;
        if (this.result == 0) goto L_213F3E0;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(e + 0x10);
            x20 = MEM64(this.result + 0x10);
            goto L_213F3C8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(e + 0x10);
        x20 = MEM64(this.result + 0x10);
        L_213F3C8:
        return UnityEngine.Object.op_Equality(x19, x20); // tail call
        L_213F3E0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
