// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1072
// ============================================================================
public sealed class EngineASX.PlayerPropertyChangedSectorHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F0F0A8 Offset: 0x1F0F0A8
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
            goto L_1F0F0FC;
        }
        if (MEM8(method + 0x52) != 3) goto L_1F0F138;
        x8 = 0xa4ce84;
        goto L_1F0F17C;
        L_1F0F0FC:
        if (x22 != 2) goto L_1F0F134;
        if (MEM8(this + 0x70) == 0) goto L_1F0F14C;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F0F158;
        if ((x0 & 1) == 0) goto L_1F0F168;
        x8 = 0xa4cfc0;
        goto L_1F0F17C;
        L_1F0F134:
        if (x21 == 0) goto L_1F0F19C;
        L_1F0F138:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F0F180;
        L_1F0F14C:
        x8 = 0xa4ce5c;
        goto L_1F0F17C;
        L_1F0F158:
        if ((x0 & 1) == 0) goto L_1F0F174;
        x8 = 0xa4ced0;
        goto L_1F0F17C;
        L_1F0F168:
        x8 = 0xa4cf6c;
        goto L_1F0F17C;
        L_1F0F174:
        x8 = 0xa4ce9c;
        L_1F0F17C:
        MEM64(this + 0x18) = x8;
        L_1F0F180:
        MEM64(this + 0x38) = 0xa4cdfc;
        return;
        L_1F0F19C:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F0F1B4 Offset: 0x1F0F1B4
    public virtual void Invoke(Unit unit, Sector oldSector, Sector newSector)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F0F1C8 Offset: 0x1F0F1C8
    public virtual IAsyncResult BeginInvoke(Unit unit, Sector oldSector, Sector newSector, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_0 = unit;
        local_8 = oldSector;
        local_10 = newSector;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F0F1F4 Offset: 0x1F0F1F4
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
