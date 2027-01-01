// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1077
// ============================================================================
public sealed class EngineASX.PausedChangedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F0F6E8 Offset: 0x1F0F6E8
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
            goto L_1F0F73C;
        }
        if (MEM8(method + 0x52) != 1) goto L_1F0F744;
        x8 = 0xa4d9f0;
        goto L_1F0F7B8;
        L_1F0F73C:
        if (x22 == 0) goto L_1F0F758;
        if (object == 0) goto L_1F0F7D8;
        L_1F0F744:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F0F7BC;
        L_1F0F758:
        if (MEM8(this + 0x70) == 0) goto L_1F0F788;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F0F794;
        if ((x0 & 1) == 0) goto L_1F0F7A4;
        x8 = 0xa4dae8;
        goto L_1F0F7B8;
        L_1F0F788:
        x8 = 0xa4d9d0;
        goto L_1F0F7B8;
        L_1F0F794:
        if ((x0 & 1) == 0) goto L_1F0F7B0;
        x8 = 0xa4da28;
        goto L_1F0F7B8;
        L_1F0F7A4:
        x8 = 0xa4daac;
        goto L_1F0F7B8;
        L_1F0F7B0:
        x8 = 0xa4da00;
        L_1F0F7B8:
        MEM64(this + 0x18) = x8;
        L_1F0F7BC:
        MEM64(this + 0x38) = 0xa4d988;
        return;
        L_1F0F7D8:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F0F7F0 Offset: 0x1F0F7F0
    public virtual void Invoke(EngineASX sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F0F804 Offset: 0x1F0F804
    public virtual IAsyncResult BeginInvoke(EngineASX sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F0F824 Offset: 0x1F0F824
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
