// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 699
// ============================================================================
public sealed class HudScreen.PlayerTargetChangedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x21F9030 Offset: 0x21F9030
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
            goto L_21F9084;
        }
        if (MEM8(method + 0x52) != 2) goto L_21F90C0;
        x8 = 0xa57e6c;
        goto L_21F9104;
        L_21F9084:
        if (x22 != 1) goto L_21F90BC;
        if (MEM8(this + 0x70) == 0) goto L_21F90D4;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_21F90E0;
        if ((x0 & 1) == 0) goto L_21F90F0;
        x8 = 0xa57f88;
        goto L_21F9104;
        L_21F90BC:
        if (x21 == 0) goto L_21F9124;
        L_21F90C0:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_21F9108;
        L_21F90D4:
        x8 = 0xa57e48;
        goto L_21F9104;
        L_21F90E0:
        if ((x0 & 1) == 0) goto L_21F90FC;
        x8 = 0xa57eb0;
        goto L_21F9104;
        L_21F90F0:
        x8 = 0xa57f3c;
        goto L_21F9104;
        L_21F90FC:
        x8 = 0xa57e80;
        L_21F9104:
        MEM64(this + 0x18) = x8;
        L_21F9108:
        MEM64(this + 0x38) = 0xa57df0;
        return;
        L_21F9124:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x21F913C Offset: 0x21F913C
    public virtual void Invoke(HudScreen sender, Unit oldTarget)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x21F9150 Offset: 0x21F9150
    public virtual IAsyncResult BeginInvoke(HudScreen sender, Unit oldTarget, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = oldTarget;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x21F9178 Offset: 0x21F9178
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
