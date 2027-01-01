// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 396
// ============================================================================
public sealed class UnitPickerScreen.UnitPickedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x2187A60 Offset: 0x2187A60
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
            goto L_2187AB4;
        }
        if (MEM8(method + 0x52) != 3) goto L_2187AF0;
        x8 = 0xa5608c;
        goto L_2187B34;
        L_2187AB4:
        if (x22 != 2) goto L_2187AEC;
        if (MEM8(this + 0x70) == 0) goto L_2187B04;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_2187B10;
        if ((x0 & 1) == 0) goto L_2187B20;
        x8 = 0xa561cc;
        goto L_2187B34;
        L_2187AEC:
        if (x21 == 0) goto L_2187B54;
        L_2187AF0:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_2187B38;
        L_2187B04:
        x8 = 0xa56060;
        goto L_2187B34;
        L_2187B10:
        if ((x0 & 1) == 0) goto L_2187B2C;
        x8 = 0xa560dc;
        goto L_2187B34;
        L_2187B20:
        x8 = 0xa56178;
        goto L_2187B34;
        L_2187B2C:
        x8 = 0xa560a8;
        L_2187B34:
        MEM64(this + 0x18) = x8;
        L_2187B38:
        MEM64(this + 0x38) = 0xa56000;
        return;
        L_2187B54:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x2187B6C Offset: 0x2187B6C
    public virtual void Invoke(UnitPickerScreen sender, bool result, UnitPickerItem item)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x2187B84 Offset: 0x2187B84
    public virtual IAsyncResult BeginInvoke(UnitPickerScreen sender, bool result, UnitPickerItem item, AsyncCallback callback, object object)
    {
        local_2c = (result & 1);
        if ((*(0x3B0C196) & 1) != 0) {
            x1 = sender;
            x19 = object;
            x2 = result;
            x20 = callback;
            x21 = this;
            x22 = item;
            x23 = sender;
            x24 = &slot(typeof(bool));
            x3 = item;
            x4 = callback;
            x5 = object;
            goto L_2187BDC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
        *(0x3B0C196) = 1;
        x24 = &slot(typeof(bool));
        L_2187BDC:
        local_20 = 0;
        local_8 = sender;
        il2cpp_helper_0xB0EA88(MEM64(x24));
        local_10 = x0;
        local_18 = item;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x2187C20 Offset: 0x2187C20
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
