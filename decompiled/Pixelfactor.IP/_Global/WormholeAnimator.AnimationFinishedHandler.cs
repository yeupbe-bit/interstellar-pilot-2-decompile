// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 65
// ============================================================================
public sealed class WormholeAnimator.AnimationFinishedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1D73DD4 Offset: 0x1D73DD4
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
            goto L_1D73E28;
        }
        if (MEM8(method + 0x52) != 1) goto L_1D73E30;
        x8 = 0xa49ef0;
        goto L_1D73EA4;
        L_1D73E28:
        if (x22 == 0) goto L_1D73E44;
        if (object == 0) goto L_1D73EC4;
        L_1D73E30:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1D73EA8;
        L_1D73E44:
        if (MEM8(this + 0x70) == 0) goto L_1D73E74;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1D73E80;
        if ((x0 & 1) == 0) goto L_1D73E90;
        x8 = 0xa49fe8;
        goto L_1D73EA4;
        L_1D73E74:
        x8 = 0xa49ed0;
        goto L_1D73EA4;
        L_1D73E80:
        if ((x0 & 1) == 0) goto L_1D73E9C;
        x8 = 0xa49f28;
        goto L_1D73EA4;
        L_1D73E90:
        x8 = 0xa49fac;
        goto L_1D73EA4;
        L_1D73E9C:
        x8 = 0xa49f00;
        L_1D73EA4:
        MEM64(this + 0x18) = x8;
        L_1D73EA8:
        MEM64(this + 0x38) = 0xa49e88;
        return;
        L_1D73EC4:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1D73EDC Offset: 0x1D73EDC
    public virtual void Invoke(WormholeAnimator sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1D73EF0 Offset: 0x1D73EF0
    public virtual IAsyncResult BeginInvoke(WormholeAnimator sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1D73F10 Offset: 0x1D73F10
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
