// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1219
// ============================================================================
private sealed class UnitHangar.<>c
{
    // ---- Fields ----
    public static readonly UnitHangar.<>c <>9; // 0x0
    public static Func<UnitHangarBay, int> <>9__21_0; // 0x8
    public static Func<IGrouping<int, UnitHangarBay>, bool> <>9__21_1; // 0x10
    public static Func<IGrouping<int, UnitHangarBay>, IGrouping<int, UnitHangarBay>> <>9__21_2; // 0x18
    public static Func<IGrouping<int, UnitHangarBay>, string> <>9__21_3; // 0x20

    // ---- Methods ----

    // RVA: 0x1F63020 Offset: 0x1F63020
    private static void .cctor()
    {
        if ((*(0x3B0AE6D) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitHangar.<>c));
            goto L_1F63050;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitHangar.<>c));
        *(0x3B0AE6D) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitHangar.<>c));
        L_1F63050:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F6308C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F6308C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F63090 Offset: 0x1F63090
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F63098 Offset: 0x1F63098
    internal int <OutputDuplicateBayIds>b__21_0(UnitHangarBay e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F630AC;
        }
        return MEM32(e + 0x18);
        L_1F630AC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F630B0 Offset: 0x1F630B0
    internal bool <OutputDuplicateBayIds>b__21_1(IGrouping<int, UnitHangarBay> e)
    {
        if ((*(0x3B0AE6E) & 1) != 0) {
            x19 = e;
            x21 = &slot(methodof(System.Linq.Enumerable.Count<UnitHangarBay>()));
            goto L_1F630E4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<UnitHangarBay>()));
        *(0x3B0AE6E) = 1;
        x21 = &slot(methodof(System.Linq.Enumerable.Count<UnitHangarBay>()));
        L_1F630E4:
        t1 = System.Linq.Enumerable.Count<object>(e);
        return (t1 > 1 ? 1 : 0);
    }

    // RVA: 0x1F63104 Offset: 0x1F63104
    internal IGrouping<int, UnitHangarBay> <OutputDuplicateBayIds>b__21_2(IGrouping<int, UnitHangarBay> e)
    {
        return e;
    }

    // RVA: 0x1F6310C Offset: 0x1F6310C
    internal string <OutputDuplicateBayIds>b__21_3(IGrouping<int, UnitHangarBay> e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F63128;
        }
        goto MEM64(MEM64(e) + 0x168); // indirect jump / switch
        L_1F63128:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
