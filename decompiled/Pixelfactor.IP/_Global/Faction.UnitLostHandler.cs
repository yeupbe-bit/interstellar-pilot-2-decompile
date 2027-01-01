// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1916
// ============================================================================
public sealed class Faction.UnitLostHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x20CD36C Offset: 0x20CD36C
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
            goto L_20CD3C0;
        }
        if (MEM8(method + 0x52) != 3) goto L_20CD3FC;
        x8 = 0xa53394;
        goto L_20CD440;
        L_20CD3C0:
        if (x22 != 2) goto L_20CD3F8;
        if (MEM8(this + 0x70) == 0) goto L_20CD410;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_20CD41C;
        if ((x0 & 1) == 0) goto L_20CD42C;
        x8 = 0xa534d0;
        goto L_20CD440;
        L_20CD3F8:
        if (x21 == 0) goto L_20CD460;
        L_20CD3FC:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_20CD444;
        L_20CD410:
        x8 = 0xa5336c;
        goto L_20CD440;
        L_20CD41C:
        if ((x0 & 1) == 0) goto L_20CD438;
        x8 = 0xa533e0;
        goto L_20CD440;
        L_20CD42C:
        x8 = 0xa5347c;
        goto L_20CD440;
        L_20CD438:
        x8 = 0xa533ac;
        L_20CD440:
        MEM64(this + 0x18) = x8;
        L_20CD444:
        MEM64(this + 0x38) = 0xa5330c;
        return;
        L_20CD460:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x20CD478 Offset: 0x20CD478
    public virtual void Invoke(Unit lostUnit, Unit destroyerUnit, Faction sourceFaction)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x20CD48C Offset: 0x20CD48C
    public virtual IAsyncResult BeginInvoke(Unit lostUnit, Unit destroyerUnit, Faction sourceFaction, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_0 = lostUnit;
        local_8 = destroyerUnit;
        local_10 = sourceFaction;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x20CD4B8 Offset: 0x20CD4B8
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
