// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 579
// ============================================================================
private sealed class PatrolOrderCreatorScreen.<>c
{
    // ---- Fields ----
    public static readonly PatrolOrderCreatorScreen.<>c <>9; // 0x0
    public static Func<SectorMapSelectionItem, bool> <>9__8_0; // 0x8
    public static Func<SectorTarget, Sector> <>9__24_3; // 0x10

    // ---- Methods ----

    // RVA: 0x21D4448 Offset: 0x21D4448
    private static void .cctor()
    {
        if ((*(0x3B0C47C) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c));
            goto L_21D4478;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c));
        *(0x3B0C47C) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c));
        L_21D4478:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21D44B4;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21D44B4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21D44B8 Offset: 0x21D44B8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21D44C0 Offset: 0x21D44C0
    internal bool <awake>b__8_0(SectorMapSelectionItem item)
    {
        if ((*(0x3B0C47D) & 1) != 0) {
            x1 = item;
            x19 = item;
            x20 = &slot(typeof(UnityEngine.Object));
            goto L_21D44F4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C47D) = 1;
        x20 = &slot(typeof(UnityEngine.Object));
        L_21D44F4:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x19 = MEM64(item);
            goto L_21D4508;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x19 = MEM64(item);
        L_21D4508:
        return UnityEngine.Object.op_Equality(x19, 0); // tail call
    }

    // RVA: 0x21D4520 Offset: 0x21D4520
    internal Sector <UniverseMapButtonClick>b__24_3(SectorTarget e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21D4534;
        }
        return MEM64(e + 0x30);
        L_21D4534:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
