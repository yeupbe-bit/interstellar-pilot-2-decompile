// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 357
// ============================================================================
public sealed class ShipBuyScreen.OnShipBoughtHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x2175ED4 Offset: 0x2175ED4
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
            goto L_2175F28;
        }
        if (MEM8(method + 0x52) != 2) goto L_2175F64;
        x8 = 0xa55c24;
        goto L_2175FA8;
        L_2175F28:
        if (x22 != 1) goto L_2175F60;
        if (MEM8(this + 0x70) == 0) goto L_2175F78;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_2175F84;
        if ((x0 & 1) == 0) goto L_2175F94;
        x8 = 0xa55d40;
        goto L_2175FA8;
        L_2175F60:
        if (x21 == 0) goto L_2175FC8;
        L_2175F64:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_2175FAC;
        L_2175F78:
        x8 = 0xa55c00;
        goto L_2175FA8;
        L_2175F84:
        if ((x0 & 1) == 0) goto L_2175FA0;
        x8 = 0xa55c68;
        goto L_2175FA8;
        L_2175F94:
        x8 = 0xa55cf4;
        goto L_2175FA8;
        L_2175FA0:
        x8 = 0xa55c38;
        L_2175FA8:
        MEM64(this + 0x18) = x8;
        L_2175FAC:
        MEM64(this + 0x38) = 0xa55ba8;
        return;
        L_2175FC8:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x2175FE0 Offset: 0x2175FE0
    public virtual void Invoke(ShipBuyScreen sender, List<Unit> boughtShips)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x2175FF4 Offset: 0x2175FF4
    public virtual IAsyncResult BeginInvoke(ShipBuyScreen sender, List<Unit> boughtShips, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = boughtShips;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x217601C Offset: 0x217601C
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
