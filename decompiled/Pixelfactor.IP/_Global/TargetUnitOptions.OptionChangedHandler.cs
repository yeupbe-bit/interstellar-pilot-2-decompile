// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 472
// ============================================================================
public sealed class TargetUnitOptions.OptionChangedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x2192718 Offset: 0x2192718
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
            goto L_219276C;
        }
        if (MEM8(method + 0x52) != 1) goto L_2192774;
        x8 = 0xa566f4;
        goto L_21927E8;
        L_219276C:
        if (x22 == 0) goto L_2192788;
        if (object == 0) goto L_2192808;
        L_2192774:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_21927EC;
        L_2192788:
        if (MEM8(this + 0x70) == 0) goto L_21927B8;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_21927C4;
        if ((x0 & 1) == 0) goto L_21927D4;
        x8 = 0xa567ec;
        goto L_21927E8;
        L_21927B8:
        x8 = 0xa566d4;
        goto L_21927E8;
        L_21927C4:
        if ((x0 & 1) == 0) goto L_21927E0;
        x8 = 0xa5672c;
        goto L_21927E8;
        L_21927D4:
        x8 = 0xa567b0;
        goto L_21927E8;
        L_21927E0:
        x8 = 0xa56704;
        L_21927E8:
        MEM64(this + 0x18) = x8;
        L_21927EC:
        MEM64(this + 0x38) = 0xa5668c;
        return;
        L_2192808:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x21A8F54 Offset: 0x21A8F54
    public virtual void Invoke(TargetUnitOptions sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x21A8F68 Offset: 0x21A8F68
    public virtual IAsyncResult BeginInvoke(TargetUnitOptions sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x21A8F88 Offset: 0x21A8F88
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
