// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 291
// ============================================================================
private sealed class TurretGridUI.<>c
{
    // ---- Fields ----
    public static readonly TurretGridUI.<>c <>9; // 0x0
    public static Func<TurretComponent, int> <>9__16_1; // 0x8

    // ---- Methods ----

    // RVA: 0x20B6314 Offset: 0x20B6314
    private static void .cctor()
    {
        if ((*(0x3B0B9CE) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.TurretGridUI.<>c));
            goto L_20B6344;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.TurretGridUI.<>c));
        *(0x3B0B9CE) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.TurretGridUI.<>c));
        L_20B6344:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_20B6380;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_20B6380:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20B6384 Offset: 0x20B6384
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20B638C Offset: 0x20B638C
    internal int <OnRefreshing>b__16_1(TurretComponent e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_20B63A8;
        }
        if (MEM64(e + 0x78) == 0) goto L_20B63A8;
        return MEM32(MEM64(e + 0x78) + 0xB0);
        L_20B63A8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
