// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1110
// ============================================================================
public sealed class GamePlayer.MessageAddRemovedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F1DCC4 Offset: 0x1F1DCC4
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
            goto L_1F1DD18;
        }
        if (MEM8(method + 0x52) != 3) goto L_1F1DD54;
        x8 = 0xa4ef00;
        goto L_1F1DD98;
        L_1F1DD18:
        if (x22 != 2) goto L_1F1DD50;
        if (MEM8(this + 0x70) == 0) goto L_1F1DD68;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F1DD74;
        if ((x0 & 1) == 0) goto L_1F1DD84;
        x8 = 0xa4f044;
        goto L_1F1DD98;
        L_1F1DD50:
        if (x21 == 0) goto L_1F1DDB8;
        L_1F1DD54:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F1DD9C;
        L_1F1DD68:
        x8 = 0xa4eed4;
        goto L_1F1DD98;
        L_1F1DD74:
        if ((x0 & 1) == 0) goto L_1F1DD90;
        x8 = 0xa4ef54;
        goto L_1F1DD98;
        L_1F1DD84:
        x8 = 0xa4eff0;
        goto L_1F1DD98;
        L_1F1DD90:
        x8 = 0xa4ef1c;
        L_1F1DD98:
        MEM64(this + 0x18) = x8;
        L_1F1DD9C:
        MEM64(this + 0x38) = 0xa4ee74;
        return;
        L_1F1DDB8:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F1DDD0 Offset: 0x1F1DDD0
    public virtual void Invoke(GamePlayer sender, PlayerActiveMessage m, bool added)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F1DDE8 Offset: 0x1F1DDE8
    public virtual IAsyncResult BeginInvoke(GamePlayer sender, PlayerActiveMessage m, bool added, AsyncCallback callback, object object)
    {
        local_2c = (added & 1);
        if ((*(0x3B0AB7E) & 1) != 0) {
            x1 = sender;
            x19 = object;
            x2 = m;
            x20 = callback;
            x21 = this;
            x22 = m;
            x23 = sender;
            x24 = &slot(typeof(bool));
            x3 = added;
            x4 = callback;
            x5 = object;
            goto L_1F1DE40;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
        *(0x3B0AB7E) = 1;
        x24 = &slot(typeof(bool));
        L_1F1DE40:
        local_8 = sender;
        local_10 = m;
        local_20 = 0;
        il2cpp_helper_0xB0EA88(MEM64(x24));
        local_18 = x0;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F1DE84 Offset: 0x1F1DE84
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
