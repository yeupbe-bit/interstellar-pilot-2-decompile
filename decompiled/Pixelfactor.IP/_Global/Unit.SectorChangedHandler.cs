// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1185
// ============================================================================
public sealed class Unit.SectorChangedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F480DC Offset: 0x1F480DC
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
            goto L_1F48130;
        }
        if (MEM8(method + 0x52) != 2) goto L_1F4816C;
        x8 = 0xa502a4;
        goto L_1F481B0;
        L_1F48130:
        if (x22 != 1) goto L_1F48168;
        if (MEM8(this + 0x70) == 0) goto L_1F48180;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F4818C;
        if ((x0 & 1) == 0) goto L_1F4819C;
        x8 = 0xa503c0;
        goto L_1F481B0;
        L_1F48168:
        if (x21 == 0) goto L_1F481D0;
        L_1F4816C:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F481B4;
        L_1F48180:
        x8 = 0xa50280;
        goto L_1F481B0;
        L_1F4818C:
        if ((x0 & 1) == 0) goto L_1F481A8;
        x8 = 0xa502e8;
        goto L_1F481B0;
        L_1F4819C:
        x8 = 0xa50374;
        goto L_1F481B0;
        L_1F481A8:
        x8 = 0xa502b8;
        L_1F481B0:
        MEM64(this + 0x18) = x8;
        L_1F481B4:
        MEM64(this + 0x38) = 0xa50228;
        return;
        L_1F481D0:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F481E8 Offset: 0x1F481E8
    public virtual void Invoke(Unit sender, Sector oldSector)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F481FC Offset: 0x1F481FC
    public virtual IAsyncResult BeginInvoke(Unit sender, Sector oldSector, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = oldSector;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F48224 Offset: 0x1F48224
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
