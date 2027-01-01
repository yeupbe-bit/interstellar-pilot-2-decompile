// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1148
// ============================================================================
public sealed class ActiveUnit.ActiveUnitDrawDistanceChanged : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F33804 Offset: 0x1F33804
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
            goto L_1F33858;
        }
        if (MEM8(method + 0x52) != 1) goto L_1F33860;
        x8 = 0xa4f8f4;
        goto L_1F338D4;
        L_1F33858:
        if (x22 == 0) goto L_1F33874;
        if (object == 0) goto L_1F338F4;
        L_1F33860:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F338D8;
        L_1F33874:
        if (MEM8(this + 0x70) == 0) goto L_1F338A4;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F338B0;
        if ((x0 & 1) == 0) goto L_1F338C0;
        x8 = 0xa4f9ec;
        goto L_1F338D4;
        L_1F338A4:
        x8 = 0xa4f8d4;
        goto L_1F338D4;
        L_1F338B0:
        if ((x0 & 1) == 0) goto L_1F338CC;
        x8 = 0xa4f92c;
        goto L_1F338D4;
        L_1F338C0:
        x8 = 0xa4f9b0;
        goto L_1F338D4;
        L_1F338CC:
        x8 = 0xa4f904;
        L_1F338D4:
        MEM64(this + 0x18) = x8;
        L_1F338D8:
        MEM64(this + 0x38) = 0xa4f88c;
        return;
        L_1F338F4:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F3390C Offset: 0x1F3390C
    public virtual void Invoke(ActiveUnit sender)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F33920 Offset: 0x1F33920
    public virtual IAsyncResult BeginInvoke(ActiveUnit sender, AsyncCallback callback, object object)
    {
        local_8 = 0;
        local_10 = x30;
        local_0 = sender;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F33940 Offset: 0x1F33940
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
