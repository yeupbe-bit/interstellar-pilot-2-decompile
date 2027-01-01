// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1406
// ============================================================================
public sealed class ActiveTurret.FireStateChangedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1FE25E4 Offset: 0x1FE25E4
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
            goto L_1FE2638;
        }
        if (MEM8(method + 0x52) != 2) goto L_1FE2674;
        x8 = 0xa52378;
        goto L_1FE26B8;
        L_1FE2638:
        if (x22 != 1) goto L_1FE2670;
        if (MEM8(this + 0x70) == 0) goto L_1FE2688;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1FE2694;
        if ((x0 & 1) == 0) goto L_1FE26A4;
        x8 = 0xa52494;
        goto L_1FE26B8;
        L_1FE2670:
        if (x21 == 0) goto L_1FE26D8;
        L_1FE2674:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1FE26BC;
        L_1FE2688:
        x8 = 0xa52354;
        goto L_1FE26B8;
        L_1FE2694:
        if ((x0 & 1) == 0) goto L_1FE26B0;
        x8 = 0xa523bc;
        goto L_1FE26B8;
        L_1FE26A4:
        x8 = 0xa52448;
        goto L_1FE26B8;
        L_1FE26B0:
        x8 = 0xa5238c;
        L_1FE26B8:
        MEM64(this + 0x18) = x8;
        L_1FE26BC:
        MEM64(this + 0x38) = 0xa522fc;
        return;
        L_1FE26D8:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1FE26F0 Offset: 0x1FE26F0
    public virtual void Invoke(ActiveTurret sender, TurretFireState oldState)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1FE2704 Offset: 0x1FE2704
    public virtual IAsyncResult BeginInvoke(ActiveTurret sender, TurretFireState oldState, AsyncCallback callback, object object)
    {
        local_2c = oldState;
        if ((*(0x3B0B348) & 1) != 0) {
            x1 = sender;
            x19 = object;
            x2 = oldState;
            x20 = callback;
            x21 = this;
            x22 = sender;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.TurretFireState));
            x3 = callback;
            x4 = object;
            goto L_1FE2754;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TurretFireState));
        *(0x3B0B348) = 1;
        x23 = &slot(typeof(Pixelfactor.IP.Engine.TurretFireState));
        L_1FE2754:
        local_18 = 0;
        local_8 = sender;
        il2cpp_helper_0xB0EA88(MEM64(x23));
        local_10 = x0;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1FE2798 Offset: 0x1FE2798
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
