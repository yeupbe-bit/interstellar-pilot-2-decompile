// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1083
// ============================================================================
public sealed class EngineASX.UnitKilledHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F0FEE0 Offset: 0x1F0FEE0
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
            goto L_1F0FF34;
        }
        if (MEM8(method + 0x52) != 5) goto L_1F0FF70;
        x8 = 0xa4e824;
        goto L_1F0FFB4;
        L_1F0FF34:
        if (x22 != 4) goto L_1F0FF6C;
        if (MEM8(this + 0x70) == 0) goto L_1F0FF84;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F0FF90;
        if ((x0 & 1) == 0) goto L_1F0FFA0;
        x8 = 0xa4e9a0;
        goto L_1F0FFB4;
        L_1F0FF6C:
        if (x21 == 0) goto L_1F0FFD4;
        L_1F0FF70:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F0FFB8;
        L_1F0FF84:
        x8 = 0xa4e7f4;
        goto L_1F0FFB4;
        L_1F0FF90:
        if ((x0 & 1) == 0) goto L_1F0FFAC;
        x8 = 0xa4e880;
        goto L_1F0FFB4;
        L_1F0FFA0:
        x8 = 0xa4e934;
        goto L_1F0FFB4;
        L_1F0FFAC:
        x8 = 0xa4e844;
        L_1F0FFB4:
        MEM64(this + 0x18) = x8;
        L_1F0FFB8:
        MEM64(this + 0x38) = 0xa4e77c;
        return;
        L_1F0FFD4:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F0FFEC Offset: 0x1F0FFEC
    public virtual void Invoke(EngineASX engine, Unit unit, Sector sector, Unit attackingUnit, Faction attackerFaction)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F10000 Offset: 0x1F10000
    public virtual IAsyncResult BeginInvoke(EngineASX engine, Unit unit, Sector sector, Unit attackingUnit, Faction attackerFaction, AsyncCallback callback, object object)
    {
        local_28 = 0;
        local_30 = x30;
        local_0 = engine;
        local_8 = unit;
        local_10 = sector;
        local_18 = attackingUnit;
        local_20 = attackerFaction;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F10030 Offset: 0x1F10030
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
