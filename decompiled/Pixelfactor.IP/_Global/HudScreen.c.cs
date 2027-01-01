// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 700
// ============================================================================
private sealed class HudScreen.<>c
{
    // ---- Fields ----
    public static readonly HudScreen.<>c <>9; // 0x0
    public static Action<UniverseMapScreen> <>9__178_0; // 0x8

    // ---- Methods ----

    // RVA: 0x21F9184 Offset: 0x21F9184
    private static void .cctor()
    {
        if ((*(0x3B0C627) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.<>c));
            goto L_21F91B4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.<>c));
        *(0x3B0C627) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.<>c));
        L_21F91B4:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21F91F0;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21F91F0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21F91F4 Offset: 0x21F91F4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21F91FC Offset: 0x21F91FC
    internal void <ShowUniverseMap>b__178_0(UniverseMapScreen screen)
    {
        if (screen == 0) {
            x0 = this;
            x1 = screen;
            goto L_21F9224;
        }
        Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.AutoSelectPlayerSector(screen);
        Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CenterOnPlayerSector(screen); // tail call
        return;
        L_21F9224:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
