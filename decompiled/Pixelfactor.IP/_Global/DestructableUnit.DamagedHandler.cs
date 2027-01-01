// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1172
// ============================================================================
public sealed class DestructableUnit.DamagedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F3B460 Offset: 0x1F3B460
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
            goto L_1F3B4B4;
        }
        if (MEM8(method + 0x52) != 4) goto L_1F3B4F0;
        x8 = 0xa4fb50;
        goto L_1F3B534;
        L_1F3B4B4:
        if (x22 != 3) goto L_1F3B4EC;
        if (MEM8(this + 0x70) == 0) goto L_1F3B504;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F3B510;
        if ((x0 & 1) == 0) goto L_1F3B520;
        x8 = 0xa4fcac;
        goto L_1F3B534;
        L_1F3B4EC:
        if (x21 == 0) goto L_1F3B554;
        L_1F3B4F0:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F3B538;
        L_1F3B504:
        x8 = 0xa4fb28;
        goto L_1F3B534;
        L_1F3B510:
        if ((x0 & 1) == 0) goto L_1F3B52C;
        x8 = 0xa4fb9c;
        goto L_1F3B534;
        L_1F3B520:
        x8 = 0xa4fc48;
        goto L_1F3B534;
        L_1F3B52C:
        x8 = 0xa4fb68;
        L_1F3B534:
        MEM64(this + 0x18) = x8;
        L_1F3B538:
        MEM64(this + 0x38) = 0xa4fab8;
        return;
        L_1F3B554:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F3B56C Offset: 0x1F3B56C
    public virtual void Invoke(DestructableUnit sender, Unit inflictor, Faction inflictorFaction, float damage)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F3B580 Offset: 0x1F3B580
    public virtual IAsyncResult BeginInvoke(DestructableUnit sender, Unit inflictor, Faction inflictorFaction, float damage, AsyncCallback callback, object object)
    {
        local_3c = f0;
        if ((*(0x3B0ACB2) & 1) != 0) {
            x1 = sender;
            x19 = callback;
            x2 = inflictor;
            x20 = damage;
            x21 = this;
            x22 = inflictorFaction;
            x23 = inflictor;
            x24 = sender;
            x25 = &slot(typeof(float));
            x3 = inflictorFaction;
            x4 = damage;
            x5 = callback;
            x6 = object;
            goto L_1F3B5DC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
        *(0x3B0ACB2) = 1;
        x25 = &slot(typeof(float));
        L_1F3B5DC:
        local_8 = sender;
        local_10 = inflictor;
        local_28 = 0;
        local_18 = inflictorFaction;
        il2cpp_helper_0xB0EA88(MEM64(x25));
        local_20 = x0;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F3B628 Offset: 0x1F3B628
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
