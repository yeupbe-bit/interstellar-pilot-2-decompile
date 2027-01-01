// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1073
// ============================================================================
public sealed class EngineASX.UnitInitialisedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F0F200 Offset: 0x1F0F200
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
            goto L_1F0F254;
        }
        if (MEM8(method + 0x52) != 2) goto L_1F0F290;
        x8 = 0xa4d0e0;
        goto L_1F0F2D4;
        L_1F0F254:
        if (x22 != 1) goto L_1F0F28C;
        if (MEM8(this + 0x70) == 0) goto L_1F0F2A4;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F0F2B0;
        if ((x0 & 1) == 0) goto L_1F0F2C0;
        x8 = 0xa4d1fc;
        goto L_1F0F2D4;
        L_1F0F28C:
        if (x21 == 0) goto L_1F0F2F4;
        L_1F0F290:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F0F2D8;
        L_1F0F2A4:
        x8 = 0xa4d0bc;
        goto L_1F0F2D4;
        L_1F0F2B0:
        if ((x0 & 1) == 0) goto L_1F0F2CC;
        x8 = 0xa4d124;
        goto L_1F0F2D4;
        L_1F0F2C0:
        x8 = 0xa4d1b0;
        goto L_1F0F2D4;
        L_1F0F2CC:
        x8 = 0xa4d0f4;
        L_1F0F2D4:
        MEM64(this + 0x18) = x8;
        L_1F0F2D8:
        MEM64(this + 0x38) = 0xa4d064;
        return;
        L_1F0F2F4:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F0F30C Offset: 0x1F0F30C
    public virtual void Invoke(EngineASX sender, Unit unit)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F0F320 Offset: 0x1F0F320
    public virtual IAsyncResult BeginInvoke(EngineASX sender, Unit unit, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = unit;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F0F348 Offset: 0x1F0F348
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
