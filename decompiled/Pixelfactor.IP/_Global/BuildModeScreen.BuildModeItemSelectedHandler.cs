// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 860
// ============================================================================
public sealed class BuildModeScreen.BuildModeItemSelectedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1EA7B2C Offset: 0x1EA7B2C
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
            goto L_1EA7B80;
        }
        if (MEM8(method + 0x52) != 2) goto L_1EA7BBC;
        x8 = 0xa4bdec;
        goto L_1EA7C00;
        L_1EA7B80:
        if (x22 != 1) goto L_1EA7BB8;
        if (MEM8(this + 0x70) == 0) goto L_1EA7BD0;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1EA7BDC;
        if ((x0 & 1) == 0) goto L_1EA7BEC;
        x8 = 0xa4bf08;
        goto L_1EA7C00;
        L_1EA7BB8:
        if (x21 == 0) goto L_1EA7C20;
        L_1EA7BBC:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1EA7C04;
        L_1EA7BD0:
        x8 = 0xa4bdc8;
        goto L_1EA7C00;
        L_1EA7BDC:
        if ((x0 & 1) == 0) goto L_1EA7BF8;
        x8 = 0xa4be30;
        goto L_1EA7C00;
        L_1EA7BEC:
        x8 = 0xa4bebc;
        goto L_1EA7C00;
        L_1EA7BF8:
        x8 = 0xa4be00;
        L_1EA7C00:
        MEM64(this + 0x18) = x8;
        L_1EA7C04:
        MEM64(this + 0x38) = 0xa4bd70;
        return;
        L_1EA7C20:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1EA7C38 Offset: 0x1EA7C38
    public virtual void Invoke(BuildModeScreen sender, BuildModeItemWrapper unitClass)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1EA7C4C Offset: 0x1EA7C4C
    public virtual IAsyncResult BeginInvoke(BuildModeScreen sender, BuildModeItemWrapper unitClass, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = unitClass;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1EA7C74 Offset: 0x1EA7C74
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
