// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1367
// ============================================================================
public sealed class WorldBase.InitialisedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1FD0EE4 Offset: 0x1FD0EE4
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
            goto L_1FD0F38;
        }
        if (MEM8(method + 0x52) != 1) goto L_1FD0F40;
        x8 = 0xa51e5c;
        goto L_1FD0FB4;
        L_1FD0F38:
        if (x22 == 0) goto L_1FD0F54;
        if (object == 0) goto L_1FD0FD4;
        L_1FD0F40:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1FD0FB8;
        L_1FD0F54:
        if (MEM8(this + 0x70) == 0) goto L_1FD0F84;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1FD0F90;
        if ((x0 & 1) == 0) goto L_1FD0FA0;
        x8 = 0xa51f54;
        goto L_1FD0FB4;
        L_1FD0F84:
        x8 = 0xa51e3c;
        goto L_1FD0FB4;
        L_1FD0F90:
        if ((x0 & 1) == 0) goto L_1FD0FAC;
        x8 = 0xa51e94;
        goto L_1FD0FB4;
        L_1FD0FA0:
        x8 = 0xa51f18;
        goto L_1FD0FB4;
        L_1FD0FAC:
        x8 = 0xa51e6c;
        L_1FD0FB4:
        MEM64(this + 0x18) = x8;
        L_1FD0FB8:
        MEM64(this + 0x38) = 0xa51df4;
        return;
        L_1FD0FD4:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1FD0FEC Offset: 0x1FD0FEC
    public virtual void Invoke(WorldBase sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1FD1000 Offset: 0x1FD1000
    public virtual IAsyncResult BeginInvoke(WorldBase sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1FD1020 Offset: 0x1FD1020
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
