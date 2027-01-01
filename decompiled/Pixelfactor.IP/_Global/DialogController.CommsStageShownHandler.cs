// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1259
// ============================================================================
public sealed class DialogController.CommsStageShownHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F6FFE4 Offset: 0x1F6FFE4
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
            goto L_1F70038;
        }
        if (MEM8(method + 0x52) != 2) goto L_1F70074;
        x8 = 0xa50ac0;
        goto L_1F700B8;
        L_1F70038:
        if (x22 != 1) goto L_1F70070;
        if (MEM8(this + 0x70) == 0) goto L_1F70088;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F70094;
        if ((x0 & 1) == 0) goto L_1F700A4;
        x8 = 0xa50bdc;
        goto L_1F700B8;
        L_1F70070:
        if (x21 == 0) goto L_1F700D8;
        L_1F70074:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F700BC;
        L_1F70088:
        x8 = 0xa50a9c;
        goto L_1F700B8;
        L_1F70094:
        if ((x0 & 1) == 0) goto L_1F700B0;
        x8 = 0xa50b04;
        goto L_1F700B8;
        L_1F700A4:
        x8 = 0xa50b90;
        goto L_1F700B8;
        L_1F700B0:
        x8 = 0xa50ad4;
        L_1F700B8:
        MEM64(this + 0x18) = x8;
        L_1F700BC:
        MEM64(this + 0x38) = 0xa50a44;
        return;
        L_1F700D8:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F700F0 Offset: 0x1F700F0
    public virtual void Invoke(DialogController sender, ICommsStage commsStage)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F70104 Offset: 0x1F70104
    public virtual IAsyncResult BeginInvoke(DialogController sender, ICommsStage commsStage, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = commsStage;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F7012C Offset: 0x1F7012C
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
