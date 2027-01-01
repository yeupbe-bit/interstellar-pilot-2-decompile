// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 212
// ============================================================================
public sealed class ScenarioLoaderUI.LoadingScenarioHandler : MulticastDelegate
{
    // ---- Methods ----

    // RVA: 0x1F8AAF0 Offset: 0x1F8AAF0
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
            goto L_1F8AB44;
        }
        if (MEM8(method + 0x52) != 2) goto L_1F8AB80;
        x8 = 0xa51178;
        goto L_1F8ABC4;
        L_1F8AB44:
        if (x22 != 1) goto L_1F8AB7C;
        if (MEM8(this + 0x70) == 0) goto L_1F8AB94;
        il2cpp_helper_0xB0EA00(method);
        il2cpp_helper_0xB0EED4(method);
        if ((x0 & 1) == 0) goto L_1F8ABA0;
        if ((x0 & 1) == 0) goto L_1F8ABB0;
        x8 = 0xa51294;
        goto L_1F8ABC4;
        L_1F8AB7C:
        if (x21 == 0) goto L_1F8ABE4;
        L_1F8AB80:
        MEM64(this + 0x18) = MEM64(this + 0x10);
        MEM64(this + 0x40) = MEM64(this + 0x20);
        goto L_1F8ABC8;
        L_1F8AB94:
        x8 = 0xa51154;
        goto L_1F8ABC4;
        L_1F8ABA0:
        if ((x0 & 1) == 0) goto L_1F8ABBC;
        x8 = 0xa511bc;
        goto L_1F8ABC4;
        L_1F8ABB0:
        x8 = 0xa51248;
        goto L_1F8ABC4;
        L_1F8ABBC:
        x8 = 0xa5118c;
        L_1F8ABC4:
        MEM64(this + 0x18) = x8;
        L_1F8ABC8:
        MEM64(this + 0x38) = 0xa510fc;
        return;
        L_1F8ABE4:
        il2cpp_helper_0xB0EBD0(0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F9BCE4 Offset: 0x1F9BCE4
    public virtual void Invoke(ScenarioLoaderUI sender, ScenarioLoadData loadData)
    {
        goto MEM64(this + 0x18); // indirect jump / switch
    }

    // RVA: 0x1F9BCF8 Offset: 0x1F9BCF8
    public virtual IAsyncResult BeginInvoke(ScenarioLoaderUI sender, ScenarioLoadData loadData, AsyncCallback callback, object object)
    {
        local_18 = 0;
        local_20 = x30;
        local_8 = sender;
        local_10 = loadData;
        il2cpp_helper_0xB0E914(this);
        return x0;
    }

    // RVA: 0x1F9BD20 Offset: 0x1F9BD20
    public virtual void EndInvoke(IAsyncResult result)
    {
        il2cpp_helper_0xB0E918(result); // tail call
        return;
    }
}
