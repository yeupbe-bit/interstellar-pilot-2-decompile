// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 207
// ============================================================================
public sealed class RollingTextUI.StateChangedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F9A6F0 Offset: 0x1F9A6F0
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
            goto L_1F9A744;
        }
        if (MEM8(method + 0x52) != 2) goto L_1F9A780;
        x8 = 0xa50f4c;
        goto L_1F9A7C4;
        L_1F9A744:
        if (x22 != 1) goto L_1F9A77C;
        if (MEM8(this + 0x70) == 0) goto L_1F9A794;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F9A7A0;
        if ((x0 & 1) == 0) goto L_1F9A7B0;
        x8 = 0xa51068;
        goto L_1F9A7C4;
        L_1F9A77C:
        if (x21 == 0) goto L_1F9A7E4;
        L_1F9A780:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F9A7C8;
        L_1F9A794:
        x8 = 0xa50f28;
        goto L_1F9A7C4;
        L_1F9A7A0:
        if ((x0 & 1) == 0) goto L_1F9A7BC;
        x8 = 0xa50f90;
        goto L_1F9A7C4;
        L_1F9A7B0:
        x8 = 0xa5101c;
        goto L_1F9A7C4;
        L_1F9A7BC:
        x8 = 0xa50f60;
        L_1F9A7C4:
        MEM64(this + 0x18) = x8;
        L_1F9A7C8:
        MEM64(this + 0x38) = 0xa50ed0;
        return;
        L_1F9A7E4:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F9A7FC Offset: 0x1F9A7FC
    public virtual void Invoke(RollingTextUI sender, RollingTextUI.ShowMessageState oldState)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F9A810 Offset: 0x1F9A810
    public virtual IAsyncResult BeginInvoke(RollingTextUI sender, RollingTextUI.ShowMessageState oldState, AsyncCallback callback, object object)
    {
        local_2c = oldState;
        if ((*(0x3B0B0A1) & 1) != 0) {
            x1 = sender;
            x19 = object;
            x2 = oldState;
            x20 = callback;
            x21 = this;
            x22 = sender;
            x23 = &slot(typeof(Pixelfactor.IP.UI.RollingTextUI.ShowMessageState));
            x3 = callback;
            x4 = object;
            goto L_1F9A860;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.RollingTextUI.ShowMessageState));
        *(0x3B0B0A1) = 1;
        x23 = &slot(typeof(Pixelfactor.IP.UI.RollingTextUI.ShowMessageState));
        L_1F9A860:
        local_18 = 0;
        local_8 = sender;
        il2cpp_helper_0xB0EA88(MEM64(x23));
        local_10 = x0;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F9A8A4 Offset: 0x1F9A8A4
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
