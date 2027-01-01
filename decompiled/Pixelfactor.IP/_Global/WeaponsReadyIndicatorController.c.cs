// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 718
// ============================================================================
private sealed class WeaponsReadyIndicatorController.<>c
{
    // ---- Fields ----
    public static readonly WeaponsReadyIndicatorController.<>c <>9; // 0x0
    public static Func<TurretComponent, int> <>9__7_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1E7A5B4 Offset: 0x1E7A5B4
    private static void .cctor()
    {
        if ((*(0x3B0A4E0) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator.WeaponsReadyIndicatorController.<>c));
            goto L_1E7A5E4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator.WeaponsReadyIndicatorController.<>c));
        *(0x3B0A4E0) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator.WeaponsReadyIndicatorController.<>c));
        L_1E7A5E4:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E7A620;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E7A620:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E7A624 Offset: 0x1E7A624
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E7A62C Offset: 0x1E7A62C
    internal int <RecacheShipTurrets>b__7_0(TurretComponent e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E7A648;
        }
        if (MEM64(e + 0x78) == 0) goto L_1E7A648;
        return MEM32(MEM64(e + 0x78) + 0xB0);
        L_1E7A648:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
