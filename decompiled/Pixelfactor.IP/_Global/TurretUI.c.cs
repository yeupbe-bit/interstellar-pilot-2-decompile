// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 293
// ============================================================================
private sealed class TurretUI.<>c
{
    // ---- Fields ----
    public static readonly TurretUI.<>c <>9; // 0x0
    public static Func<ActiveTurret, TurretGroups> <>9__19_0; // 0x8
    public static Func<ActiveTurret, string> <>9__19_1; // 0x10

    // ---- Methods ----

    // RVA: 0x20B79F8 Offset: 0x20B79F8
    private static void .cctor()
    {
        if ((*(0x3B0B9DC) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.TurretUI.<>c));
            goto L_20B7A28;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.TurretUI.<>c));
        *(0x3B0B9DC) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.TurretUI.<>c));
        L_20B7A28:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_20B7A64;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_20B7A64:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20B7A68 Offset: 0x20B7A68
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20B7A70 Offset: 0x20B7A70
    internal TurretGroups <ToggleTurret>b__19_0(ActiveTurret e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_20B7A94;
        }
        t1 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(e);
        if (t1 == 0) {
            x0 = t1;
            goto L_20B7A94;
        }
        return MEM32(t1 + 0xB0);
        L_20B7A94:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20B7A98 Offset: 0x20B7A98
    internal string <ToggleTurret>b__19_1(ActiveTurret e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_20B7AC0;
        }
        t1 = Pixelfactor.IP.Engine.ActiveTurret.get_TurretClass(e);
        if (t1 == 0) {
            x0 = t1;
            goto L_20B7AC0;
        }
        goto MEM64(MEM64(t1) + 0x178); // indirect jump / switch
        L_20B7AC0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
