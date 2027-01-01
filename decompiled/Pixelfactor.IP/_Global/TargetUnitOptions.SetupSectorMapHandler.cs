// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 473
// ============================================================================
public sealed class TargetUnitOptions.SetupSectorMapHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x2192570 Offset: 0x2192570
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
            goto L_21925C4;
        }
        if (MEM8(method + 0x52) != 2) goto L_2192600;
        x8 = 0xa568f4;
        goto L_2192644;
        L_21925C4:
        if (x22 != 1) goto L_21925FC;
        if (MEM8(this + 0x70) == 0) goto L_2192614;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_2192620;
        if ((x0 & 1) == 0) goto L_2192630;
        x8 = 0xa56a10;
        goto L_2192644;
        L_21925FC:
        if (x21 == 0) goto L_2192664;
        L_2192600:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_2192648;
        L_2192614:
        x8 = 0xa568d0;
        goto L_2192644;
        L_2192620:
        if ((x0 & 1) == 0) goto L_219263C;
        x8 = 0xa56938;
        goto L_2192644;
        L_2192630:
        x8 = 0xa569c4;
        goto L_2192644;
        L_219263C:
        x8 = 0xa56908;
        L_2192644:
        MEM64(this + 0x18) = x8;
        L_2192648:
        MEM64(this + 0x38) = 0xa56878;
        return;
        L_2192664:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x21A8F94 Offset: 0x21A8F94
    public virtual void Invoke(TargetUnitOptions sender, SectorMapScreen sectorMapScreen)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x21A8FA8 Offset: 0x21A8FA8
    public virtual IAsyncResult BeginInvoke(TargetUnitOptions sender, SectorMapScreen sectorMapScreen, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = sectorMapScreen;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x21A8FD0 Offset: 0x21A8FD0
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
