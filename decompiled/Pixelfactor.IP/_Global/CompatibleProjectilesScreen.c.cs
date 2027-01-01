// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 319
// ============================================================================
private sealed class CompatibleProjectilesScreen.<>c
{
    // ---- Fields ----
    public static readonly CompatibleProjectilesScreen.<>c <>9; // 0x0
    public static Func<ProjectileClass, int> <>9__6_0; // 0x8

    // ---- Methods ----

    // RVA: 0x2157E48 Offset: 0x2157E48
    private static void .cctor()
    {
        if ((*(0x3B0BFCD) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.CompatibleProjectilesScreen.<>c));
            goto L_2157E78;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CompatibleProjectilesScreen.<>c));
        *(0x3B0BFCD) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.CompatibleProjectilesScreen.<>c));
        L_2157E78:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2157EB4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2157EB4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2157EB8 Offset: 0x2157EB8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2157EC0 Offset: 0x2157EC0
    internal int <PopulateCompatibleProjectiles>b__6_0(ProjectileClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2157EDC;
        }
        if (MEM64(e + 0x38) == 0) goto L_2157EDC;
        return MEM32(MEM64(e + 0x38) + 0x28);
        L_2157EDC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
