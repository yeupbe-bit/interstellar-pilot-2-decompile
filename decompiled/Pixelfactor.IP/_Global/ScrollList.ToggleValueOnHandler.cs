// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 242
// ============================================================================
public sealed class ScrollList.ToggleValueOnHandler<T_Item> : MulticastDelegate
{
    // ---- Methods ----

    public void .ctor(object object, IntPtr method) { /* no native body (RVA: -1) */ }

    // GenericInstMethod: ScrollList.ToggleValueOnHandler<object>..ctor
    // RVA: 0x193CC34 Offset: 0x193CC34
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
            goto L_193CC88;
        }
        if (MEM8(method + 0x52) != 2) goto L_193CCC4;
        x8 = 0x930ae8;
        goto L_193CD08;
        L_193CC88:
        if (x22 != 1) goto L_193CCC0;
        if (MEM8(this + 0x70) == 0) goto L_193CCD8;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_193CCE4;
        if ((x0 & 1) == 0) goto L_193CCF4;
        x8 = 0x930c04;
        goto L_193CD08;
        L_193CCC0:
        if (x21 == 0) goto L_193CD28;
        L_193CCC4:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_193CD0C;
        L_193CCD8:
        x8 = 0x930ac4;
        goto L_193CD08;
        L_193CCE4:
        if ((x0 & 1) == 0) goto L_193CD00;
        x8 = 0x930b2c;
        goto L_193CD08;
        L_193CCF4:
        x8 = 0x930bb8;
        goto L_193CD08;
        L_193CD00:
        x8 = 0x930afc;
        L_193CD08:
        MEM64(this + 0x18) = x8;
        L_193CD0C:
        MEM64(this + 0x38) = 0x930a6c;
        return;
        L_193CD28:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    public virtual void Invoke(ScrollList<T_Item> sender, ScrollListItem<T_Item> item) { /* no native body (RVA: -1) */ }

    // GenericInstMethod: ScrollList.ToggleValueOnHandler<object>.Invoke
    // RVA: 0x193CD40 Offset: 0x193CD40
    public virtual void Invoke(ScrollList<T_Item> sender, ScrollListItem<T_Item> item)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    public virtual IAsyncResult BeginInvoke(ScrollList<T_Item> sender, ScrollListItem<T_Item> item, AsyncCallback callback, object object) { /* no native body (RVA: -1) */ }

    // GenericInstMethod: ScrollList.ToggleValueOnHandler<object>.BeginInvoke
    // RVA: 0x193CD54 Offset: 0x193CD54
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

    // GenericInstMethod: ScrollList.ToggleValueOnHandler<object>.EndInvoke
    // RVA: 0x193CD7C Offset: 0x193CD7C
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
