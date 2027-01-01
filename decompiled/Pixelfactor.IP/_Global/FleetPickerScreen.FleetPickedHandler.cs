// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 752
// ============================================================================
public sealed class FleetPickerScreen.FleetPickedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1E830E8 Offset: 0x1E830E8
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
            goto L_1E8313C;
        }
        if (MEM8(method + 0x52) != 3) goto L_1E83178;
        x8 = 0xa4a92c;
        goto L_1E831BC;
        L_1E8313C:
        if (x22 != 2) goto L_1E83174;
        if (MEM8(this + 0x70) == 0) goto L_1E8318C;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1E83198;
        if ((x0 & 1) == 0) goto L_1E831A8;
        x8 = 0xa4aa6c;
        goto L_1E831BC;
        L_1E83174:
        if (x21 == 0) goto L_1E831DC;
        L_1E83178:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1E831C0;
        L_1E8318C:
        x8 = 0xa4a900;
        goto L_1E831BC;
        L_1E83198:
        if ((x0 & 1) == 0) goto L_1E831B4;
        x8 = 0xa4a97c;
        goto L_1E831BC;
        L_1E831A8:
        x8 = 0xa4aa18;
        goto L_1E831BC;
        L_1E831B4:
        x8 = 0xa4a948;
        L_1E831BC:
        MEM64(this + 0x18) = x8;
        L_1E831C0:
        MEM64(this + 0x38) = 0xa4a8a0;
        return;
        L_1E831DC:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1E831F4 Offset: 0x1E831F4
    public virtual void Invoke(FleetPickerScreen sender, bool result, FleetPickerItem item)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1E8320C Offset: 0x1E8320C
    public virtual IAsyncResult BeginInvoke(FleetPickerScreen sender, bool result, FleetPickerItem item, AsyncCallback callback, object object)
    {
        local_2c = (result & 1);
        if ((*(0x3B0A554) & 1) != 0) {
            x1 = sender;
            x19 = object;
            x2 = result;
            x20 = callback;
            x21 = this;
            x22 = item;
            x23 = sender;
            x24 = &slot(typeof(bool));
            x3 = item;
            x4 = callback;
            x5 = object;
            goto L_1E83264;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
        *(0x3B0A554) = 1;
        x24 = &slot(typeof(bool));
        L_1E83264:
        local_20 = 0;
        local_8 = sender;
        il2cpp_helper_0xB0EA88(MEM64(x24));
        local_10 = x0;
        local_18 = item;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1E832A8 Offset: 0x1E832A8
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
