// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 849
// ============================================================================
public sealed class BuildModePlacementScreen.OnBuiltHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1EA49F4 Offset: 0x1EA49F4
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
            x20 = object;
            goto L_1EA4A4C;
        }
        if (MEM8(method + 0x52) != 1) goto L_1EA4A50;
        MEM64(this + 0x18) = 0xa4bb5c;
        goto L_1EA4A60;
        L_1EA4A4C:
        if (object == 0) goto L_1EA4A7C;
        L_1EA4A50:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        L_1EA4A60:
        MEM64(this + 0x38) = 0xa4bb14;
        return;
        L_1EA4A7C:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1EA4A94 Offset: 0x1EA4A94
    public virtual void Invoke(bool preferExit)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1EA4AAC Offset: 0x1EA4AAC
    public virtual IAsyncResult BeginInvoke(bool preferExit, AsyncCallback callback, object object)
    {
        local_1c = (preferExit & 1);
        if ((*(0x3B0A6EB) & 1) != 0) {
            x1 = preferExit;
            x19 = object;
            x2 = callback;
            x20 = callback;
            x21 = this;
            x22 = &slot(typeof(bool));
            x3 = object;
            goto L_1EA4AF8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
        *(0x3B0A6EB) = 1;
        x22 = &slot(typeof(bool));
        L_1EA4AF8:
        local_10 = 0;
        il2cpp_helper_0xB0EA88(MEM64(x22));
        local_8 = x0;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1EA4B34 Offset: 0x1EA4B34
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
