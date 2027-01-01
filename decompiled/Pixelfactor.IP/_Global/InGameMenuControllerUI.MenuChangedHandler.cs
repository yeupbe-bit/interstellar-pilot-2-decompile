// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 153
// ============================================================================
public sealed class InGameMenuControllerUI.MenuChangedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1E75F4C Offset: 0x1E75F4C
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
            goto L_1E75FA0;
        }
        if (MEM8(method + 0x52) != 2) goto L_1E75FDC;
        x8 = 0xa4a69c;
        goto L_1E76020;
        L_1E75FA0:
        if (x22 != 1) goto L_1E75FD8;
        if (MEM8(this + 0x70) == 0) goto L_1E75FF0;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1E75FFC;
        if ((x0 & 1) == 0) goto L_1E7600C;
        x8 = 0xa4a7b8;
        goto L_1E76020;
        L_1E75FD8:
        if (x21 == 0) goto L_1E76040;
        L_1E75FDC:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1E76024;
        L_1E75FF0:
        x8 = 0xa4a678;
        goto L_1E76020;
        L_1E75FFC:
        if ((x0 & 1) == 0) goto L_1E76018;
        x8 = 0xa4a6e0;
        goto L_1E76020;
        L_1E7600C:
        x8 = 0xa4a76c;
        goto L_1E76020;
        L_1E76018:
        x8 = 0xa4a6b0;
        L_1E76020:
        MEM64(this + 0x18) = x8;
        L_1E76024:
        MEM64(this + 0x38) = 0xa4a620;
        return;
        L_1E76040:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1E76058 Offset: 0x1E76058
    public virtual void Invoke(InGameMenuControllerUI sender, InGameMenuBase oldMenu)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1E7606C Offset: 0x1E7606C
    public virtual IAsyncResult BeginInvoke(InGameMenuControllerUI sender, InGameMenuBase oldMenu, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = oldMenu;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1E76094 Offset: 0x1E76094
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
