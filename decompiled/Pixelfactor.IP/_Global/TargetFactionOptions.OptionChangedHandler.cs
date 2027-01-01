// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 468
// ============================================================================
public sealed class TargetFactionOptions.OptionChangedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x2195738 Offset: 0x2195738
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
            goto L_219578C;
        }
        if (MEM8(method + 0x52) != 1) goto L_2195794;
        x8 = 0xa56508;
        goto L_2195808;
        L_219578C:
        if (x22 == 0) goto L_21957A8;
        if (object == 0) goto L_2195828;
        L_2195794:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_219580C;
        L_21957A8:
        if (MEM8(this + 0x70) == 0) goto L_21957D8;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_21957E4;
        if ((x0 & 1) == 0) goto L_21957F4;
        x8 = 0xa56600;
        goto L_2195808;
        L_21957D8:
        x8 = 0xa564e8;
        goto L_2195808;
        L_21957E4:
        if ((x0 & 1) == 0) goto L_2195800;
        x8 = 0xa56540;
        goto L_2195808;
        L_21957F4:
        x8 = 0xa565c4;
        goto L_2195808;
        L_2195800:
        x8 = 0xa56518;
        L_2195808:
        MEM64(this + 0x18) = x8;
        L_219580C:
        MEM64(this + 0x38) = 0xa564a0;
        return;
        L_2195828:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x21A76A8 Offset: 0x21A76A8
    public virtual void Invoke(TargetFactionOptions sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x21A76BC Offset: 0x21A76BC
    public virtual IAsyncResult BeginInvoke(TargetFactionOptions sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x21A76DC Offset: 0x21A76DC
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
