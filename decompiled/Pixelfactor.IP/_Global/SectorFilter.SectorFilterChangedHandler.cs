// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 928
// ============================================================================
public sealed class SectorFilter.SectorFilterChangedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1EBC050 Offset: 0x1EBC050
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
            goto L_1EBC0A4;
        }
        if (MEM8(method + 0x52) != 1) goto L_1EBC0AC;
        x8 = 0xa4cb8c;
        goto L_1EBC120;
        L_1EBC0A4:
        if (x22 == 0) goto L_1EBC0C0;
        if (object == 0) goto L_1EBC140;
        L_1EBC0AC:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1EBC124;
        L_1EBC0C0:
        if (MEM8(this + 0x70) == 0) goto L_1EBC0F0;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1EBC0FC;
        if ((x0 & 1) == 0) goto L_1EBC10C;
        x8 = 0xa4cc84;
        goto L_1EBC120;
        L_1EBC0F0:
        x8 = 0xa4cb6c;
        goto L_1EBC120;
        L_1EBC0FC:
        if ((x0 & 1) == 0) goto L_1EBC118;
        x8 = 0xa4cbc4;
        goto L_1EBC120;
        L_1EBC10C:
        x8 = 0xa4cc48;
        goto L_1EBC120;
        L_1EBC118:
        x8 = 0xa4cb9c;
        L_1EBC120:
        MEM64(this + 0x18) = x8;
        L_1EBC124:
        MEM64(this + 0x38) = 0xa4cb24;
        return;
        L_1EBC140:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1EBC158 Offset: 0x1EBC158
    public virtual void Invoke(SectorFilter sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1EBC16C Offset: 0x1EBC16C
    public virtual IAsyncResult BeginInvoke(SectorFilter sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1EBC18C Offset: 0x1EBC18C
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
