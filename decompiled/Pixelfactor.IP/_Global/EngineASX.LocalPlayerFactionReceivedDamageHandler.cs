// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1074
// ============================================================================
public sealed class EngineASX.LocalPlayerFactionReceivedDamageHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F0F354 Offset: 0x1F0F354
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
            goto L_1F0F3A8;
        }
        if (MEM8(method + 0x52) != 6) goto L_1F0F3E4;
        x8 = 0xa4d348;
        goto L_1F0F428;
        L_1F0F3A8:
        if (x22 != 5) goto L_1F0F3E0;
        if (MEM8(this + 0x70) == 0) goto L_1F0F3F8;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F0F404;
        if ((x0 & 1) == 0) goto L_1F0F414;
        x8 = 0xa4d4e4;
        goto L_1F0F428;
        L_1F0F3E0:
        if (x21 == 0) goto L_1F0F448;
        L_1F0F3E4:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F0F42C;
        L_1F0F3F8:
        x8 = 0xa4d318;
        goto L_1F0F428;
        L_1F0F404:
        if ((x0 & 1) == 0) goto L_1F0F420;
        x8 = 0xa4d3a4;
        goto L_1F0F428;
        L_1F0F414:
        x8 = 0xa4d468;
        goto L_1F0F428;
        L_1F0F420:
        x8 = 0xa4d368;
        L_1F0F428:
        MEM64(this + 0x18) = x8;
        L_1F0F42C:
        MEM64(this + 0x38) = 0xa4d290;
        return;
        L_1F0F448:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F0F460 Offset: 0x1F0F460
    public virtual void Invoke(EngineASX sender, Faction playerFaction, Faction attackingFaction, Unit attackingUnit, float damage, DamageDirectType damageDirectType)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F0F474 Offset: 0x1F0F474
    public virtual IAsyncResult BeginInvoke(EngineASX sender, Faction playerFaction, Faction attackingFaction, Unit attackingUnit, float damage, DamageDirectType damageDirectType, AsyncCallback callback, object object)
    {
        local_4c = f0;
        local_48 = damage;
        if ((*(0x3B0AB04) & 1) != 0) {
            x1 = sender;
            x19 = callback;
            x2 = playerFaction;
            x20 = damageDirectType;
            x21 = this;
            x22 = attackingUnit;
            x23 = attackingFaction;
            x24 = playerFaction;
            x25 = sender;
            x26 = &slot(typeof(Pixelfactor.IP.Common.DamageDirectType));
            x27 = &slot(typeof(float));
            x3 = attackingFaction;
            x4 = attackingUnit;
            x5 = damage;
            x6 = damageDirectType;
            x7 = callback;
            goto L_1F0F4F0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.DamageDirectType));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
        *(0x3B0AB04) = 1;
        x26 = &slot(typeof(Pixelfactor.IP.Common.DamageDirectType));
        x27 = &slot(typeof(float));
        L_1F0F4F0:
        local_8 = sender;
        local_10 = playerFaction;
        local_18 = attackingFaction;
        local_20 = attackingUnit;
        local_38 = 0;
        il2cpp_helper_0xB0EA88(MEM64(x27));
        local_28 = x0;
        il2cpp_helper_0xB0EA88(MEM64(x26));
        local_30 = x0;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F0F554 Offset: 0x1F0F554
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
