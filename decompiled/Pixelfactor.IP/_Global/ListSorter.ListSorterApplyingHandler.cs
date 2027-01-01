// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 916
// ============================================================================
public sealed class ListSorter.ListSorterApplyingHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1EBA334 Offset: 0x1EBA334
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
            goto L_1EBA388;
        }
        if (MEM8(method + 0x52) != 1) goto L_1EBA390;
        x8 = 0xa4c1d8;
        goto L_1EBA404;
        L_1EBA388:
        if (x22 == 0) goto L_1EBA3A4;
        if (object == 0) goto L_1EBA424;
        L_1EBA390:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1EBA408;
        L_1EBA3A4:
        if (MEM8(this + 0x70) == 0) goto L_1EBA3D4;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1EBA3E0;
        if ((x0 & 1) == 0) goto L_1EBA3F0;
        x8 = 0xa4c2d0;
        goto L_1EBA404;
        L_1EBA3D4:
        x8 = 0xa4c1b8;
        goto L_1EBA404;
        L_1EBA3E0:
        if ((x0 & 1) == 0) goto L_1EBA3FC;
        x8 = 0xa4c210;
        goto L_1EBA404;
        L_1EBA3F0:
        x8 = 0xa4c294;
        goto L_1EBA404;
        L_1EBA3FC:
        x8 = 0xa4c1e8;
        L_1EBA404:
        MEM64(this + 0x18) = x8;
        L_1EBA408:
        MEM64(this + 0x38) = 0xa4c170;
        return;
        L_1EBA424:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1EBA43C Offset: 0x1EBA43C
    public virtual void Invoke(ListSorter sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1EBA450 Offset: 0x1EBA450
    public virtual IAsyncResult BeginInvoke(ListSorter sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1EBA470 Offset: 0x1EBA470
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
