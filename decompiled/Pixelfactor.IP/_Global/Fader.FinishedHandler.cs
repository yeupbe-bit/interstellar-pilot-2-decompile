// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 132
// ============================================================================
public sealed class Fader.FinishedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1E7012C Offset: 0x1E7012C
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
            goto L_1E70180;
        }
        if (MEM8(method + 0x52) != 1) goto L_1E70188;
        x8 = 0xa4a434;
        goto L_1E701FC;
        L_1E70180:
        if (x22 == 0) goto L_1E7019C;
        if (object == 0) goto L_1E7021C;
        L_1E70188:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1E70200;
        L_1E7019C:
        if (MEM8(this + 0x70) == 0) goto L_1E701CC;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1E701D8;
        if ((x0 & 1) == 0) goto L_1E701E8;
        x8 = 0xa4a52c;
        goto L_1E701FC;
        L_1E701CC:
        x8 = 0xa4a414;
        goto L_1E701FC;
        L_1E701D8:
        if ((x0 & 1) == 0) goto L_1E701F4;
        x8 = 0xa4a46c;
        goto L_1E701FC;
        L_1E701E8:
        x8 = 0xa4a4f0;
        goto L_1E701FC;
        L_1E701F4:
        x8 = 0xa4a444;
        L_1E701FC:
        MEM64(this + 0x18) = x8;
        L_1E70200:
        MEM64(this + 0x38) = 0xa4a3cc;
        return;
        L_1E7021C:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1E70234 Offset: 0x1E70234
    public virtual void Invoke(Fader sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1E70248 Offset: 0x1E70248
    public virtual IAsyncResult BeginInvoke(Fader sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1E70268 Offset: 0x1E70268
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
