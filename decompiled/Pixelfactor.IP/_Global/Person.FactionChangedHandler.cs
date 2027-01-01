// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1122
// ============================================================================
public sealed class Person.FactionChangedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F23344 Offset: 0x1F23344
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
            goto L_1F23398;
        }
        if (MEM8(method + 0x52) != 3) goto L_1F233D4;
        x8 = 0xa4f4c8;
        goto L_1F23418;
        L_1F23398:
        if (x22 != 2) goto L_1F233D0;
        if (MEM8(this + 0x70) == 0) goto L_1F233E8;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F233F4;
        if ((x0 & 1) == 0) goto L_1F23404;
        x8 = 0xa4f604;
        goto L_1F23418;
        L_1F233D0:
        if (x21 == 0) goto L_1F23438;
        L_1F233D4:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F2341C;
        L_1F233E8:
        x8 = 0xa4f4a0;
        goto L_1F23418;
        L_1F233F4:
        if ((x0 & 1) == 0) goto L_1F23410;
        x8 = 0xa4f514;
        goto L_1F23418;
        L_1F23404:
        x8 = 0xa4f5b0;
        goto L_1F23418;
        L_1F23410:
        x8 = 0xa4f4e0;
        L_1F23418:
        MEM64(this + 0x18) = x8;
        L_1F2341C:
        MEM64(this + 0x38) = 0xa4f440;
        return;
        L_1F23438:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F23450 Offset: 0x1F23450
    public virtual void Invoke(Person sender, Faction oldFaction, Faction newFaction)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F23464 Offset: 0x1F23464
    public virtual IAsyncResult BeginInvoke(Person sender, Faction oldFaction, Faction newFaction, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_0 = sender;
        local_8 = oldFaction;
        local_10 = newFaction;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F23490 Offset: 0x1F23490
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
