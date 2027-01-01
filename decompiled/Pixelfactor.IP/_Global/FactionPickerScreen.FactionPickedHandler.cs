// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 71
// ============================================================================
public sealed class FactionPickerScreen.FactionPickedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1D75D48 Offset: 0x1D75D48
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
            goto L_1D75D9C;
        }
        if (MEM8(method + 0x52) != 2) goto L_1D75DD8;
        x8 = 0xa4a0f0;
        goto L_1D75E1C;
        L_1D75D9C:
        if (x22 != 1) goto L_1D75DD4;
        if (MEM8(this + 0x70) == 0) goto L_1D75DEC;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1D75DF8;
        if ((x0 & 1) == 0) goto L_1D75E08;
        x8 = 0xa4a20c;
        goto L_1D75E1C;
        L_1D75DD4:
        if (x21 == 0) goto L_1D75E3C;
        L_1D75DD8:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1D75E20;
        L_1D75DEC:
        x8 = 0xa4a0cc;
        goto L_1D75E1C;
        L_1D75DF8:
        if ((x0 & 1) == 0) goto L_1D75E14;
        x8 = 0xa4a134;
        goto L_1D75E1C;
        L_1D75E08:
        x8 = 0xa4a1c0;
        goto L_1D75E1C;
        L_1D75E14:
        x8 = 0xa4a104;
        L_1D75E1C:
        MEM64(this + 0x18) = x8;
        L_1D75E20:
        MEM64(this + 0x38) = 0xa4a074;
        return;
        L_1D75E3C:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1D75E54 Offset: 0x1D75E54
    public virtual void Invoke(FactionPickerScreen sender, List<Faction> selectedFactions)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1D75E68 Offset: 0x1D75E68
    public virtual IAsyncResult BeginInvoke(FactionPickerScreen sender, List<Faction> selectedFactions, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = selectedFactions;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1D75E90 Offset: 0x1D75E90
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
