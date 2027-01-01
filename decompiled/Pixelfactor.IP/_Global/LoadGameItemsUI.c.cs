// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 160
// ============================================================================
private sealed class LoadGameItemsUI.<>c
{
    // ---- Fields ----
    public static readonly LoadGameItemsUI.<>c <>9; // 0x0
    public static Func<EngineSaveGameHeader, DateTime> <>9__1_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1F86A14 Offset: 0x1F86A14
    private static void .cctor()
    {
        if ((*(0x3B0AFD8) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.LoadGameItemsUI.<>c));
            goto L_1F86A44;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.LoadGameItemsUI.<>c));
        *(0x3B0AFD8) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.LoadGameItemsUI.<>c));
        L_1F86A44:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F86A80;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F86A80:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F86A84 Offset: 0x1F86A84
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F86A8C Offset: 0x1F86A8C
    internal DateTime <OnRefreshing>b__1_0(EngineSaveGameHeader e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F86AA0;
        }
        return MEM64(e + 0x70);
        L_1F86AA0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
