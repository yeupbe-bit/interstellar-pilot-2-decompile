// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 919
// ============================================================================
public sealed class ModalWindow.ModalWindowOpeningHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1EBAC2C Offset: 0x1EBAC2C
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
            goto L_1EBAC80;
        }
        if (MEM8(method + 0x52) != 1) goto L_1EBAC88;
        x8 = 0xa4c3d0;
        goto L_1EBACFC;
        L_1EBAC80:
        if (x22 == 0) goto L_1EBAC9C;
        if (object == 0) goto L_1EBAD1C;
        L_1EBAC88:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1EBAD00;
        L_1EBAC9C:
        if (MEM8(this + 0x70) == 0) goto L_1EBACCC;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1EBACD8;
        if ((x0 & 1) == 0) goto L_1EBACE8;
        x8 = 0xa4c4c8;
        goto L_1EBACFC;
        L_1EBACCC:
        x8 = 0xa4c3b0;
        goto L_1EBACFC;
        L_1EBACD8:
        if ((x0 & 1) == 0) goto L_1EBACF4;
        x8 = 0xa4c408;
        goto L_1EBACFC;
        L_1EBACE8:
        x8 = 0xa4c48c;
        goto L_1EBACFC;
        L_1EBACF4:
        x8 = 0xa4c3e0;
        L_1EBACFC:
        MEM64(this + 0x18) = x8;
        L_1EBAD00:
        MEM64(this + 0x38) = 0xa4c35c;
        return;
        L_1EBAD1C:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1EBAD34 Offset: 0x1EBAD34
    public virtual bool Invoke(ModalWindow sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1EBAD48 Offset: 0x1EBAD48
    public virtual IAsyncResult BeginInvoke(ModalWindow sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1EBAD68 Offset: 0x1EBAD68
    public virtual bool EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result);
        if (x0 == 0) goto L_1EBAD8C;
        il2cpp_helper_0xB0EA8C(x0);
        return MEM8(x0);
        L_1EBAD8C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
