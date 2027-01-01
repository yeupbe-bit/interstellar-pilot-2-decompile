// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1987
// ============================================================================
private sealed class FactionNames.<>c
{
    // ---- Fields ----
    public static readonly FactionNames.<>c <>9; // 0x0
    public static Func<FactionNames.FactionName, bool> <>9__13_0; // 0x8

    // ---- Methods ----

    // RVA: 0x20FD644 Offset: 0x20FD644
    private static void .cctor()
    {
        if ((*(0x3B0BC4F) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionNames.<>c));
            goto L_20FD674;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionNames.<>c));
        *(0x3B0BC4F) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionNames.<>c));
        L_20FD674:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_20FD6B0;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_20FD6B0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20FD6B4 Offset: 0x20FD6B4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20FD6BC Offset: 0x20FD6BC
    internal bool <Init>b__13_0(FactionNames.FactionName e)
    {
        return (MEM8(e + 0x14) & 1);
    }
}
