// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 365
// ============================================================================
private sealed class UIHelper.<>c
{
    // ---- Fields ----
    public static readonly UIHelper.<>c <>9; // 0x0
    public static Func<CargoBayItem, float> <>9__0_0; // 0x8
    public static Func<CargoBayItem, float> <>9__1_0; // 0x10

    // ---- Methods ----

    // RVA: 0x2176DF8 Offset: 0x2176DF8
    private static void .cctor()
    {
        if ((*(0x3B0C0F1) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.UIHelper.<>c));
            goto L_2176E28;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UIHelper.<>c));
        *(0x3B0C0F1) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.UIHelper.<>c));
        L_2176E28:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2176E64;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2176E64:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2176E68 Offset: 0x2176E68
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2176E70 Offset: 0x2176E70
    internal float <GetCargoItems>b__0_0(CargoBayItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2176E80;
        }
        return Pixelfactor.IP.Engine.CargoBayItem.get_Load(e); // tail call
        L_2176E80:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2176E88 Offset: 0x2176E88
    internal float <GetCargoItems>b__1_0(CargoBayItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2176E98;
        }
        return Pixelfactor.IP.Engine.CargoBayItem.get_Load(e); // tail call
        L_2176E98:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
