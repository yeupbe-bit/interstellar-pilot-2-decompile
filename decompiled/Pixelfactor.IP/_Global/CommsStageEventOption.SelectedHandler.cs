// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2208
// ============================================================================
public sealed class CommsStageEventOption.SelectedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x2135B0C Offset: 0x2135B0C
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
            goto L_2135B60;
        }
        if (MEM8(method + 0x52) != 2) goto L_2135B9C;
        x8 = 0xa542ec;
        goto L_2135BE0;
        L_2135B60:
        if (x22 != 1) goto L_2135B98;
        if (MEM8(this + 0x70) == 0) goto L_2135BB0;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_2135BBC;
        if ((x0 & 1) == 0) goto L_2135BCC;
        x8 = 0xa54408;
        goto L_2135BE0;
        L_2135B98:
        if (x21 == 0) goto L_2135C00;
        L_2135B9C:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_2135BE4;
        L_2135BB0:
        x8 = 0xa542c8;
        goto L_2135BE0;
        L_2135BBC:
        if ((x0 & 1) == 0) goto L_2135BD8;
        x8 = 0xa54330;
        goto L_2135BE0;
        L_2135BCC:
        x8 = 0xa543bc;
        goto L_2135BE0;
        L_2135BD8:
        x8 = 0xa54300;
        L_2135BE0:
        MEM64(this + 0x18) = x8;
        L_2135BE4:
        MEM64(this + 0x38) = 0xa54270;
        return;
        L_2135C00:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x2135C18 Offset: 0x2135C18
    public virtual void Invoke(CommsStageEventOption option, ICommsController commsController)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x2135C2C Offset: 0x2135C2C
    public virtual IAsyncResult BeginInvoke(CommsStageEventOption option, ICommsController commsController, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = option;
        local_10 = commsController;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x2135C54 Offset: 0x2135C54
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
