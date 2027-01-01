// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 924
// ============================================================================
public sealed class ScrollListBase.SelectedItemsChangedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1EAE708 Offset: 0x1EAE708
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
            goto L_1EAE75C;
        }
        if (MEM8(method + 0x52) != 1) goto L_1EAE764;
        x8 = 0xa4c7b4;
        goto L_1EAE7D8;
        L_1EAE75C:
        if (x22 == 0) goto L_1EAE778;
        if (object == 0) goto L_1EAE7F8;
        L_1EAE764:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1EAE7DC;
        L_1EAE778:
        if (MEM8(this + 0x70) == 0) goto L_1EAE7A8;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1EAE7B4;
        if ((x0 & 1) == 0) goto L_1EAE7C4;
        x8 = 0xa4c8ac;
        goto L_1EAE7D8;
        L_1EAE7A8:
        x8 = 0xa4c794;
        goto L_1EAE7D8;
        L_1EAE7B4:
        if ((x0 & 1) == 0) goto L_1EAE7D0;
        x8 = 0xa4c7ec;
        goto L_1EAE7D8;
        L_1EAE7C4:
        x8 = 0xa4c870;
        goto L_1EAE7D8;
        L_1EAE7D0:
        x8 = 0xa4c7c4;
        L_1EAE7D8:
        MEM64(this + 0x18) = x8;
        L_1EAE7DC:
        MEM64(this + 0x38) = 0xa4c74c;
        return;
        L_1EAE7F8:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1EBB878 Offset: 0x1EBB878
    public virtual void Invoke(ScrollListBase sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1EBB88C Offset: 0x1EBB88C
    public virtual IAsyncResult BeginInvoke(ScrollListBase sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1EBB8AC Offset: 0x1EBB8AC
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
