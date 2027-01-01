// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1260
// ============================================================================
public sealed class DialogController.CommsStageFinishedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F70138 Offset: 0x1F70138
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
            goto L_1F7018C;
        }
        if (MEM8(method + 0x52) != 2) goto L_1F701C8;
        x8 = 0xa50cec;
        goto L_1F7020C;
        L_1F7018C:
        if (x22 != 1) goto L_1F701C4;
        if (MEM8(this + 0x70) == 0) goto L_1F701DC;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F701E8;
        if ((x0 & 1) == 0) goto L_1F701F8;
        x8 = 0xa50e08;
        goto L_1F7020C;
        L_1F701C4:
        if (x21 == 0) goto L_1F7022C;
        L_1F701C8:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F70210;
        L_1F701DC:
        x8 = 0xa50cc8;
        goto L_1F7020C;
        L_1F701E8:
        if ((x0 & 1) == 0) goto L_1F70204;
        x8 = 0xa50d30;
        goto L_1F7020C;
        L_1F701F8:
        x8 = 0xa50dbc;
        goto L_1F7020C;
        L_1F70204:
        x8 = 0xa50d00;
        L_1F7020C:
        MEM64(this + 0x18) = x8;
        L_1F70210:
        MEM64(this + 0x38) = 0xa50c70;
        return;
        L_1F7022C:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F70244 Offset: 0x1F70244
    public virtual void Invoke(DialogController sender, ICommsStage commsStage)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F70258 Offset: 0x1F70258
    public virtual IAsyncResult BeginInvoke(DialogController sender, ICommsStage commsStage, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = commsStage;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F70280 Offset: 0x1F70280
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
