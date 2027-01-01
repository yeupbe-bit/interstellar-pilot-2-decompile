// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1084
// ============================================================================
public sealed class EngineASX.UnitConstructedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F1003C Offset: 0x1F1003C
    public void .ctor(object object, IntPtr method)
    {
        MEM64(this + 0x28) = method;
        MEM64(this + 0x10) = MEM64(method + 0x8);
        MEM64(this + 0x20) = object;
        IL2CPP_WRITE_BARRIER((this + 0x20), object);
        MEM64(this + 0x40) = this;
        il2cpp_helper_0xB0EA08(method);
        if ((x0 & 1) == 0) {
            x19 = this;
            x20 = method;
            x21 = object;
            x22 = MEM8(method + 0x52);
            goto L_1F10090;
        }
        if (MEM8(method + 0x52) != 2) goto L_1F100CC;
        x8 = 0xa4ead8;
        goto L_1F10110;
        L_1F10090:
        if (x22 != 1) goto L_1F100C8;
        if (MEM8(this + 0x70) == 0) goto L_1F100E0;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F100EC;
        if ((x0 & 1) == 0) goto L_1F100FC;
        x8 = 0xa4ebf4;
        goto L_1F10110;
        L_1F100C8:
        if (x21 == 0) goto L_1F10130;
        L_1F100CC:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F10114;
        L_1F100E0:
        x8 = 0xa4eab4;
        goto L_1F10110;
        L_1F100EC:
        if ((x0 & 1) == 0) goto L_1F10108;
        x8 = 0xa4eb1c;
        goto L_1F10110;
        L_1F100FC:
        x8 = 0xa4eba8;
        goto L_1F10110;
        L_1F10108:
        x8 = 0xa4eaec;
        L_1F10110:
        MEM64(this + 0x18) = x8;
        L_1F10114:
        MEM64(this + 0x38) = 0xa4ea5c;
        return;
        L_1F10130:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F10148 Offset: 0x1F10148
    public virtual void Invoke(EngineASX engine, Unit unit)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F1015C Offset: 0x1F1015C
    public virtual IAsyncResult BeginInvoke(EngineASX engine, Unit unit, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = engine;
        local_10 = unit;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F10184 Offset: 0x1F10184
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
