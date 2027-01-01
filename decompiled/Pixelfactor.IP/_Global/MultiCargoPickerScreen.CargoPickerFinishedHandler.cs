// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 669
// ============================================================================
public sealed class MultiCargoPickerScreen.CargoPickerFinishedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x21E4794 Offset: 0x21E4794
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
            goto L_21E47E8;
        }
        if (MEM8(method + 0x52) != 2) goto L_21E4824;
        x8 = 0xa579f0;
        goto L_21E4868;
        L_21E47E8:
        if (x22 != 1) goto L_21E4820;
        if (MEM8(this + 0x70) == 0) goto L_21E4838;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_21E4844;
        if ((x0 & 1) == 0) goto L_21E4854;
        x8 = 0xa57b0c;
        goto L_21E4868;
        L_21E4820:
        if (x21 == 0) goto L_21E4888;
        L_21E4824:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_21E486C;
        L_21E4838:
        x8 = 0xa579cc;
        goto L_21E4868;
        L_21E4844:
        if ((x0 & 1) == 0) goto L_21E4860;
        x8 = 0xa57a34;
        goto L_21E4868;
        L_21E4854:
        x8 = 0xa57ac0;
        goto L_21E4868;
        L_21E4860:
        x8 = 0xa57a04;
        L_21E4868:
        MEM64(this + 0x18) = x8;
        L_21E486C:
        MEM64(this + 0x38) = 0xa57974;
        return;
        L_21E4888:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x21E9868 Offset: 0x21E9868
    public virtual void Invoke(MultiCargoPickerScreen sender, MultiCargoPickerResult result)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x21E987C Offset: 0x21E987C
    public virtual IAsyncResult BeginInvoke(MultiCargoPickerScreen sender, MultiCargoPickerResult result, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = result;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x21E98A4 Offset: 0x21E98A4
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
