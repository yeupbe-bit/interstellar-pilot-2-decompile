// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1174
// ============================================================================
public sealed class HudCamera.LostTargetHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F3D564 Offset: 0x1F3D564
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
            goto L_1F3D5B8;
        }
        if (MEM8(method + 0x52) != 2) goto L_1F3D5F4;
        x8 = 0xa4fddc;
        goto L_1F3D638;
        L_1F3D5B8:
        if (x22 != 1) goto L_1F3D5F0;
        if (MEM8(this + 0x70) == 0) goto L_1F3D608;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F3D614;
        if ((x0 & 1) == 0) goto L_1F3D624;
        x8 = 0xa4fef8;
        goto L_1F3D638;
        L_1F3D5F0:
        if (x21 == 0) goto L_1F3D658;
        L_1F3D5F4:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F3D63C;
        L_1F3D608:
        x8 = 0xa4fdb8;
        goto L_1F3D638;
        L_1F3D614:
        if ((x0 & 1) == 0) goto L_1F3D630;
        x8 = 0xa4fe20;
        goto L_1F3D638;
        L_1F3D624:
        x8 = 0xa4feac;
        goto L_1F3D638;
        L_1F3D630:
        x8 = 0xa4fdf0;
        L_1F3D638:
        MEM64(this + 0x18) = x8;
        L_1F3D63C:
        MEM64(this + 0x38) = 0xa4fd60;
        return;
        L_1F3D658:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F3D670 Offset: 0x1F3D670
    public virtual void Invoke(HudCamera sender, Unit lostTarget)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F3D684 Offset: 0x1F3D684
    public virtual IAsyncResult BeginInvoke(HudCamera sender, Unit lostTarget, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = lostTarget;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F3D6AC Offset: 0x1F3D6AC
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
