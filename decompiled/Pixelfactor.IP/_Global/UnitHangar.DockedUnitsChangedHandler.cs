// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1218
// ============================================================================
public sealed class UnitHangar.DockedUnitsChangedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F62EC8 Offset: 0x1F62EC8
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
            goto L_1F62F1C;
        }
        if (MEM8(method + 0x52) != 4) goto L_1F62F58;
        x8 = 0xa5058c;
        goto L_1F62F9C;
        L_1F62F1C:
        if (x22 != 3) goto L_1F62F54;
        if (MEM8(this + 0x70) == 0) goto L_1F62F6C;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F62F78;
        if ((x0 & 1) == 0) goto L_1F62F88;
        x8 = 0xa506e8;
        goto L_1F62F9C;
        L_1F62F54:
        if (x21 == 0) goto L_1F62FBC;
        L_1F62F58:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F62FA0;
        L_1F62F6C:
        x8 = 0xa50560;
        goto L_1F62F9C;
        L_1F62F78:
        if ((x0 & 1) == 0) goto L_1F62F94;
        x8 = 0xa505e0;
        goto L_1F62F9C;
        L_1F62F88:
        x8 = 0xa50684;
        goto L_1F62F9C;
        L_1F62F94:
        x8 = 0xa505a8;
        L_1F62F9C:
        MEM64(this + 0x18) = x8;
        L_1F62FA0:
        MEM64(this + 0x38) = 0xa504f0;
        return;
        L_1F62FBC:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F62FD4 Offset: 0x1F62FD4
    public virtual void Invoke(UnitHangar sender, UnitHangarBay bay, UnitComponentHolder oldUnit, UnitComponentHolder newUnit)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F62FE8 Offset: 0x1F62FE8
    public virtual IAsyncResult BeginInvoke(UnitHangar sender, UnitHangarBay bay, UnitComponentHolder oldUnit, UnitComponentHolder newUnit, AsyncCallback callback, object object)
    {
        local_28 = 0;
        local_30 = x30;
        local_8 = sender;
        local_10 = bay;
        local_18 = oldUnit;
        local_20 = newUnit;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F63014 Offset: 0x1F63014
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
