// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 850
// ============================================================================
public sealed class BuildModePlacementScreen.RequestBuildHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1EA4B40 Offset: 0x1EA4B40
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
            goto L_1EA4B94;
        }
        if (MEM8(method + 0x52) != 1) goto L_1EA4B9C;
        x8 = 0xa4bbec;
        goto L_1EA4C10;
        L_1EA4B94:
        if (x22 == 0) goto L_1EA4BB0;
        if (object == 0) goto L_1EA4C30;
        L_1EA4B9C:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1EA4C14;
        L_1EA4BB0:
        if (MEM8(this + 0x70) == 0) goto L_1EA4BE0;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1EA4BEC;
        if ((x0 & 1) == 0) goto L_1EA4BFC;
        x8 = 0xa4bce4;
        goto L_1EA4C10;
        L_1EA4BE0:
        x8 = 0xa4bbcc;
        goto L_1EA4C10;
        L_1EA4BEC:
        if ((x0 & 1) == 0) goto L_1EA4C08;
        x8 = 0xa4bc24;
        goto L_1EA4C10;
        L_1EA4BFC:
        x8 = 0xa4bca8;
        goto L_1EA4C10;
        L_1EA4C08:
        x8 = 0xa4bbfc;
        L_1EA4C10:
        MEM64(this + 0x18) = x8;
        L_1EA4C14:
        MEM64(this + 0x38) = 0xa4bb78;
        return;
        L_1EA4C30:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1EA4C48 Offset: 0x1EA4C48
    public virtual bool Invoke(BuildModeItemWrapper buildModeItemWrapper)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1EA4C5C Offset: 0x1EA4C5C
    public virtual IAsyncResult BeginInvoke(BuildModeItemWrapper buildModeItemWrapper, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = buildModeItemWrapper;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1EA4C7C Offset: 0x1EA4C7C
    public virtual bool EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result);
        if (x0 == 0) goto L_1EA4CA0;
        il2cpp_helper_0xB0EA8C(x0);
        return MEM8(x0);
        L_1EA4CA0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
