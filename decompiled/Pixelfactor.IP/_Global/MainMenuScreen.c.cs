// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 169
// ============================================================================
private sealed class MainMenuScreen.<>c
{
    // ---- Fields ----
    public static readonly MainMenuScreen.<>c <>9; // 0x0
    public static UnityAction <>9__11_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1F8B8BC Offset: 0x1F8B8BC
    private static void .cctor()
    {
        if ((*(0x3B0B003) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.MainMenuScreen.<>c));
            goto L_1F8B8EC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.MainMenuScreen.<>c));
        *(0x3B0B003) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.MainMenuScreen.<>c));
        L_1F8B8EC:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F8B928;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F8B928:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F8B92C Offset: 0x1F8B92C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F8B934 Offset: 0x1F8B934
    internal void <awake>b__11_0()
    {
        UnityEngine.Application.Quit(); // tail call
        return;
    }
}
