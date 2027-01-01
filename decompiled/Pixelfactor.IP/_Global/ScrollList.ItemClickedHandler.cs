// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 241
// ============================================================================
public sealed class ScrollList.ItemClickedHandler<T_Item> : MulticastDelegate
{
    // ---- Methods ----

    public void .ctor(object object, IntPtr method) { /* no native body (RVA: -1) */ }

    // GenericInstMethod: ScrollList.ItemClickedHandler<object>..ctor
    // RVA: 0x144AAAC Offset: 0x144AAAC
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
            goto L_144AB00;
        }
        if (MEM8(method + 0x52) != 2) goto L_144AB3C;
        x8 = 0x913ed0;
        goto L_144AB80;
        L_144AB00:
        if (x22 != 1) goto L_144AB38;
        if (MEM8(this + 0x70) == 0) goto L_144AB50;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_144AB5C;
        if ((x0 & 1) == 0) goto L_144AB6C;
        x8 = 0x913fec;
        goto L_144AB80;
        L_144AB38:
        if (x21 == 0) goto L_144ABA0;
        L_144AB3C:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_144AB84;
        L_144AB50:
        x8 = 0x913eac;
        goto L_144AB80;
        L_144AB5C:
        if ((x0 & 1) == 0) goto L_144AB78;
        x8 = 0x913f14;
        goto L_144AB80;
        L_144AB6C:
        x8 = 0x913fa0;
        goto L_144AB80;
        L_144AB78:
        x8 = 0x913ee4;
        L_144AB80:
        MEM64(this + 0x18) = x8;
        L_144AB84:
        MEM64(this + 0x38) = 0x913e54;
        return;
        L_144ABA0:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    public virtual void Invoke(ScrollList<T_Item> sender, ScrollListItem<T_Item> item) { /* no native body (RVA: -1) */ }

    // GenericInstMethod: ScrollList.ItemClickedHandler<object>.Invoke
    // RVA: 0x144ABB8 Offset: 0x144ABB8
    public virtual void Invoke(ScrollList<T_Item> sender, ScrollListItem<T_Item> item)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    public virtual IAsyncResult BeginInvoke(ScrollList<T_Item> sender, ScrollListItem<T_Item> item, AsyncCallback callback, object object) { /* no native body (RVA: -1) */ }

    // GenericInstMethod: ScrollList.ItemClickedHandler<object>.BeginInvoke
    // RVA: 0x144ABCC Offset: 0x144ABCC
    public virtual IAsyncResult BeginInvoke(ScrollList<T_Item> sender, ScrollListItem<T_Item> item, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = item;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    public virtual void EndInvoke(IAsyncResult result) { /* no native body (RVA: -1) */ }

    // GenericInstMethod: ScrollList.ItemClickedHandler<object>.EndInvoke
    // RVA: 0x144ABF4 Offset: 0x144ABF4
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
