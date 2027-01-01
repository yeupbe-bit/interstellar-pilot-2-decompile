// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1117
// ============================================================================
public sealed class MissileLockController.MissileLockHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F1F1E4 Offset: 0x1F1F1E4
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
            goto L_1F1F238;
        }
        if (MEM8(method + 0x52) != 2) goto L_1F1F274;
        x8 = 0xa4f198;
        goto L_1F1F2B8;
        L_1F1F238:
        if (x22 != 1) goto L_1F1F270;
        if (MEM8(this + 0x70) == 0) goto L_1F1F288;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F1F294;
        if ((x0 & 1) == 0) goto L_1F1F2A4;
        x8 = 0xa4f2b4;
        goto L_1F1F2B8;
        L_1F1F270:
        if (x21 == 0) goto L_1F1F2D8;
        L_1F1F274:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F1F2BC;
        L_1F1F288:
        x8 = 0xa4f174;
        goto L_1F1F2B8;
        L_1F1F294:
        if ((x0 & 1) == 0) goto L_1F1F2B0;
        x8 = 0xa4f1dc;
        goto L_1F1F2B8;
        L_1F1F2A4:
        x8 = 0xa4f268;
        goto L_1F1F2B8;
        L_1F1F2B0:
        x8 = 0xa4f1ac;
        L_1F1F2B8:
        MEM64(this + 0x18) = x8;
        L_1F1F2BC:
        MEM64(this + 0x38) = 0xa4f11c;
        return;
        L_1F1F2D8:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F1F2F0 Offset: 0x1F1F2F0
    public virtual void Invoke(MissileLockController sender, Unit entity)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F1F304 Offset: 0x1F1F304
    public virtual IAsyncResult BeginInvoke(MissileLockController sender, Unit entity, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = entity;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F1F32C Offset: 0x1F1F32C
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
