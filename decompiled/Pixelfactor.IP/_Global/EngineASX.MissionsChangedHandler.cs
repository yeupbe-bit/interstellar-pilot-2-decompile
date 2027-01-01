// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1076
// ============================================================================
public sealed class EngineASX.MissionsChangedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F0F5A0 Offset: 0x1F0F5A0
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
            goto L_1F0F5F4;
        }
        if (MEM8(method + 0x52) != 1) goto L_1F0F5FC;
        x8 = 0xa4d804;
        goto L_1F0F670;
        L_1F0F5F4:
        if (x22 == 0) goto L_1F0F610;
        if (object == 0) goto L_1F0F690;
        L_1F0F5FC:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F0F674;
        L_1F0F610:
        if (MEM8(this + 0x70) == 0) goto L_1F0F640;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F0F64C;
        if ((x0 & 1) == 0) goto L_1F0F65C;
        x8 = 0xa4d8fc;
        goto L_1F0F670;
        L_1F0F640:
        x8 = 0xa4d7e4;
        goto L_1F0F670;
        L_1F0F64C:
        if ((x0 & 1) == 0) goto L_1F0F668;
        x8 = 0xa4d83c;
        goto L_1F0F670;
        L_1F0F65C:
        x8 = 0xa4d8c0;
        goto L_1F0F670;
        L_1F0F668:
        x8 = 0xa4d814;
        L_1F0F670:
        MEM64(this + 0x18) = x8;
        L_1F0F674:
        MEM64(this + 0x38) = 0xa4d79c;
        return;
        L_1F0F690:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F0F6A8 Offset: 0x1F0F6A8
    public virtual void Invoke(EngineASX sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F0F6BC Offset: 0x1F0F6BC
    public virtual IAsyncResult BeginInvoke(EngineASX sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F0F6DC Offset: 0x1F0F6DC
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
