// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 347
// ============================================================================
public sealed class ScreenBase.NavigatingBackHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x2170B40 Offset: 0x2170B40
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
            goto L_2170B94;
        }
        if (MEM8(method + 0x52) != 2) goto L_2170BD0;
        x8 = 0xa55374;
        goto L_2170C14;
        L_2170B94:
        if (x22 != 1) goto L_2170BCC;
        if (MEM8(this + 0x70) == 0) goto L_2170BE4;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_2170BF0;
        if ((x0 & 1) == 0) goto L_2170C00;
        x8 = 0xa55490;
        goto L_2170C14;
        L_2170BCC:
        if (x21 == 0) goto L_2170C34;
        L_2170BD0:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_2170C18;
        L_2170BE4:
        x8 = 0xa55350;
        goto L_2170C14;
        L_2170BF0:
        if ((x0 & 1) == 0) goto L_2170C0C;
        x8 = 0xa553b8;
        goto L_2170C14;
        L_2170C00:
        x8 = 0xa55444;
        goto L_2170C14;
        L_2170C0C:
        x8 = 0xa55388;
        L_2170C14:
        MEM64(this + 0x18) = x8;
        L_2170C18:
        MEM64(this + 0x38) = 0xa552f8;
        return;
        L_2170C34:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x2170C4C Offset: 0x2170C4C
    public virtual void Invoke(ScreenBase sender, ref bool cancel)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x2170C60 Offset: 0x2170C60
    public virtual IAsyncResult BeginInvoke(ScreenBase sender, ref bool cancel, AsyncCallback callback, object object)
    {
        if ((*(0x3B0C0B1) & 1) != 0) {
            x19 = object;
            x2 = cancel;
            x20 = callback;
            x21 = this;
            x22 = cancel;
            x23 = sender;
            x24 = &slot(typeof(bool));
            x3 = callback;
            x4 = object;
            goto L_2170CB0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
        *(0x3B0C0B1) = 1;
        x24 = &slot(typeof(bool));
        L_2170CB0:
        local_18 = 0;
        local_8 = sender;
        il2cpp_helper_0xB0EA88(MEM64(x24));
        local_10 = x0;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x2170CF4 Offset: 0x2170CF4
    public virtual void EndInvoke(ref bool cancel, IAsyncResult result)
    {
        local_8 = cancel;
        il2cpp_helper_0xB0E918(result);
        return;
    }
}
