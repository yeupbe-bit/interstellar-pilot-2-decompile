// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 773
// ============================================================================
public sealed class EnterValueScreen.EnterValueConfirmedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1E89CAC Offset: 0x1E89CAC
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
            goto L_1E89D00;
        }
        if (MEM8(method + 0x52) != 3) goto L_1E89D3C;
        x8 = 0xa4aff4;
        goto L_1E89D80;
        L_1E89D00:
        if (x22 != 2) goto L_1E89D38;
        if (MEM8(this + 0x70) == 0) goto L_1E89D50;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1E89D5C;
        if ((x0 & 1) == 0) goto L_1E89D6C;
        x8 = 0xa4b134;
        goto L_1E89D80;
        L_1E89D38:
        if (x21 == 0) goto L_1E89DA0;
        L_1E89D3C:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1E89D84;
        L_1E89D50:
        x8 = 0xa4afc8;
        goto L_1E89D80;
        L_1E89D5C:
        if ((x0 & 1) == 0) goto L_1E89D78;
        x8 = 0xa4b044;
        goto L_1E89D80;
        L_1E89D6C:
        x8 = 0xa4b0e0;
        goto L_1E89D80;
        L_1E89D78:
        x8 = 0xa4b010;
        L_1E89D80:
        MEM64(this + 0x18) = x8;
        L_1E89D84:
        MEM64(this + 0x38) = 0xa4af68;
        return;
        L_1E89DA0:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1E89DB8 Offset: 0x1E89DB8
    public virtual void Invoke(EnterValueScreen handler, bool enteredValue, string newValue)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1E89DD0 Offset: 0x1E89DD0
    public virtual IAsyncResult BeginInvoke(EnterValueScreen handler, bool enteredValue, string newValue, AsyncCallback callback, object object)
    {
        local_2c = (enteredValue & 1);
        if ((*(0x3B0A5A0) & 1) != 0) {
            x1 = handler;
            x19 = object;
            x2 = enteredValue;
            x20 = callback;
            x21 = this;
            x22 = newValue;
            x23 = handler;
            x24 = &slot(typeof(bool));
            x3 = newValue;
            x4 = callback;
            x5 = object;
            goto L_1E89E28;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
        *(0x3B0A5A0) = 1;
        x24 = &slot(typeof(bool));
        L_1E89E28:
        local_20 = 0;
        local_8 = handler;
        il2cpp_helper_0xB0EA88(MEM64(x24));
        local_10 = x0;
        local_18 = newValue;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1E89E6C Offset: 0x1E89E6C
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
