// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 373
// ============================================================================
public sealed class SectorPickerScreen.ScenePickedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x2177F50 Offset: 0x2177F50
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
            goto L_2177FA4;
        }
        if (MEM8(method + 0x52) != 2) goto L_2177FE0;
        x8 = 0xa55e50;
        goto L_2178024;
        L_2177FA4:
        if (x22 != 1) goto L_2177FDC;
        if (MEM8(this + 0x70) == 0) goto L_2177FF4;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_2178000;
        if ((x0 & 1) == 0) goto L_2178010;
        x8 = 0xa55f6c;
        goto L_2178024;
        L_2177FDC:
        if (x21 == 0) goto L_2178044;
        L_2177FE0:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_2178028;
        L_2177FF4:
        x8 = 0xa55e2c;
        goto L_2178024;
        L_2178000:
        if ((x0 & 1) == 0) goto L_217801C;
        x8 = 0xa55e94;
        goto L_2178024;
        L_2178010:
        x8 = 0xa55f20;
        goto L_2178024;
        L_217801C:
        x8 = 0xa55e64;
        L_2178024:
        MEM64(this + 0x18) = x8;
        L_2178028:
        MEM64(this + 0x38) = 0xa55dd4;
        return;
        L_2178044:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x217805C Offset: 0x217805C
    public virtual void Invoke(SectorPickerScreen sender, List<SectorPickerItem> selectedItems)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x2178070 Offset: 0x2178070
    public virtual IAsyncResult BeginInvoke(SectorPickerScreen sender, List<SectorPickerItem> selectedItems, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = selectedItems;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x2178098 Offset: 0x2178098
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
