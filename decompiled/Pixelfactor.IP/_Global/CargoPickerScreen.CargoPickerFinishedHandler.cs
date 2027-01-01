// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 834
// ============================================================================
public sealed class CargoPickerScreen.CargoPickerFinishedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1EA0B84 Offset: 0x1EA0B84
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
            goto L_1EA0BD8;
        }
        if (MEM8(method + 0x52) != 2) goto L_1EA0C14;
        x8 = 0xa4b964;
        goto L_1EA0C58;
        L_1EA0BD8:
        if (x22 != 1) goto L_1EA0C10;
        if (MEM8(this + 0x70) == 0) goto L_1EA0C28;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1EA0C34;
        if ((x0 & 1) == 0) goto L_1EA0C44;
        x8 = 0xa4ba80;
        goto L_1EA0C58;
        L_1EA0C10:
        if (x21 == 0) goto L_1EA0C78;
        L_1EA0C14:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1EA0C5C;
        L_1EA0C28:
        x8 = 0xa4b940;
        goto L_1EA0C58;
        L_1EA0C34:
        if ((x0 & 1) == 0) goto L_1EA0C50;
        x8 = 0xa4b9a8;
        goto L_1EA0C58;
        L_1EA0C44:
        x8 = 0xa4ba34;
        goto L_1EA0C58;
        L_1EA0C50:
        x8 = 0xa4b978;
        L_1EA0C58:
        MEM64(this + 0x18) = x8;
        L_1EA0C5C:
        MEM64(this + 0x38) = 0xa4b8e8;
        return;
        L_1EA0C78:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1EA0C90 Offset: 0x1EA0C90
    public virtual void Invoke(CargoPickerScreen sender, CargoPickerResult result)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1EA0CA4 Offset: 0x1EA0CA4
    public virtual IAsyncResult BeginInvoke(CargoPickerScreen sender, CargoPickerResult result, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = result;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1EA0CCC Offset: 0x1EA0CCC
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
