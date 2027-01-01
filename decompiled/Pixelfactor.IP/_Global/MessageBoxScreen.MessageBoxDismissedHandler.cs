// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 331
// ============================================================================
public sealed class MessageBoxScreen.MessageBoxDismissedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x215A640 Offset: 0x215A640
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
            goto L_215A694;
        }
        if (MEM8(method + 0x52) != 2) goto L_215A6D0;
        x8 = 0xa55148;
        goto L_215A714;
        L_215A694:
        if (x22 != 1) goto L_215A6CC;
        if (MEM8(this + 0x70) == 0) goto L_215A6E4;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_215A6F0;
        if ((x0 & 1) == 0) goto L_215A700;
        x8 = 0xa55264;
        goto L_215A714;
        L_215A6CC:
        if (x21 == 0) goto L_215A734;
        L_215A6D0:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_215A718;
        L_215A6E4:
        x8 = 0xa55124;
        goto L_215A714;
        L_215A6F0:
        if ((x0 & 1) == 0) goto L_215A70C;
        x8 = 0xa5518c;
        goto L_215A714;
        L_215A700:
        x8 = 0xa55218;
        goto L_215A714;
        L_215A70C:
        x8 = 0xa5515c;
        L_215A714:
        MEM64(this + 0x18) = x8;
        L_215A718:
        MEM64(this + 0x38) = 0xa550cc;
        return;
        L_215A734:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x215A74C Offset: 0x215A74C
    public virtual void Invoke(MessageBoxScreen sender, MessageBoxResult result)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x215A760 Offset: 0x215A760
    public virtual IAsyncResult BeginInvoke(MessageBoxScreen sender, MessageBoxResult result, AsyncCallback callback, object object)
    {
        local_2c = result;
        if ((*(0x3B0BFE7) & 1) != 0) {
            x1 = sender;
            x19 = object;
            x2 = result;
            x20 = callback;
            x21 = this;
            x22 = sender;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxResult));
            x3 = callback;
            x4 = object;
            goto L_215A7B0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxResult));
        *(0x3B0BFE7) = 1;
        x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxResult));
        L_215A7B0:
        local_18 = 0;
        local_8 = sender;
        il2cpp_helper_0xB0EA88(MEM64(x23));
        local_10 = x0;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x215A7F4 Offset: 0x215A7F4
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
