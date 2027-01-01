// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1289
// ============================================================================
public sealed class Fleet.AllObjectivesRemovedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1FA41B0 Offset: 0x1FA41B0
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
            goto L_1FA4204;
        }
        if (MEM8(method + 0x52) != 1) goto L_1FA420C;
        x8 = 0xa51390;
        goto L_1FA4280;
        L_1FA4204:
        if (x22 == 0) goto L_1FA4220;
        if (object == 0) goto L_1FA42A0;
        L_1FA420C:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1FA4284;
        L_1FA4220:
        if (MEM8(this + 0x70) == 0) goto L_1FA4250;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1FA425C;
        if ((x0 & 1) == 0) goto L_1FA426C;
        x8 = 0xa51488;
        goto L_1FA4280;
        L_1FA4250:
        x8 = 0xa51370;
        goto L_1FA4280;
        L_1FA425C:
        if ((x0 & 1) == 0) goto L_1FA4278;
        x8 = 0xa513c8;
        goto L_1FA4280;
        L_1FA426C:
        x8 = 0xa5144c;
        goto L_1FA4280;
        L_1FA4278:
        x8 = 0xa513a0;
        L_1FA4280:
        MEM64(this + 0x18) = x8;
        L_1FA4284:
        MEM64(this + 0x38) = 0xa51328;
        return;
        L_1FA42A0:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1FA42B8 Offset: 0x1FA42B8
    public virtual void Invoke(Fleet sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1FA42CC Offset: 0x1FA42CC
    public virtual IAsyncResult BeginInvoke(Fleet sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1FA42EC Offset: 0x1FA42EC
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
