// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 925
// ============================================================================
public sealed class ScrollListBase.ItemsChangedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1EB9D18 Offset: 0x1EB9D18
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
            goto L_1EB9D6C;
        }
        if (MEM8(method + 0x52) != 1) goto L_1EB9D74;
        x8 = 0xa4c9a0;
        goto L_1EB9DE8;
        L_1EB9D6C:
        if (x22 == 0) goto L_1EB9D88;
        if (object == 0) goto L_1EB9E08;
        L_1EB9D74:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1EB9DEC;
        L_1EB9D88:
        if (MEM8(this + 0x70) == 0) goto L_1EB9DB8;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1EB9DC4;
        if ((x0 & 1) == 0) goto L_1EB9DD4;
        x8 = 0xa4ca98;
        goto L_1EB9DE8;
        L_1EB9DB8:
        x8 = 0xa4c980;
        goto L_1EB9DE8;
        L_1EB9DC4:
        if ((x0 & 1) == 0) goto L_1EB9DE0;
        x8 = 0xa4c9d8;
        goto L_1EB9DE8;
        L_1EB9DD4:
        x8 = 0xa4ca5c;
        goto L_1EB9DE8;
        L_1EB9DE0:
        x8 = 0xa4c9b0;
        L_1EB9DE8:
        MEM64(this + 0x18) = x8;
        L_1EB9DEC:
        MEM64(this + 0x38) = 0xa4c938;
        return;
        L_1EB9E08:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1EBB8B8 Offset: 0x1EBB8B8
    public virtual void Invoke(ScrollListBase sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1EBB8CC Offset: 0x1EBB8CC
    public virtual IAsyncResult BeginInvoke(ScrollListBase sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1EBB8EC Offset: 0x1EBB8EC
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
