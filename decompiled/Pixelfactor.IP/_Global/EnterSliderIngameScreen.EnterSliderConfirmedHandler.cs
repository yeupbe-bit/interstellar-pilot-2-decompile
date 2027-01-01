// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 775
// ============================================================================
public sealed class EnterSliderIngameScreen.EnterSliderConfirmedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1E8A3BC Offset: 0x1E8A3BC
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
            goto L_1E8A410;
        }
        if (MEM8(method + 0x52) != 3) goto L_1E8A44C;
        x8 = 0xa4b268;
        goto L_1E8A490;
        L_1E8A410:
        if (x22 != 2) goto L_1E8A448;
        if (MEM8(this + 0x70) == 0) goto L_1E8A460;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1E8A46C;
        if ((x0 & 1) == 0) goto L_1E8A47C;
        x8 = 0xa4b3a8;
        goto L_1E8A490;
        L_1E8A448:
        if (x21 == 0) goto L_1E8A4B0;
        L_1E8A44C:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1E8A494;
        L_1E8A460:
        x8 = 0xa4b240;
        goto L_1E8A490;
        L_1E8A46C:
        if ((x0 & 1) == 0) goto L_1E8A488;
        x8 = 0xa4b2b0;
        goto L_1E8A490;
        L_1E8A47C:
        x8 = 0xa4b34c;
        goto L_1E8A490;
        L_1E8A488:
        x8 = 0xa4b280;
        L_1E8A490:
        MEM64(this + 0x18) = x8;
        L_1E8A494:
        MEM64(this + 0x38) = 0xa4b1d8;
        return;
        L_1E8A4B0:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1E8A4C8 Offset: 0x1E8A4C8
    public virtual void Invoke(EnterSliderIngameScreen handler, bool enteredValue, float newValue)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1E8A4E0 Offset: 0x1E8A4E0
    public virtual IAsyncResult BeginInvoke(EnterSliderIngameScreen handler, bool enteredValue, float newValue, AsyncCallback callback, object object)
    {
        local_2c = (enteredValue & 1);
        local_28 = f0;
        if ((*(0x3B0A5A6) & 1) != 0) {
            x1 = handler;
            x19 = callback;
            x2 = enteredValue;
            x20 = newValue;
            x21 = this;
            x22 = handler;
            x23 = &slot(typeof(float));
            x24 = &slot(typeof(bool));
            x3 = newValue;
            x4 = callback;
            x5 = object;
            goto L_1E8A54C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
        *(0x3B0A5A6) = 1;
        x23 = &slot(typeof(float));
        x24 = &slot(typeof(bool));
        L_1E8A54C:
        local_20 = 0;
        local_8 = handler;
        il2cpp_helper_0xB0EA88(MEM64(x24));
        local_10 = x0;
        il2cpp_helper_0xB0EA88(MEM64(x23));
        local_18 = x0;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1E8A5A4 Offset: 0x1E8A5A4
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
