// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 578
// ============================================================================
public sealed class PatrolOrderCreatorScreen.OnPatrolRouteConfirmedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x21D4260 Offset: 0x21D4260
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
            goto L_21D42B4;
        }
        if (MEM8(method + 0x52) != 3) goto L_21D42F0;
        x8 = 0xa57378;
        goto L_21D4334;
        L_21D42B4:
        if (x22 != 2) goto L_21D42EC;
        if (MEM8(this + 0x70) == 0) goto L_21D4304;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_21D4310;
        if ((x0 & 1) == 0) goto L_21D4320;
        x8 = 0xa574b8;
        goto L_21D4334;
        L_21D42EC:
        if (x21 == 0) goto L_21D4354;
        L_21D42F0:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_21D4338;
        L_21D4304:
        x8 = 0xa5734c;
        goto L_21D4334;
        L_21D4310:
        if ((x0 & 1) == 0) goto L_21D432C;
        x8 = 0xa573c8;
        goto L_21D4334;
        L_21D4320:
        x8 = 0xa57464;
        goto L_21D4334;
        L_21D432C:
        x8 = 0xa57394;
        L_21D4334:
        MEM64(this + 0x18) = x8;
        L_21D4338:
        MEM64(this + 0x38) = 0xa572ec;
        return;
        L_21D4354:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x21D436C Offset: 0x21D436C
    public virtual void Invoke(IEnumerable<SectorTarget> sectorTargets, bool isLoop, bool repeat)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x21D4388 Offset: 0x21D4388
    public virtual IAsyncResult BeginInvoke(IEnumerable<SectorTarget> sectorTargets, bool isLoop, bool repeat, AsyncCallback callback, object object)
    {
        local_2c = (isLoop & 1);
        local_28 = (repeat & 1);
        if ((*(0x3B0C47B) & 1) != 0) {
            x1 = sectorTargets;
            x19 = object;
            x2 = isLoop;
            x20 = callback;
            x21 = this;
            x22 = sectorTargets;
            x23 = &slot(typeof(bool));
            x3 = repeat;
            x4 = callback;
            x5 = object;
            goto L_21D43E4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
        *(0x3B0C47B) = 1;
        x23 = &slot(typeof(bool));
        L_21D43E4:
        local_18 = 0;
        local_0 = sectorTargets;
        il2cpp_helper_0xB0EA88(MEM64(x23));
        local_8 = x0;
        il2cpp_helper_0xB0EA88(MEM64(x23));
        local_10 = x0;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x21D443C Offset: 0x21D443C
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
