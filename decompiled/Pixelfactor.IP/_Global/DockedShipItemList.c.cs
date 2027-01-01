// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 111
// ============================================================================
private sealed class DockedShipItemList.<>c
{
    // ---- Fields ----
    public static readonly DockedShipItemList.<>c <>9; // 0x0
    public static Func<UnitComponentHolder, bool> <>9__2_0; // 0x8
    public static Func<UnitComponentHolder, bool> <>9__2_1; // 0x10
    public static Func<UnitComponentHolder, string> <>9__2_2; // 0x18

    // ---- Methods ----

    // RVA: 0x1E685DC Offset: 0x1E685DC
    private static void .cctor()
    {
        if ((*(0x3B0A417) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.DockedShipItemList.<>c));
            goto L_1E6860C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.DockedShipItemList.<>c));
        *(0x3B0A417) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.DockedShipItemList.<>c));
        L_1E6860C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E68648;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E68648:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E6864C Offset: 0x1E6864C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E68654 Offset: 0x1E68654
    internal bool <OnRefreshing>b__2_0(UnitComponentHolder e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E6867C;
        }
        if (MEM64(e + 0x188) == 0) {
            x0 = MEM64(e + 0x188);
            goto L_1E6867C;
        }
        t1 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(MEM64(e + 0x188));
        return ((-t1) & 1);
        L_1E6867C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E68680 Offset: 0x1E68680
    internal bool <OnRefreshing>b__2_1(UnitComponentHolder e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E686A8;
        }
        if (MEM64(e + 0x188) == 0) {
            x0 = MEM64(e + 0x188);
            goto L_1E686A8;
        }
        t1 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(MEM64(e + 0x188));
        return ((-t1) & 1);
        L_1E686A8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E686AC Offset: 0x1E686AC
    internal string <OnRefreshing>b__2_2(UnitComponentHolder e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E686C0;
        }
        return MEM64(e + 0x168);
        L_1E686C0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
