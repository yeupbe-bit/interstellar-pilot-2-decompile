// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 757
// ============================================================================
public sealed class FleetOrderListItem.DeleteFleetOrderHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1E85308 Offset: 0x1E85308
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
            goto L_1E8535C;
        }
        if (MEM8(method + 0x52) != 2) goto L_1E85398;
        x8 = 0xa4adb8;
        goto L_1E853DC;
        L_1E8535C:
        if (x22 != 1) goto L_1E85394;
        if (MEM8(this + 0x70) == 0) goto L_1E853AC;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1E853B8;
        if ((x0 & 1) == 0) goto L_1E853C8;
        x8 = 0xa4aed4;
        goto L_1E853DC;
        L_1E85394:
        if (x21 == 0) goto L_1E853FC;
        L_1E85398:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1E853E0;
        L_1E853AC:
        x8 = 0xa4ad94;
        goto L_1E853DC;
        L_1E853B8:
        if ((x0 & 1) == 0) goto L_1E853D4;
        x8 = 0xa4adfc;
        goto L_1E853DC;
        L_1E853C8:
        x8 = 0xa4ae88;
        goto L_1E853DC;
        L_1E853D4:
        x8 = 0xa4adcc;
        L_1E853DC:
        MEM64(this + 0x18) = x8;
        L_1E853E0:
        MEM64(this + 0x38) = 0xa4ad3c;
        return;
        L_1E853FC:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1E85414 Offset: 0x1E85414
    public virtual void Invoke(FleetOrderListItem sender, FleetOrder fleetOrder)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1E85428 Offset: 0x1E85428
    public virtual IAsyncResult BeginInvoke(FleetOrderListItem sender, FleetOrder fleetOrder, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = fleetOrder;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1E85450 Offset: 0x1E85450
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
