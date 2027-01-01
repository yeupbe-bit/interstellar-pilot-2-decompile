// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 377
// ============================================================================
private sealed class UniverseMapItemUI.<>c
{
    // ---- Fields ----
    public static readonly UniverseMapItemUI.<>c <>9; // 0x0
    public static Func<Unit, bool> <>9__50_0; // 0x8

    // ---- Methods ----

    // RVA: 0x217E284 Offset: 0x217E284
    private static void .cctor()
    {
        if ((*(0x3B0C12D) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.<>c));
            goto L_217E2B4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.<>c));
        *(0x3B0C12D) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.<>c));
        L_217E2B4:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_217E2F0;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_217E2F0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x217E2F4 Offset: 0x217E2F4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x217E2FC Offset: 0x217E2FC
    internal bool <RefreshPlanetImage>b__50_0(Unit e)
    {
        if ((*(0x3B0C12E) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_217E328;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C12E) = 1;
        L_217E328:
        if (e == 0) goto L_217E368;
        if (MEM64(e + 0xE0) == 0) goto L_217E368;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(MEM64(e + 0xE0) + 0xF0);
            goto L_217E350;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(MEM64(e + 0xE0) + 0xF0);
        L_217E350:
        return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        L_217E368:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
