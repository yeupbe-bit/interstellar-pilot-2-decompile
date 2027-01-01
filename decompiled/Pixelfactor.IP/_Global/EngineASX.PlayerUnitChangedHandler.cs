// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1078
// ============================================================================
public sealed class EngineASX.PlayerUnitChangedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F0F830 Offset: 0x1F0F830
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
            goto L_1F0F884;
        }
        if (MEM8(method + 0x52) != 2) goto L_1F0F8C0;
        x8 = 0xa4dbf0;
        goto L_1F0F904;
        L_1F0F884:
        if (x22 != 1) goto L_1F0F8BC;
        if (MEM8(this + 0x70) == 0) goto L_1F0F8D4;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F0F8E0;
        if ((x0 & 1) == 0) goto L_1F0F8F0;
        x8 = 0xa4dd0c;
        goto L_1F0F904;
        L_1F0F8BC:
        if (x21 == 0) goto L_1F0F924;
        L_1F0F8C0:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F0F908;
        L_1F0F8D4:
        x8 = 0xa4dbcc;
        goto L_1F0F904;
        L_1F0F8E0:
        if ((x0 & 1) == 0) goto L_1F0F8FC;
        x8 = 0xa4dc34;
        goto L_1F0F904;
        L_1F0F8F0:
        x8 = 0xa4dcc0;
        goto L_1F0F904;
        L_1F0F8FC:
        x8 = 0xa4dc04;
        L_1F0F904:
        MEM64(this + 0x18) = x8;
        L_1F0F908:
        MEM64(this + 0x38) = 0xa4db74;
        return;
        L_1F0F924:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F0F93C Offset: 0x1F0F93C
    public virtual void Invoke(EngineASX sender, Unit oldUnit)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F0F950 Offset: 0x1F0F950
    public virtual IAsyncResult BeginInvoke(EngineASX sender, Unit oldUnit, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = oldUnit;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F0F978 Offset: 0x1F0F978
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
