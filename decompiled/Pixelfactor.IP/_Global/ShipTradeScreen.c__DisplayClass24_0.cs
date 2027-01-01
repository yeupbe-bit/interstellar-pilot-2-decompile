// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 259
// ============================================================================
private sealed class ShipTradeScreen.<>c__DisplayClass24_0
{
    // ---- Fields ----
    public CustomUnitVariant customVariant; // 0x10

    // ---- Methods ----

    // RVA: 0x20AD908 Offset: 0x20AD908
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20ADAD0 Offset: 0x20ADAD0
    internal bool <GetItems>b__2(ShipTraderItemWrapper e)
    {
        if ((*(0x3B0B97A) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = this;
            x20 = e;
            goto L_20ADB00;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B97A) = 1;
        L_20ADB00:
        if (e == 0) goto L_20ADB6C;
        if (MEM64(e + 0x28) == 0) goto L_20ADB6C;
        if (MEM8(MEM64(e + 0x28) + 0xA8) == 0) goto L_20ADB5C;
        if (this.customVariant == 0) goto L_20ADB6C;
        if (MEM64(this.customVariant + 0x20) == 0) goto L_20ADB6C;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(MEM64(e + 0x28) + 0xD8);
            x20 = MEM64(MEM64(this.customVariant + 0x20) + 0xD8);
            goto L_20ADB44;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(MEM64(e + 0x28) + 0xD8);
        x20 = MEM64(MEM64(this.customVariant + 0x20) + 0xD8);
        L_20ADB44:
        return UnityEngine.Object.op_Equality(x19, x20); // tail call
        L_20ADB5C:
        return 0;
        L_20ADB6C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
