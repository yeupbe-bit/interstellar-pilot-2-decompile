// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1290
// ============================================================================
public sealed class Fleet.AllPilotsRemovedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1FA42F8 Offset: 0x1FA42F8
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
            goto L_1FA434C;
        }
        if (MEM8(method + 0x52) != 1) goto L_1FA4354;
        x8 = 0xa5157c;
        goto L_1FA43C8;
        L_1FA434C:
        if (x22 == 0) goto L_1FA4368;
        if (object == 0) goto L_1FA43E8;
        L_1FA4354:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1FA43CC;
        L_1FA4368:
        if (MEM8(this + 0x70) == 0) goto L_1FA4398;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1FA43A4;
        if ((x0 & 1) == 0) goto L_1FA43B4;
        x8 = 0xa51674;
        goto L_1FA43C8;
        L_1FA4398:
        x8 = 0xa5155c;
        goto L_1FA43C8;
        L_1FA43A4:
        if ((x0 & 1) == 0) goto L_1FA43C0;
        x8 = 0xa515b4;
        goto L_1FA43C8;
        L_1FA43B4:
        x8 = 0xa51638;
        goto L_1FA43C8;
        L_1FA43C0:
        x8 = 0xa5158c;
        L_1FA43C8:
        MEM64(this + 0x18) = x8;
        L_1FA43CC:
        MEM64(this + 0x38) = 0xa51514;
        return;
        L_1FA43E8:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1FA4400 Offset: 0x1FA4400
    public virtual void Invoke(Fleet sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1FA4414 Offset: 0x1FA4414
    public virtual IAsyncResult BeginInvoke(Fleet sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1FA4434 Offset: 0x1FA4434
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
