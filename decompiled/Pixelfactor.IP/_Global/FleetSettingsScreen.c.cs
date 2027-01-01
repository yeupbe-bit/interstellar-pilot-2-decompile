// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 731
// ============================================================================
private sealed class FleetSettingsScreen.<>c
{
    // ---- Fields ----
    public static readonly FleetSettingsScreen.<>c <>9; // 0x0
    public static Func<Fleet, string> <>9__19_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1E7DED4 Offset: 0x1E7DED4
    private static void .cctor()
    {
        if ((*(0x3B0A50D) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.<>c));
            goto L_1E7DF04;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.<>c));
        *(0x3B0A50D) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetSettings.FleetSettingsScreen.<>c));
        L_1E7DF04:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E7DF40;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E7DF40:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E7DF44 Offset: 0x1E7DF44
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E7DF4C Offset: 0x1E7DF4C
    internal string <GetFleetNameText>b__19_0(Fleet e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E7DF60;
        }
        return Pixelfactor.IP.Engine.Fleet.GetFriendlyName(e, 1); // tail call
        L_1E7DF60:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
