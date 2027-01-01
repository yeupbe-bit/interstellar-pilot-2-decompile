// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2215
// ============================================================================
public sealed class DialogStage.FinishedShowingHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x21371D0 Offset: 0x21371D0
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
            goto L_2137224;
        }
        if (MEM8(method + 0x52) != 1) goto L_213722C;
        x8 = 0xa54504;
        goto L_21372A0;
        L_2137224:
        if (x22 == 0) goto L_2137240;
        if (object == 0) goto L_21372C0;
        L_213722C:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_21372A4;
        L_2137240:
        if (MEM8(this + 0x70) == 0) goto L_2137270;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_213727C;
        if ((x0 & 1) == 0) goto L_213728C;
        x8 = 0xa545fc;
        goto L_21372A0;
        L_2137270:
        x8 = 0xa544e4;
        goto L_21372A0;
        L_213727C:
        if ((x0 & 1) == 0) goto L_2137298;
        x8 = 0xa5453c;
        goto L_21372A0;
        L_213728C:
        x8 = 0xa545c0;
        goto L_21372A0;
        L_2137298:
        x8 = 0xa54514;
        L_21372A0:
        MEM64(this + 0x18) = x8;
        L_21372A4:
        MEM64(this + 0x38) = 0xa5449c;
        return;
        L_21372C0:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x21372D8 Offset: 0x21372D8
    public virtual void Invoke(DialogStage sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x21372EC Offset: 0x21372EC
    public virtual IAsyncResult BeginInvoke(DialogStage sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x213730C Offset: 0x213730C
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
