// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 791
// ============================================================================
public sealed class CreateUnitVariantScreen.ConfirmedVariantHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1E92DA0 Offset: 0x1E92DA0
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
            goto L_1E92DF4;
        }
        if (MEM8(method + 0x52) != 2) goto L_1E92E30;
        x8 = 0xa4b738;
        goto L_1E92E74;
        L_1E92DF4:
        if (x22 != 1) goto L_1E92E2C;
        if (MEM8(this + 0x70) == 0) goto L_1E92E44;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1E92E50;
        if ((x0 & 1) == 0) goto L_1E92E60;
        x8 = 0xa4b854;
        goto L_1E92E74;
        L_1E92E2C:
        if (x21 == 0) goto L_1E92E94;
        L_1E92E30:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1E92E78;
        L_1E92E44:
        x8 = 0xa4b714;
        goto L_1E92E74;
        L_1E92E50:
        if ((x0 & 1) == 0) goto L_1E92E6C;
        x8 = 0xa4b77c;
        goto L_1E92E74;
        L_1E92E60:
        x8 = 0xa4b808;
        goto L_1E92E74;
        L_1E92E6C:
        x8 = 0xa4b74c;
        L_1E92E74:
        MEM64(this + 0x18) = x8;
        L_1E92E78:
        MEM64(this + 0x38) = 0xa4b6bc;
        return;
        L_1E92E94:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1E92EAC Offset: 0x1E92EAC
    public virtual void Invoke(CreateUnitVariantScreen sender, CustomUnitVariant customUnitVariant)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1E92EC0 Offset: 0x1E92EC0
    public virtual IAsyncResult BeginInvoke(CreateUnitVariantScreen sender, CustomUnitVariant customUnitVariant, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = customUnitVariant;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1E92EE8 Offset: 0x1E92EE8
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
