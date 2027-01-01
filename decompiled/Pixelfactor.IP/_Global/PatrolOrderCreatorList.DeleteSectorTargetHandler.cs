// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 574
// ============================================================================
public sealed class PatrolOrderCreatorList.DeleteSectorTargetHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x21D27A0 Offset: 0x21D27A0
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
            goto L_21D27F4;
        }
        if (MEM8(method + 0x52) != 2) goto L_21D2830;
        x8 = 0xa5713c;
        goto L_21D2874;
        L_21D27F4:
        if (x22 != 1) goto L_21D282C;
        if (MEM8(this + 0x70) == 0) goto L_21D2844;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_21D2850;
        if ((x0 & 1) == 0) goto L_21D2860;
        x8 = 0xa57258;
        goto L_21D2874;
        L_21D282C:
        if (x21 == 0) goto L_21D2894;
        L_21D2830:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_21D2878;
        L_21D2844:
        x8 = 0xa57118;
        goto L_21D2874;
        L_21D2850:
        if ((x0 & 1) == 0) goto L_21D286C;
        x8 = 0xa57180;
        goto L_21D2874;
        L_21D2860:
        x8 = 0xa5720c;
        goto L_21D2874;
        L_21D286C:
        x8 = 0xa57150;
        L_21D2874:
        MEM64(this + 0x18) = x8;
        L_21D2878:
        MEM64(this + 0x38) = 0xa570c0;
        return;
        L_21D2894:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x21D28AC Offset: 0x21D28AC
    public virtual void Invoke(PatrolOrderCreatorListItem sender, SectorTarget sectorTarget)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x21D28C0 Offset: 0x21D28C0
    public virtual IAsyncResult BeginInvoke(PatrolOrderCreatorListItem sender, SectorTarget sectorTarget, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = sectorTarget;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x21D28E8 Offset: 0x21D28E8
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
