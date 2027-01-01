// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 265
// ============================================================================
public sealed class SimpleListSelection.SelectedItemChangedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x20AE8B0 Offset: 0x20AE8B0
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
            goto L_20AE904;
        }
        if (MEM8(method + 0x52) != 2) goto L_20AE940;
        x8 = 0xa530f8;
        goto L_20AE984;
        L_20AE904:
        if (x22 != 1) goto L_20AE93C;
        if (MEM8(this + 0x70) == 0) goto L_20AE954;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_20AE960;
        if ((x0 & 1) == 0) goto L_20AE970;
        x8 = 0xa53214;
        goto L_20AE984;
        L_20AE93C:
        if (x21 == 0) goto L_20AE9A4;
        L_20AE940:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_20AE988;
        L_20AE954:
        x8 = 0xa530d4;
        goto L_20AE984;
        L_20AE960:
        if ((x0 & 1) == 0) goto L_20AE97C;
        x8 = 0xa5313c;
        goto L_20AE984;
        L_20AE970:
        x8 = 0xa531c8;
        goto L_20AE984;
        L_20AE97C:
        x8 = 0xa5310c;
        L_20AE984:
        MEM64(this + 0x18) = x8;
        L_20AE988:
        MEM64(this + 0x38) = 0xa5307c;
        return;
        L_20AE9A4:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x20AE9BC Offset: 0x20AE9BC
    public virtual void Invoke(SimpleListSelection sender, SimpleListSelectionItem oldItem)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x20AE9D0 Offset: 0x20AE9D0
    public virtual IAsyncResult BeginInvoke(SimpleListSelection sender, SimpleListSelectionItem oldItem, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = oldItem;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x20AE9F8 Offset: 0x20AE9F8
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
