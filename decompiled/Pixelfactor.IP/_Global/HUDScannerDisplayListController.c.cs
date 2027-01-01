// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 894
// ============================================================================
private sealed class HUDScannerDisplayListController.<>c
{
    // ---- Fields ----
    public static readonly HUDScannerDisplayListController.<>c <>9; // 0x0
    public static Func<HUDScannerItem, float> <>9__20_0; // 0x8
    public static Func<HUDScannerItem, float> <>9__20_1; // 0x10

    // ---- Methods ----

    // RVA: 0x1EB6450 Offset: 0x1EB6450
    private static void .cctor()
    {
        if ((*(0x3B0A79F) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.<>c));
            goto L_1EB6480;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.<>c));
        *(0x3B0A79F) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.<>c));
        L_1EB6480:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1EB64BC;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1EB64BC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EB64C0 Offset: 0x1EB64C0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EB64C8 Offset: 0x1EB64C8
    internal float <GetItems>b__20_0(HUDScannerItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EB64DC;
        }
        return this;
        L_1EB64DC:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }

    // RVA: 0x1EB64E0 Offset: 0x1EB64E0
    internal float <GetItems>b__20_1(HUDScannerItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1EB64F4;
        }
        return this;
        L_1EB64F4:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }
}
