// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 851
// ============================================================================
private sealed class BuildModePlacementScreen.<>c
{
    // ---- Fields ----
    public static readonly BuildModePlacementScreen.<>c <>9; // 0x0
    public static Action<CreateUnitVariantScreen> <>9__52_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1EA4CA4 Offset: 0x1EA4CA4
    private static void .cctor()
    {
        if ((*(0x3B0A6EC) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.<>c));
            goto L_1EA4CD4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.<>c));
        *(0x3B0A6EC) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.<>c));
        L_1EA4CD4:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1EA4D10;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1EA4D10:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EA4D14 Offset: 0x1EA4D14
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EA4D1C Offset: 0x1EA4D1C
    internal void <CustomizeButtonClick>b__52_0(CreateUnitVariantScreen screen)
    {
        if (screen == 0) {
            x0 = this;
            x1 = screen;
            goto L_1EA4D34;
        }
        MEM8(screen + 0xAC) = 1;
        return;
        L_1EA4D34:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }
}
