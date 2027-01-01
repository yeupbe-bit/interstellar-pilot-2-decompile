// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1085
// ============================================================================
public sealed class EngineASX.WorldLoadedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F10190 Offset: 0x1F10190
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
            goto L_1F101E4;
        }
        if (MEM8(method + 0x52) != 1) goto L_1F101EC;
        x8 = 0xa4ecf0;
        goto L_1F10260;
        L_1F101E4:
        if (x22 == 0) goto L_1F10200;
        if (object == 0) goto L_1F10280;
        L_1F101EC:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F10264;
        L_1F10200:
        if (MEM8(this + 0x70) == 0) goto L_1F10230;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F1023C;
        if ((x0 & 1) == 0) goto L_1F1024C;
        x8 = 0xa4ede8;
        goto L_1F10260;
        L_1F10230:
        x8 = 0xa4ecd0;
        goto L_1F10260;
        L_1F1023C:
        if ((x0 & 1) == 0) goto L_1F10258;
        x8 = 0xa4ed28;
        goto L_1F10260;
        L_1F1024C:
        x8 = 0xa4edac;
        goto L_1F10260;
        L_1F10258:
        x8 = 0xa4ed00;
        L_1F10260:
        MEM64(this + 0x18) = x8;
        L_1F10264:
        MEM64(this + 0x38) = 0xa4ec88;
        return;
        L_1F10280:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F10298 Offset: 0x1F10298
    public virtual void Invoke(EngineASX sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F102AC Offset: 0x1F102AC
    public virtual IAsyncResult BeginInvoke(EngineASX sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F102CC Offset: 0x1F102CC
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
