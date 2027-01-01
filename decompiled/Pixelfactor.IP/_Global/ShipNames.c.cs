// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1253
// ============================================================================
private sealed class ShipNames.<>c
{
    // ---- Fields ----
    public static readonly ShipNames.<>c <>9; // 0x0
    public static Func<ShipName, bool> <>9__5_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1F6BC58 Offset: 0x1F6BC58
    private static void .cctor()
    {
        if ((*(0x3B0AEC1) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.ShipNames.<>c));
            goto L_1F6BC88;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ShipNames.<>c));
        *(0x3B0AEC1) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.ShipNames.<>c));
        L_1F6BC88:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F6BCC4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F6BCC4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F6BCC8 Offset: 0x1F6BCC8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F6BCD0 Offset: 0x1F6BCD0
    internal bool <Load>b__5_0(ShipName e)
    {
        return (MEM8(e + 0x10) & 1);
    }
}
