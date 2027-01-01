// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 360
// ============================================================================
private sealed class ShipComponentsHelper.<>c
{
    // ---- Fields ----
    public static readonly ShipComponentsHelper.<>c <>9; // 0x0
    public static Func<ComponentBay, bool> <>9__0_0; // 0x8
    public static Func<ComponentBay, int> <>9__0_1; // 0x10
    public static Func<ComponentBay, string> <>9__0_2; // 0x18

    // ---- Methods ----

    // RVA: 0x2176354 Offset: 0x2176354
    private static void .cctor()
    {
        if ((*(0x3B0C0E9) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.ShipComponentsHelper.<>c));
            goto L_2176384;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ShipComponentsHelper.<>c));
        *(0x3B0C0E9) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.ShipComponentsHelper.<>c));
        L_2176384:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21763C0;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21763C0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21763C4 Offset: 0x21763C4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21763CC Offset: 0x21763CC
    internal bool <GetUnitVisibleBays>b__0_0(ComponentBay e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21763F0;
        }
        if (MEM64(e + 0x18) == 0) goto L_21763F0;
        return (MEM8(MEM64(e + 0x18) + 0x30) == 0 ? 1 : 0);
        L_21763F0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21763F4 Offset: 0x21763F4
    internal int <GetUnitVisibleBays>b__0_1(ComponentBay e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2176410;
        }
        if (MEM64(e + 0x18) == 0) goto L_2176410;
        return MEM32(MEM64(e + 0x18) + 0x34);
        L_2176410:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2176414 Offset: 0x2176414
    internal string <GetUnitVisibleBays>b__0_2(ComponentBay e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2176424;
        }
        return UnityEngine.Object.get_name(e); // tail call
        L_2176424:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
