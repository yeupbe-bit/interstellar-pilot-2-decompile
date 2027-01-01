// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1080
// ============================================================================
public sealed class EngineASX.UnitDestroyedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F0FAD8 Offset: 0x1F0FAD8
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
            goto L_1F0FB2C;
        }
        if (MEM8(method + 0x52) != 2) goto L_1F0FB68;
        x8 = 0xa4e048;
        goto L_1F0FBAC;
        L_1F0FB2C:
        if (x22 != 1) goto L_1F0FB64;
        if (MEM8(this + 0x70) == 0) goto L_1F0FB7C;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F0FB88;
        if ((x0 & 1) == 0) goto L_1F0FB98;
        x8 = 0xa4e164;
        goto L_1F0FBAC;
        L_1F0FB64:
        if (x21 == 0) goto L_1F0FBCC;
        L_1F0FB68:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F0FBB0;
        L_1F0FB7C:
        x8 = 0xa4e024;
        goto L_1F0FBAC;
        L_1F0FB88:
        if ((x0 & 1) == 0) goto L_1F0FBA4;
        x8 = 0xa4e08c;
        goto L_1F0FBAC;
        L_1F0FB98:
        x8 = 0xa4e118;
        goto L_1F0FBAC;
        L_1F0FBA4:
        x8 = 0xa4e05c;
        L_1F0FBAC:
        MEM64(this + 0x18) = x8;
        L_1F0FBB0:
        MEM64(this + 0x38) = 0xa4dfcc;
        return;
        L_1F0FBCC:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F0FBE4 Offset: 0x1F0FBE4
    public virtual void Invoke(EngineASX engine, Unit unit)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F0FBF8 Offset: 0x1F0FBF8
    public virtual IAsyncResult BeginInvoke(EngineASX engine, Unit unit, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = engine;
        local_10 = unit;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F0FC20 Offset: 0x1F0FC20
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
