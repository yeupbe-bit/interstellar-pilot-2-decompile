// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1307
// ============================================================================
public sealed class CinematicScreen.FinishedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1FA8394 Offset: 0x1FA8394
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
            goto L_1FA83E8;
        }
        if (MEM8(method + 0x52) != 1) goto L_1FA83F0;
        x8 = 0xa51768;
        goto L_1FA8464;
        L_1FA83E8:
        if (x22 == 0) goto L_1FA8404;
        if (object == 0) goto L_1FA8484;
        L_1FA83F0:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1FA8468;
        L_1FA8404:
        if (MEM8(this + 0x70) == 0) goto L_1FA8434;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1FA8440;
        if ((x0 & 1) == 0) goto L_1FA8450;
        x8 = 0xa51860;
        goto L_1FA8464;
        L_1FA8434:
        x8 = 0xa51748;
        goto L_1FA8464;
        L_1FA8440:
        if ((x0 & 1) == 0) goto L_1FA845C;
        x8 = 0xa517a0;
        goto L_1FA8464;
        L_1FA8450:
        x8 = 0xa51824;
        goto L_1FA8464;
        L_1FA845C:
        x8 = 0xa51778;
        L_1FA8464:
        MEM64(this + 0x18) = x8;
        L_1FA8468:
        MEM64(this + 0x38) = 0xa51700;
        return;
        L_1FA8484:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1FA849C Offset: 0x1FA849C
    public virtual void Invoke(CinematicScreen sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1FA84B0 Offset: 0x1FA84B0
    public virtual IAsyncResult BeginInvoke(CinematicScreen sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1FA84D0 Offset: 0x1FA84D0
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
