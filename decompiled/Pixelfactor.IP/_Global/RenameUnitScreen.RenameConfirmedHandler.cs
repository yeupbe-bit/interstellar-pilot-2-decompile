// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 541
// ============================================================================
public sealed class RenameUnitScreen.RenameConfirmedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x21C4E40 Offset: 0x21C4E40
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
            goto L_21C4E94;
        }
        if (MEM8(method + 0x52) != 3) goto L_21C4ED0;
        x8 = 0xa56edc;
        goto L_21C4F14;
        L_21C4E94:
        if (x22 != 2) goto L_21C4ECC;
        if (MEM8(this + 0x70) == 0) goto L_21C4EE4;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_21C4EF0;
        if ((x0 & 1) == 0) goto L_21C4F00;
        x8 = 0xa5701c;
        goto L_21C4F14;
        L_21C4ECC:
        if (x21 == 0) goto L_21C4F34;
        L_21C4ED0:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_21C4F18;
        L_21C4EE4:
        x8 = 0xa56eb0;
        goto L_21C4F14;
        L_21C4EF0:
        if ((x0 & 1) == 0) goto L_21C4F0C;
        x8 = 0xa56f2c;
        goto L_21C4F14;
        L_21C4F00:
        x8 = 0xa56fc8;
        goto L_21C4F14;
        L_21C4F0C:
        x8 = 0xa56ef8;
        L_21C4F14:
        MEM64(this + 0x18) = x8;
        L_21C4F18:
        MEM64(this + 0x38) = 0xa56e50;
        return;
        L_21C4F34:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x21C4F4C Offset: 0x21C4F4C
    public virtual void Invoke(RenameUnitScreen handler, bool rename, string newName)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x21C4F64 Offset: 0x21C4F64
    public virtual IAsyncResult BeginInvoke(RenameUnitScreen handler, bool rename, string newName, AsyncCallback callback, object object)
    {
        local_2c = (rename & 1);
        if ((*(0x3B0C3EE) & 1) != 0) {
            x1 = handler;
            x19 = object;
            x2 = rename;
            x20 = callback;
            x21 = this;
            x22 = newName;
            x23 = handler;
            x24 = &slot(typeof(bool));
            x3 = newName;
            x4 = callback;
            x5 = object;
            goto L_21C4FBC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
        *(0x3B0C3EE) = 1;
        x24 = &slot(typeof(bool));
        L_21C4FBC:
        local_20 = 0;
        local_8 = handler;
        il2cpp_helper_0xB0EA88(MEM64(x24));
        local_10 = x0;
        local_18 = newName;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x21C5000 Offset: 0x21C5000
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
