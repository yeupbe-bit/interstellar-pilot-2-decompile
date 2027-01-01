// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1079
// ============================================================================
public sealed class EngineASX.SectorChangedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F0F984 Offset: 0x1F0F984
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
            goto L_1F0F9D8;
        }
        if (MEM8(method + 0x52) != 2) goto L_1F0FA14;
        x8 = 0xa4de1c;
        goto L_1F0FA58;
        L_1F0F9D8:
        if (x22 != 1) goto L_1F0FA10;
        if (MEM8(this + 0x70) == 0) goto L_1F0FA28;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F0FA34;
        if ((x0 & 1) == 0) goto L_1F0FA44;
        x8 = 0xa4df38;
        goto L_1F0FA58;
        L_1F0FA10:
        if (x21 == 0) goto L_1F0FA78;
        L_1F0FA14:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F0FA5C;
        L_1F0FA28:
        x8 = 0xa4ddf8;
        goto L_1F0FA58;
        L_1F0FA34:
        if ((x0 & 1) == 0) goto L_1F0FA50;
        x8 = 0xa4de60;
        goto L_1F0FA58;
        L_1F0FA44:
        x8 = 0xa4deec;
        goto L_1F0FA58;
        L_1F0FA50:
        x8 = 0xa4de30;
        L_1F0FA58:
        MEM64(this + 0x18) = x8;
        L_1F0FA5C:
        MEM64(this + 0x38) = 0xa4dda0;
        return;
        L_1F0FA78:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F0FA90 Offset: 0x1F0FA90
    public virtual void Invoke(EngineASX sender, Sector oldScene)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F0FAA4 Offset: 0x1F0FAA4
    public virtual IAsyncResult BeginInvoke(EngineASX sender, Sector oldScene, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = oldScene;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F0FACC Offset: 0x1F0FACC
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
