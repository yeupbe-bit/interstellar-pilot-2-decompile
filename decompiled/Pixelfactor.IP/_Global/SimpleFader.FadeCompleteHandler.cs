// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 262
// ============================================================================
public sealed class SimpleFader.FadeCompleteHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x20ADFA0 Offset: 0x20ADFA0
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
            goto L_20ADFF4;
        }
        if (MEM8(method + 0x52) != 1) goto L_20ADFFC;
        x8 = 0xa52ef8;
        goto L_20AE070;
        L_20ADFF4:
        if (x22 == 0) goto L_20AE010;
        if (object == 0) goto L_20AE090;
        L_20ADFFC:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_20AE074;
        L_20AE010:
        if (MEM8(this + 0x70) == 0) goto L_20AE040;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_20AE04C;
        if ((x0 & 1) == 0) goto L_20AE05C;
        x8 = 0xa52ff0;
        goto L_20AE070;
        L_20AE040:
        x8 = 0xa52ed8;
        goto L_20AE070;
        L_20AE04C:
        if ((x0 & 1) == 0) goto L_20AE068;
        x8 = 0xa52f30;
        goto L_20AE070;
        L_20AE05C:
        x8 = 0xa52fb4;
        goto L_20AE070;
        L_20AE068:
        x8 = 0xa52f08;
        L_20AE070:
        MEM64(this + 0x18) = x8;
        L_20AE074:
        MEM64(this + 0x38) = 0xa52e90;
        return;
        L_20AE090:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x20AE0A8 Offset: 0x20AE0A8
    public virtual void Invoke(SimpleFader sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x20AE0BC Offset: 0x20AE0BC
    public virtual IAsyncResult BeginInvoke(SimpleFader sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x20AE0DC Offset: 0x20AE0DC
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
