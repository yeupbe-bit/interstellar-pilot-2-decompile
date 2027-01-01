// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 116
// ============================================================================
private sealed class DockUIHeader.<>c
{
    // ---- Fields ----
    public static readonly DockUIHeader.<>c <>9; // 0x0
    public static Action<UniverseMapScreen> <>9__31_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1E6C418 Offset: 0x1E6C418
    private static void .cctor()
    {
        if ((*(0x3B0A44B) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.DockUIHeader.<>c));
            goto L_1E6C448;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.DockUIHeader.<>c));
        *(0x3B0A44B) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.DockUIHeader.<>c));
        L_1E6C448:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E6C484;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E6C484:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E6C488 Offset: 0x1E6C488
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E6C490 Offset: 0x1E6C490
    internal void <ToggleUniverseMap>b__31_0(UniverseMapScreen screen)
    {
        if (screen == 0) {
            x0 = this;
            x1 = screen;
            goto L_1E6C4B8;
        }
        Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.AutoSelectPlayerSector(screen);
        Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CenterOnPlayerSector(screen); // tail call
        return;
        L_1E6C4B8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
