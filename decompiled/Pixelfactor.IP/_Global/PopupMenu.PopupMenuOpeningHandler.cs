// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 921
// ============================================================================
public sealed class PopupMenu.PopupMenuOpeningHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1EB8008 Offset: 0x1EB8008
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
            goto L_1EB805C;
        }
        if (MEM8(method + 0x52) != 1) goto L_1EB8064;
        x8 = 0xa4c5c8;
        goto L_1EB80D8;
        L_1EB805C:
        if (x22 == 0) goto L_1EB8078;
        if (object == 0) goto L_1EB80F8;
        L_1EB8064:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1EB80DC;
        L_1EB8078:
        if (MEM8(this + 0x70) == 0) goto L_1EB80A8;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1EB80B4;
        if ((x0 & 1) == 0) goto L_1EB80C4;
        x8 = 0xa4c6c0;
        goto L_1EB80D8;
        L_1EB80A8:
        x8 = 0xa4c5a8;
        goto L_1EB80D8;
        L_1EB80B4:
        if ((x0 & 1) == 0) goto L_1EB80D0;
        x8 = 0xa4c600;
        goto L_1EB80D8;
        L_1EB80C4:
        x8 = 0xa4c684;
        goto L_1EB80D8;
        L_1EB80D0:
        x8 = 0xa4c5d8;
        L_1EB80D8:
        MEM64(this + 0x18) = x8;
        L_1EB80DC:
        MEM64(this + 0x38) = 0xa4c554;
        return;
        L_1EB80F8:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1EBB568 Offset: 0x1EBB568
    public virtual bool Invoke(PopupMenu sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1EBB57C Offset: 0x1EBB57C
    public virtual IAsyncResult BeginInvoke(PopupMenu sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1EBB59C Offset: 0x1EBB59C
    public virtual bool EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result);
        if (x0 == 0) goto L_1EBB5C0;
        il2cpp_helper_0xB0EA8C(x0);
        return MEM8(x0);
        L_1EBB5C0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
