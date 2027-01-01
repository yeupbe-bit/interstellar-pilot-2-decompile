// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 167
// ============================================================================
private sealed class LogScreen.<>c
{
    // ---- Fields ----
    public static readonly LogScreen.<>c <>9; // 0x0
    public static Action<UniverseMapScreen> <>9__39_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1F89EF0 Offset: 0x1F89EF0
    private static void .cctor()
    {
        if ((*(0x3B0AFF0) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.LogScreen.<>c));
            goto L_1F89F20;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.LogScreen.<>c));
        *(0x3B0AFF0) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.LogScreen.<>c));
        L_1F89F20:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F89F5C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F89F5C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F89F60 Offset: 0x1F89F60
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F89F68 Offset: 0x1F89F68
    internal void <ShowUniverseMapButtonActivated>b__39_0(UniverseMapScreen screen)
    {
        if (screen == 0) {
            x0 = this;
            x1 = screen;
            goto L_1F89F90;
        }
        Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.AutoSelectPlayerSector(screen);
        Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CenterOnPlayerSector(screen); // tail call
        return;
        L_1F89F90:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
