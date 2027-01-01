// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 407
// ============================================================================
public sealed class UnitClassPickerScreen.UnitClassPickedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x218ED04 Offset: 0x218ED04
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
            goto L_218ED58;
        }
        if (MEM8(method + 0x52) != 1) goto L_218ED60;
        x8 = 0xa562d8;
        goto L_218EDD4;
        L_218ED58:
        if (x22 == 0) goto L_218ED74;
        if (object == 0) goto L_218EDF4;
        L_218ED60:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_218EDD8;
        L_218ED74:
        if (MEM8(this + 0x70) == 0) goto L_218EDA4;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_218EDB0;
        if ((x0 & 1) == 0) goto L_218EDC0;
        x8 = 0xa563d0;
        goto L_218EDD4;
        L_218EDA4:
        x8 = 0xa562b8;
        goto L_218EDD4;
        L_218EDB0:
        if ((x0 & 1) == 0) goto L_218EDCC;
        x8 = 0xa56310;
        goto L_218EDD4;
        L_218EDC0:
        x8 = 0xa56394;
        goto L_218EDD4;
        L_218EDCC:
        x8 = 0xa562e8;
        L_218EDD4:
        MEM64(this + 0x18) = x8;
        L_218EDD8:
        MEM64(this + 0x38) = 0xa56270;
        return;
        L_218EDF4:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x218EE0C Offset: 0x218EE0C
    public virtual void Invoke(UnitClass unitClass)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x218EE20 Offset: 0x218EE20
    public virtual IAsyncResult BeginInvoke(UnitClass unitClass, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = unitClass;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x218EE40 Offset: 0x218EE40
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
