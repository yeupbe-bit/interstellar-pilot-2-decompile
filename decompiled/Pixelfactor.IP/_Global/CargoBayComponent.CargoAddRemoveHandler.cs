// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2129
// ============================================================================
public sealed class CargoBayComponent.CargoAddRemoveHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x2120178 Offset: 0x2120178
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
            goto L_21201CC;
        }
        if (MEM8(method + 0x52) != 3) goto L_2120208;
        x8 = 0xa53fa0;
        goto L_212024C;
        L_21201CC:
        if (x22 != 2) goto L_2120204;
        if (MEM8(this + 0x70) == 0) goto L_212021C;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_2120228;
        if ((x0 & 1) == 0) goto L_2120238;
        x8 = 0xa540dc;
        goto L_212024C;
        L_2120204:
        if (x21 == 0) goto L_212026C;
        L_2120208:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_2120250;
        L_212021C:
        x8 = 0xa53f78;
        goto L_212024C;
        L_2120228:
        if ((x0 & 1) == 0) goto L_2120244;
        x8 = 0xa53fec;
        goto L_212024C;
        L_2120238:
        x8 = 0xa54088;
        goto L_212024C;
        L_2120244:
        x8 = 0xa53fb8;
        L_212024C:
        MEM64(this + 0x18) = x8;
        L_2120250:
        MEM64(this + 0x38) = 0xa53f18;
        return;
        L_212026C:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x2120284 Offset: 0x2120284
    public virtual void Invoke(CargoBayComponent cargoBay, CargoClass cargoClass, int quantityChange)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x2120298 Offset: 0x2120298
    public virtual IAsyncResult BeginInvoke(CargoBayComponent cargoBay, CargoClass cargoClass, int quantityChange, AsyncCallback callback, object object)
    {
        local_2c = quantityChange;
        if ((*(0x3B0BD76) & 1) != 0) {
            x1 = cargoBay;
            x19 = object;
            x2 = cargoClass;
            x20 = callback;
            x21 = this;
            x22 = cargoClass;
            x23 = cargoBay;
            x24 = &slot(typeof(int));
            x3 = quantityChange;
            x4 = callback;
            x5 = object;
            goto L_21202EC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
        *(0x3B0BD76) = 1;
        x24 = &slot(typeof(int));
        L_21202EC:
        local_8 = cargoBay;
        local_10 = cargoClass;
        local_20 = 0;
        il2cpp_helper_0xB0EA88(MEM64(x24));
        local_18 = x0;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x2120330 Offset: 0x2120330
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
