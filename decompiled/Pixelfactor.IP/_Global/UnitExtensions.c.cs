// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1215
// ============================================================================
private sealed class UnitExtensions.<>c
{
    // ---- Fields ----
    public static readonly UnitExtensions.<>c <>9; // 0x0
    public static Func<ComponentBay, bool> <>9__91_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1F60E68 Offset: 0x1F60E68
    private static void .cctor()
    {
        if ((*(0x3B0AE56) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions.<>c));
            goto L_1F60E98;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions.<>c));
        *(0x3B0AE56) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions.<>c));
        L_1F60E98:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F60ED4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F60ED4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F60ED8 Offset: 0x1F60ED8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F60EE0 Offset: 0x1F60EE0
    internal bool <GetPowerGeneratorBay>b__91_0(ComponentBay e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F60F04;
        }
        if (MEM64(e + 0x18) == 0) goto L_1F60F04;
        return (MEM32(MEM64(e + 0x18) + 0x20) == 7 ? 1 : 0);
        L_1F60F04:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
