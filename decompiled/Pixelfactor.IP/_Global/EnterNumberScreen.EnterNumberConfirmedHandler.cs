// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 778
// ============================================================================
public sealed class EnterNumberScreen.EnterNumberConfirmedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1E842EC Offset: 0x1E842EC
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
            goto L_1E84340;
        }
        if (MEM8(method + 0x52) != 3) goto L_1E8437C;
        x8 = 0xa4b4d8;
        goto L_1E843C0;
        L_1E84340:
        if (x22 != 2) goto L_1E84378;
        if (MEM8(this + 0x70) == 0) goto L_1E84390;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1E8439C;
        if ((x0 & 1) == 0) goto L_1E843AC;
        x8 = 0xa4b618;
        goto L_1E843C0;
        L_1E84378:
        if (x21 == 0) goto L_1E843E0;
        L_1E8437C:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1E843C4;
        L_1E84390:
        x8 = 0xa4b4ac;
        goto L_1E843C0;
        L_1E8439C:
        if ((x0 & 1) == 0) goto L_1E843B8;
        x8 = 0xa4b528;
        goto L_1E843C0;
        L_1E843AC:
        x8 = 0xa4b5c4;
        goto L_1E843C0;
        L_1E843B8:
        x8 = 0xa4b4f4;
        L_1E843C0:
        MEM64(this + 0x18) = x8;
        L_1E843C4:
        MEM64(this + 0x38) = 0xa4b44c;
        return;
        L_1E843E0:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1E8A9E8 Offset: 0x1E8A9E8
    public virtual void Invoke(EnterNumberScreen handler, bool enteredValue, Nullable<int> newValue)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1E8AA00 Offset: 0x1E8AA00
    public virtual IAsyncResult BeginInvoke(EnterNumberScreen handler, bool enteredValue, Nullable<int> newValue, AsyncCallback callback, object object)
    {
        local_28 = newValue;
        local_24 = (enteredValue & 1);
        if ((*(0x3B0A5AD) & 1) != 0) {
            x1 = handler;
            x19 = object;
            x2 = enteredValue;
            x20 = callback;
            x21 = this;
            x22 = handler;
            x23 = &slot(typeof(System.Nullable<int>));
            x24 = &slot(typeof(bool));
            x3 = newValue;
            x4 = callback;
            x5 = object;
            goto L_1E8AA6C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Nullable<int>));
        *(0x3B0A5AD) = 1;
        x23 = &slot(typeof(System.Nullable<int>));
        x24 = &slot(typeof(bool));
        L_1E8AA6C:
        local_18 = 0;
        local_0 = handler;
        il2cpp_helper_0xB0EA88(MEM64(x24));
        local_8 = x0;
        il2cpp_helper_0xB0EA88(MEM64(x23));
        local_10 = x0;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1E8AAC4 Offset: 0x1E8AAC4
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
