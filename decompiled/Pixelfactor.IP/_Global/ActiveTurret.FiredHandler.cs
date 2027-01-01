// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1405
// ============================================================================
public sealed class ActiveTurret.FiredHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1FE249C Offset: 0x1FE249C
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
            goto L_1FE24F0;
        }
        if (MEM8(method + 0x52) != 1) goto L_1FE24F8;
        x8 = 0xa52178;
        goto L_1FE256C;
        L_1FE24F0:
        if (x22 == 0) goto L_1FE250C;
        if (object == 0) goto L_1FE258C;
        L_1FE24F8:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1FE2570;
        L_1FE250C:
        if (MEM8(this + 0x70) == 0) goto L_1FE253C;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1FE2548;
        if ((x0 & 1) == 0) goto L_1FE2558;
        x8 = 0xa52270;
        goto L_1FE256C;
        L_1FE253C:
        x8 = 0xa52158;
        goto L_1FE256C;
        L_1FE2548:
        if ((x0 & 1) == 0) goto L_1FE2564;
        x8 = 0xa521b0;
        goto L_1FE256C;
        L_1FE2558:
        x8 = 0xa52234;
        goto L_1FE256C;
        L_1FE2564:
        x8 = 0xa52188;
        L_1FE256C:
        MEM64(this + 0x18) = x8;
        L_1FE2570:
        MEM64(this + 0x38) = 0xa52110;
        return;
        L_1FE258C:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1FE25A4 Offset: 0x1FE25A4
    public virtual void Invoke(ActiveTurret sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1FE25B8 Offset: 0x1FE25B8
    public virtual IAsyncResult BeginInvoke(ActiveTurret sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1FE25D8 Offset: 0x1FE25D8
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
