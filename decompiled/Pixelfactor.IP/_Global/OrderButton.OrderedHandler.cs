// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 624
// ============================================================================
public sealed class OrderButton.OrderedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x21DEE98 Offset: 0x21DEE98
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
            goto L_21DEEEC;
        }
        if (MEM8(method + 0x52) != 1) goto L_21DEEF4;
        x8 = 0xa575c4;
        goto L_21DEF68;
        L_21DEEEC:
        if (x22 == 0) goto L_21DEF08;
        if (object == 0) goto L_21DEF88;
        L_21DEEF4:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_21DEF6C;
        L_21DEF08:
        if (MEM8(this + 0x70) == 0) goto L_21DEF38;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_21DEF44;
        if ((x0 & 1) == 0) goto L_21DEF54;
        x8 = 0xa576bc;
        goto L_21DEF68;
        L_21DEF38:
        x8 = 0xa575a4;
        goto L_21DEF68;
        L_21DEF44:
        if ((x0 & 1) == 0) goto L_21DEF60;
        x8 = 0xa575fc;
        goto L_21DEF68;
        L_21DEF54:
        x8 = 0xa57680;
        goto L_21DEF68;
        L_21DEF60:
        x8 = 0xa575d4;
        L_21DEF68:
        MEM64(this + 0x18) = x8;
        L_21DEF6C:
        MEM64(this + 0x38) = 0xa5755c;
        return;
        L_21DEF88:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x21DEFA0 Offset: 0x21DEFA0
    public virtual void Invoke(OrderButton sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x21DEFB4 Offset: 0x21DEFB4
    public virtual IAsyncResult BeginInvoke(OrderButton sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x21DEFD4 Offset: 0x21DEFD4
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
