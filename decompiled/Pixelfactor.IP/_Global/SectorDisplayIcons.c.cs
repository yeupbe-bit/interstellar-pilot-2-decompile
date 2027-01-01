// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 247
// ============================================================================
private sealed class SectorDisplayIcons.<>c
{
    // ---- Fields ----
    public static readonly SectorDisplayIcons.<>c <>9; // 0x0
    public static Func<Unit, bool> <>9__15_0; // 0x8

    // ---- Methods ----

    // RVA: 0x20A9DB0 Offset: 0x20A9DB0
    private static void .cctor()
    {
        if ((*(0x3B0B94E) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.SectorDisplayIcons.<>c));
            goto L_20A9DE0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.SectorDisplayIcons.<>c));
        *(0x3B0B94E) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.SectorDisplayIcons.<>c));
        L_20A9DE0:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_20A9E1C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_20A9E1C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20A9E20 Offset: 0x20A9E20
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20A9E28 Offset: 0x20A9E28
    internal bool <RefreshPlanetImage>b__15_0(Unit e)
    {
        if ((*(0x3B0B94F) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_20A9E54;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B94F) = 1;
        L_20A9E54:
        if (e == 0) goto L_20A9E94;
        if (MEM64(e + 0xE0) == 0) goto L_20A9E94;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(MEM64(e + 0xE0) + 0xF0);
            goto L_20A9E7C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(MEM64(e + 0xE0) + 0xF0);
        L_20A9E7C:
        return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        L_20A9E94:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
