// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 470
// ============================================================================
private sealed class TargetFactionOptions.<>c
{
    // ---- Fields ----
    public static readonly TargetFactionOptions.<>c <>9; // 0x0
    public static Func<Faction, bool> <>9__15_0; // 0x8

    // ---- Methods ----

    // RVA: 0x21A78BC Offset: 0x21A78BC
    private static void .cctor()
    {
        if ((*(0x3B0C2B2) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<>c));
            goto L_21A78EC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<>c));
        *(0x3B0C2B2) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.<>c));
        L_21A78EC:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21A7928;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21A7928:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21A792C Offset: 0x21A792C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21A7934 Offset: 0x21A7934
    internal bool <Awake>b__15_0(Faction e)
    {
        if ((*(0x3B0C2B3) & 1) != 0) {
            x1 = e;
            x19 = e;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_21A7974;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C2B3) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_21A7974:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21A7984;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_21A7984:
        if (*(0x3B067FB) != 0) goto L_21A79A4;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_21A79A4:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_21A79B8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_21A79B8:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_21A7A04;
        }
        t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = t1;
            goto L_21A79EC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = t1;
        L_21A79EC:
        return UnityEngine.Object.op_Inequality(e, x20); // tail call
        L_21A7A04:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
