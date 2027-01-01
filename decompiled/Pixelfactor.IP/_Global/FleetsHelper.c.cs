// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 738
// ============================================================================
private sealed class FleetsHelper.<>c
{
    // ---- Fields ----
    public static readonly FleetsHelper.<>c <>9; // 0x0
    public static Func<Fleet, int> <>9__1_1; // 0x8
    public static Func<Fleet, string> <>9__1_2; // 0x10

    // ---- Methods ----

    // RVA: 0x1E7F6D4 Offset: 0x1E7F6D4
    private static void .cctor()
    {
        if ((*(0x3B0A51F) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c));
            goto L_1E7F704;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c));
        *(0x3B0A51F) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c));
        L_1E7F704:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E7F740;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E7F740:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E7F744 Offset: 0x1E7F744
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E7F74C Offset: 0x1E7F74C
    internal int <GetOrderedPlayerFleets>b__1_1(Fleet e)
    {
        if ((*(0x3B0A520) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1E7F778;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
        *(0x3B0A520) = 1;
        L_1E7F778:
        if (e == 0) goto L_1E7F794;
        if (MEM64(e + 0x128) == 0) goto L_1E7F794;
        return MEM32(MEM64(e + 0x128) + 0x18);
        L_1E7F794:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E7F798 Offset: 0x1E7F798
    internal string <GetOrderedPlayerFleets>b__1_2(Fleet e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E7F7AC;
        }
        return MEM64(e + 0x88);
        L_1E7F7AC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
