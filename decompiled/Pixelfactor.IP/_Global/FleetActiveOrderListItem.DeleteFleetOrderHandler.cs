// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 755
// ============================================================================
public sealed class FleetActiveOrderListItem.DeleteFleetOrderHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1E84B98 Offset: 0x1E84B98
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
            goto L_1E84BEC;
        }
        if (MEM8(method + 0x52) != 2) goto L_1E84C28;
        x8 = 0xa4ab8c;
        goto L_1E84C6C;
        L_1E84BEC:
        if (x22 != 1) goto L_1E84C24;
        if (MEM8(this + 0x70) == 0) goto L_1E84C3C;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1E84C48;
        if ((x0 & 1) == 0) goto L_1E84C58;
        x8 = 0xa4aca8;
        goto L_1E84C6C;
        L_1E84C24:
        if (x21 == 0) goto L_1E84C8C;
        L_1E84C28:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1E84C70;
        L_1E84C3C:
        x8 = 0xa4ab68;
        goto L_1E84C6C;
        L_1E84C48:
        if ((x0 & 1) == 0) goto L_1E84C64;
        x8 = 0xa4abd0;
        goto L_1E84C6C;
        L_1E84C58:
        x8 = 0xa4ac5c;
        goto L_1E84C6C;
        L_1E84C64:
        x8 = 0xa4aba0;
        L_1E84C6C:
        MEM64(this + 0x18) = x8;
        L_1E84C70:
        MEM64(this + 0x38) = 0xa4ab10;
        return;
        L_1E84C8C:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1E84CA4 Offset: 0x1E84CA4
    public virtual void Invoke(FleetActiveOrderListItem sender, ActiveFleetOrder activeFleetOrder)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1E84CB8 Offset: 0x1E84CB8
    public virtual IAsyncResult BeginInvoke(FleetActiveOrderListItem sender, ActiveFleetOrder activeFleetOrder, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = activeFleetOrder;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1E84CE0 Offset: 0x1E84CE0
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
