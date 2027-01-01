// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 889
// ============================================================================
private sealed class RequiredProductItem.<>c
{
    // ---- Fields ----
    public static readonly RequiredProductItem.<>c <>9; // 0x0
    public static Func<IPProduct, string> <>9__5_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1EB4994 Offset: 0x1EB4994
    private static void .cctor()
    {
        if ((*(0x3B0A791) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.IAP.RequiredProductItem.<>c));
            goto L_1EB49C4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.IAP.RequiredProductItem.<>c));
        *(0x3B0A791) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.IAP.RequiredProductItem.<>c));
        L_1EB49C4:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1EB4A00;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1EB4A00:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EB4A04 Offset: 0x1EB4A04
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EB4A0C Offset: 0x1EB4A0C
    internal string <GetDescriptionText>b__5_0(IPProduct e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EB4A20;
        }
        return MEM64(e + 0x28);
        L_1EB4A20:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
