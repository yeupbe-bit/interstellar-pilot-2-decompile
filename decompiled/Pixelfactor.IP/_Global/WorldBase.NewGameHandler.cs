// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1366
// ============================================================================
public sealed class WorldBase.NewGameHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1FD0D9C Offset: 0x1FD0D9C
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
            goto L_1FD0DF0;
        }
        if (MEM8(method + 0x52) != 1) goto L_1FD0DF8;
        x8 = 0xa51c70;
        goto L_1FD0E6C;
        L_1FD0DF0:
        if (x22 == 0) goto L_1FD0E0C;
        if (object == 0) goto L_1FD0E8C;
        L_1FD0DF8:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1FD0E70;
        L_1FD0E0C:
        if (MEM8(this + 0x70) == 0) goto L_1FD0E3C;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1FD0E48;
        if ((x0 & 1) == 0) goto L_1FD0E58;
        x8 = 0xa51d68;
        goto L_1FD0E6C;
        L_1FD0E3C:
        x8 = 0xa51c50;
        goto L_1FD0E6C;
        L_1FD0E48:
        if ((x0 & 1) == 0) goto L_1FD0E64;
        x8 = 0xa51ca8;
        goto L_1FD0E6C;
        L_1FD0E58:
        x8 = 0xa51d2c;
        goto L_1FD0E6C;
        L_1FD0E64:
        x8 = 0xa51c80;
        L_1FD0E6C:
        MEM64(this + 0x18) = x8;
        L_1FD0E70:
        MEM64(this + 0x38) = 0xa51c08;
        return;
        L_1FD0E8C:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1FD0EA4 Offset: 0x1FD0EA4
    public virtual void Invoke(WorldBase sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1FD0EB8 Offset: 0x1FD0EB8
    public virtual IAsyncResult BeginInvoke(WorldBase sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1FD0ED8 Offset: 0x1FD0ED8
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
