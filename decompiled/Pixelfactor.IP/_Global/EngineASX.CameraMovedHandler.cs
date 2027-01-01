// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1075
// ============================================================================
public sealed class EngineASX.CameraMovedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F02938 Offset: 0x1F02938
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
            goto L_1F0298C;
        }
        if (MEM8(method + 0x52) != 1) goto L_1F02994;
        x8 = 0xa4d618;
        goto L_1F02A08;
        L_1F0298C:
        if (x22 == 0) goto L_1F029A8;
        if (object == 0) goto L_1F02A28;
        L_1F02994:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F02A0C;
        L_1F029A8:
        if (MEM8(this + 0x70) == 0) goto L_1F029D8;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F029E4;
        if ((x0 & 1) == 0) goto L_1F029F4;
        x8 = 0xa4d710;
        goto L_1F02A08;
        L_1F029D8:
        x8 = 0xa4d5f8;
        goto L_1F02A08;
        L_1F029E4:
        if ((x0 & 1) == 0) goto L_1F02A00;
        x8 = 0xa4d650;
        goto L_1F02A08;
        L_1F029F4:
        x8 = 0xa4d6d4;
        goto L_1F02A08;
        L_1F02A00:
        x8 = 0xa4d628;
        L_1F02A08:
        MEM64(this + 0x18) = x8;
        L_1F02A0C:
        MEM64(this + 0x38) = 0xa4d5b0;
        return;
        L_1F02A28:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F0F560 Offset: 0x1F0F560
    public virtual void Invoke(EngineASX sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F0F574 Offset: 0x1F0F574
    public virtual IAsyncResult BeginInvoke(EngineASX sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F0F594 Offset: 0x1F0F594
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
