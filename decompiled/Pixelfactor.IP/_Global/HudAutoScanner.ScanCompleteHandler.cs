// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 692
// ============================================================================
public sealed class HudAutoScanner.ScanCompleteHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x21F1E74 Offset: 0x21F1E74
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
            goto L_21F1EC8;
        }
        if (MEM8(method + 0x52) != 1) goto L_21F1ED0;
        x8 = 0xa57c08;
        goto L_21F1F44;
        L_21F1EC8:
        if (x22 == 0) goto L_21F1EE4;
        if (object == 0) goto L_21F1F64;
        L_21F1ED0:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_21F1F48;
        L_21F1EE4:
        if (MEM8(this + 0x70) == 0) goto L_21F1F14;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_21F1F20;
        if ((x0 & 1) == 0) goto L_21F1F30;
        x8 = 0xa57d00;
        goto L_21F1F44;
        L_21F1F14:
        x8 = 0xa57be8;
        goto L_21F1F44;
        L_21F1F20:
        if ((x0 & 1) == 0) goto L_21F1F3C;
        x8 = 0xa57c40;
        goto L_21F1F44;
        L_21F1F30:
        x8 = 0xa57cc4;
        goto L_21F1F44;
        L_21F1F3C:
        x8 = 0xa57c18;
        L_21F1F44:
        MEM64(this + 0x18) = x8;
        L_21F1F48:
        MEM64(this + 0x38) = 0xa57ba0;
        return;
        L_21F1F64:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x21F1F7C Offset: 0x21F1F7C
    public virtual void Invoke(HudAutoScanner sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x21F1F90 Offset: 0x21F1F90
    public virtual IAsyncResult BeginInvoke(HudAutoScanner sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x21F1FB0 Offset: 0x21F1FB0
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
