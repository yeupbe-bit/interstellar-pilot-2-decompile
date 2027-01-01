// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1081
// ============================================================================
public sealed class EngineASX.UnitHangarChangedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F0FC2C Offset: 0x1F0FC2C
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
            goto L_1F0FC80;
        }
        if (MEM8(method + 0x52) != 4) goto L_1F0FCBC;
        x8 = 0xa4e294;
        goto L_1F0FD00;
        L_1F0FC80:
        if (x22 != 3) goto L_1F0FCB8;
        if (MEM8(this + 0x70) == 0) goto L_1F0FCD0;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F0FCDC;
        if ((x0 & 1) == 0) goto L_1F0FCEC;
        x8 = 0xa4e3f0;
        goto L_1F0FD00;
        L_1F0FCB8:
        if (x21 == 0) goto L_1F0FD20;
        L_1F0FCBC:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F0FD04;
        L_1F0FCD0:
        x8 = 0xa4e268;
        goto L_1F0FD00;
        L_1F0FCDC:
        if ((x0 & 1) == 0) goto L_1F0FCF8;
        x8 = 0xa4e2e8;
        goto L_1F0FD00;
        L_1F0FCEC:
        x8 = 0xa4e38c;
        goto L_1F0FD00;
        L_1F0FCF8:
        x8 = 0xa4e2b0;
        L_1F0FD00:
        MEM64(this + 0x18) = x8;
        L_1F0FD04:
        MEM64(this + 0x38) = 0xa4e1f8;
        return;
        L_1F0FD20:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F0FD38 Offset: 0x1F0FD38
    public virtual void Invoke(EngineASX engine, Unit unit, UnitHangarBay oldBay, UnitHangarBay newBay)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F0FD4C Offset: 0x1F0FD4C
    public virtual IAsyncResult BeginInvoke(EngineASX engine, Unit unit, UnitHangarBay oldBay, UnitHangarBay newBay, AsyncCallback callback, object object)
    {
        local_28 = 0;
        local_30 = x30;
        local_8 = engine;
        local_10 = unit;
        local_18 = oldBay;
        local_20 = newBay;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F0FD78 Offset: 0x1F0FD78
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
