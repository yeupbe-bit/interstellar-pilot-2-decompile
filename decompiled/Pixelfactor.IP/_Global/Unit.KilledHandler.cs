// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1184
// ============================================================================
public sealed class Unit.KilledHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F3FDB8 Offset: 0x1F3FDB8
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
            goto L_1F3FE0C;
        }
        if (MEM8(method + 0x52) != 2) goto L_1F3FE48;
        x8 = 0xa50048;
        goto L_1F3FE8C;
        L_1F3FE0C:
        if (x22 != 1) goto L_1F3FE44;
        if (MEM8(this + 0x70) == 0) goto L_1F3FE5C;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F3FE68;
        if ((x0 & 1) == 0) goto L_1F3FE78;
        x8 = 0xa50184;
        goto L_1F3FE8C;
        L_1F3FE44:
        if (x21 == 0) goto L_1F3FEAC;
        L_1F3FE48:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F3FE90;
        L_1F3FE5C:
        x8 = 0xa50020;
        goto L_1F3FE8C;
        L_1F3FE68:
        if ((x0 & 1) == 0) goto L_1F3FE84;
        x8 = 0xa50094;
        goto L_1F3FE8C;
        L_1F3FE78:
        x8 = 0xa50130;
        goto L_1F3FE8C;
        L_1F3FE84:
        x8 = 0xa50060;
        L_1F3FE8C:
        MEM64(this + 0x18) = x8;
        L_1F3FE90:
        MEM64(this + 0x38) = 0xa4ffc0;
        return;
        L_1F3FEAC:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F48028 Offset: 0x1F48028
    public virtual void Invoke(Unit sender, DestroyedUnitArgs args)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F4803C Offset: 0x1F4803C
    public virtual IAsyncResult BeginInvoke(Unit sender, DestroyedUnitArgs args, AsyncCallback callback, object object)
    {
        local_28 = callback;
        local_30 = x24;
        local_20 = args;
        if ((*(0x3B0AD4B) & 1) != 0) {
            x1 = sender;
            x19 = x5;
            x2 = args;
            x20 = object;
            x21 = this;
            x22 = sender;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.DestroyedUnitArgs));
            x3 = callback;
            x4 = object;
            goto L_1F4808C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DestroyedUnitArgs));
        *(0x3B0AD4B) = 1;
        x19 = x5;
        x23 = &slot(typeof(Pixelfactor.IP.Engine.DestroyedUnitArgs));
        L_1F4808C:
        local_18 = 0;
        local_8 = sender;
        il2cpp_helper_0xB0EA88(MEM64(x23));
        local_10 = x0;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F480D0 Offset: 0x1F480D0
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
