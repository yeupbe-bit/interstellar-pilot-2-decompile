// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 625
// ============================================================================
public sealed class OrderButton.OrderingHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x21DEFE0 Offset: 0x21DEFE0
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
            goto L_21DF034;
        }
        if (MEM8(method + 0x52) != 2) goto L_21DF070;
        x8 = 0xa577c4;
        goto L_21DF0B4;
        L_21DF034:
        if (x22 != 1) goto L_21DF06C;
        if (MEM8(this + 0x70) == 0) goto L_21DF084;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_21DF090;
        if ((x0 & 1) == 0) goto L_21DF0A0;
        x8 = 0xa578e0;
        goto L_21DF0B4;
        L_21DF06C:
        if (x21 == 0) goto L_21DF0D4;
        L_21DF070:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_21DF0B8;
        L_21DF084:
        x8 = 0xa577a0;
        goto L_21DF0B4;
        L_21DF090:
        if ((x0 & 1) == 0) goto L_21DF0AC;
        x8 = 0xa57808;
        goto L_21DF0B4;
        L_21DF0A0:
        x8 = 0xa57894;
        goto L_21DF0B4;
        L_21DF0AC:
        x8 = 0xa577d8;
        L_21DF0B4:
        MEM64(this + 0x18) = x8;
        L_21DF0B8:
        MEM64(this + 0x38) = 0xa57748;
        return;
        L_21DF0D4:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x21DF0EC Offset: 0x21DF0EC
    public virtual void Invoke(OrderButton sender, out bool stack)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x21DF100 Offset: 0x21DF100
    public virtual IAsyncResult BeginInvoke(OrderButton sender, out bool stack, AsyncCallback callback, object object)
    {
        if ((*(0x3B0C511) & 1) != 0) {
            x19 = object;
            x2 = stack;
            x20 = callback;
            x21 = this;
            x22 = stack;
            x23 = sender;
            x24 = &slot(typeof(bool));
            x3 = callback;
            x4 = object;
            goto L_21DF150;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
        *(0x3B0C511) = 1;
        x24 = &slot(typeof(bool));
        L_21DF150:
        local_18 = 0;
        local_8 = sender;
        il2cpp_helper_0xB0EA88(MEM64(x24));
        local_10 = x0;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x21DF194 Offset: 0x21DF194
    public virtual void EndInvoke(out bool stack, IAsyncResult result)
    {
        local_8 = stack;
        il2cpp_helper_0xB0E918(result);
        return;
    }
}
