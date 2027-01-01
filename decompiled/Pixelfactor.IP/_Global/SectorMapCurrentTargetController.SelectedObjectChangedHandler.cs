// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 520
// ============================================================================
public sealed class SectorMapCurrentTargetController.SelectedObjectChangedHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x21BDDC8 Offset: 0x21BDDC8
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
            goto L_21BDE1C;
        }
        if (MEM8(method + 0x52) != 2) goto L_21BDE58;
        x8 = 0xa56b78;
        goto L_21BDE9C;
        L_21BDE1C:
        if (x22 != 1) goto L_21BDE54;
        if (MEM8(this + 0x70) == 0) goto L_21BDE6C;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_21BDE78;
        if ((x0 & 1) == 0) goto L_21BDE88;
        x8 = 0xa56d30;
        goto L_21BDE9C;
        L_21BDE54:
        if (x21 == 0) goto L_21BDEBC;
        L_21BDE58:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_21BDEA0;
        L_21BDE6C:
        x8 = 0xa56b34;
        goto L_21BDE9C;
        L_21BDE78:
        if ((x0 & 1) == 0) goto L_21BDE94;
        x8 = 0xa56c08;
        goto L_21BDE9C;
        L_21BDE88:
        x8 = 0xa56cc4;
        goto L_21BDE9C;
        L_21BDE94:
        x8 = 0xa56bb4;
        L_21BDE9C:
        MEM64(this + 0x18) = x8;
        L_21BDEA0:
        MEM64(this + 0x38) = 0xa56ac4;
        return;
        L_21BDEBC:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x21BDED4 Offset: 0x21BDED4
    public virtual void Invoke(SectorMapCurrentTargetController sender, Nullable<SectorMapSelectionItem> newItem)
    {
        local_20 = MEM64(newItem + 0x20);
        local_0 = MEM64(newItem);
        local_8 = MEM64(newItem + 0x8);
        t1 = INDIRECT_CALL(MEM64(this + 0x18))(MEM64(this + 0x40), sender, sp, MEM64(this + 0x28), x4, x5, x6, x7);
        return;
    }

    // RVA: 0x21BDF10 Offset: 0x21BDF10
    public virtual IAsyncResult BeginInvoke(SectorMapCurrentTargetController sender, Nullable<SectorMapSelectionItem> newItem, AsyncCallback callback, object object)
    {
        if ((*(0x3B0C3A5) & 1) != 0) {
            x19 = object;
            x2 = newItem;
            x20 = callback;
            x21 = this;
            x22 = newItem;
            x23 = sender;
            x24 = &slot(typeof(System.Nullable<SectorMapSelectionItem>));
            x3 = callback;
            x4 = object;
            goto L_21BDF60;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Nullable<SectorMapSelectionItem>));
        *(0x3B0C3A5) = 1;
        x24 = &slot(typeof(System.Nullable<SectorMapSelectionItem>));
        L_21BDF60:
        local_18 = 0;
        local_8 = sender;
        il2cpp_helper_0xB0EA88(MEM64(x24));
        local_10 = x0;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x21BDFA4 Offset: 0x21BDFA4
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
