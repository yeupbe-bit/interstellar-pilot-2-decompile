// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 243
// ============================================================================
public sealed class ScrollList.SelectedItemChangedHandler<T_Item> : MulticastDelegate
{
    // ---- Methods ----

    public void .ctor(object object, IntPtr method) { /* no native body (RVA: -1) */ }

    // GenericInstMethod: ScrollList.SelectedItemChangedHandler<object>..ctor
    // RVA: 0x1896C04 Offset: 0x1896C04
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
            goto L_1896C58;
        }
        if (MEM8(method + 0x52) != 3) goto L_1896C94;
        x8 = 0x92c078;
        goto L_1896CD8;
        L_1896C58:
        if (x22 != 2) goto L_1896C90;
        if (MEM8(this + 0x70) == 0) goto L_1896CA8;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1896CB4;
        if ((x0 & 1) == 0) goto L_1896CC4;
        x8 = 0x92c1b4;
        goto L_1896CD8;
        L_1896C90:
        if (x21 == 0) goto L_1896CF8;
        L_1896C94:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1896CDC;
        L_1896CA8:
        x8 = 0x92c050;
        goto L_1896CD8;
        L_1896CB4:
        if ((x0 & 1) == 0) goto L_1896CD0;
        x8 = 0x92c0c4;
        goto L_1896CD8;
        L_1896CC4:
        x8 = 0x92c160;
        goto L_1896CD8;
        L_1896CD0:
        x8 = 0x92c090;
        L_1896CD8:
        MEM64(this + 0x18) = x8;
        L_1896CDC:
        MEM64(this + 0x38) = 0x92bff0;
        return;
        L_1896CF8:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    public virtual void Invoke(ScrollList<T_Item> sender, T_Item oldItem, T_Item newItem) { /* no native body (RVA: -1) */ }

    // GenericInstMethod: ScrollList.SelectedItemChangedHandler<object>.Invoke
    // RVA: 0x1896D10 Offset: 0x1896D10
    public virtual void Invoke(ScrollList<T_Item> sender, T_Item oldItem, T_Item newItem)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    public virtual IAsyncResult BeginInvoke(ScrollList<T_Item> sender, T_Item oldItem, T_Item newItem, AsyncCallback callback, object object) { /* no native body (RVA: -1) */ }

    // GenericInstMethod: ScrollList.SelectedItemChangedHandler<object>.BeginInvoke
    // RVA: 0x1896D24 Offset: 0x1896D24
    public virtual IAsyncResult BeginInvoke(ScrollList<T_Item> sender, T_Item oldItem, T_Item newItem, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_0 = sender;
        local_8 = oldItem;
        local_10 = newItem;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    public virtual void EndInvoke(IAsyncResult result) { /* no native body (RVA: -1) */ }

    // GenericInstMethod: ScrollList.SelectedItemChangedHandler<object>.EndInvoke
    // RVA: 0x1896D50 Offset: 0x1896D50
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
