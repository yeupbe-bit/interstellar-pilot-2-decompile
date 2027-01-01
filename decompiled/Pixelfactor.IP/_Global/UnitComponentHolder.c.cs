// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1205
// ============================================================================
private sealed class UnitComponentHolder.<>c
{
    // ---- Fields ----
    public static readonly UnitComponentHolder.<>c <>9; // 0x0
    public static Func<ComponentBay, int> <>9__247_0; // 0x8
    public static Func<IGrouping<int, ComponentBay>, bool> <>9__247_1; // 0x10
    public static Func<IGrouping<int, ComponentBay>, int> <>9__247_2; // 0x18

    // ---- Methods ----

    // RVA: 0x1F5AB40 Offset: 0x1F5AB40
    private static void .cctor()
    {
        if ((*(0x3B0ADF9) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponentHolder.<>c));
            goto L_1F5AB70;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponentHolder.<>c));
        *(0x3B0ADF9) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponentHolder.<>c));
        L_1F5AB70:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F5ABAC;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F5ABAC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F5ABB0 Offset: 0x1F5ABB0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F5ABB8 Offset: 0x1F5ABB8
    internal int <ValidateDuplicateComponentBays>b__247_0(ComponentBay e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F5ABCC;
        }
        return MEM32(e + 0x2C);
        L_1F5ABCC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F5ABD0 Offset: 0x1F5ABD0
    internal bool <ValidateDuplicateComponentBays>b__247_1(IGrouping<int, ComponentBay> e)
    {
        if ((*(0x3B0ADFA) & 1) != 0) {
            x19 = e;
            x21 = &slot(methodof(System.Linq.Enumerable.Count<ComponentBay>()));
            goto L_1F5AC04;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ComponentBay>()));
        *(0x3B0ADFA) = 1;
        x21 = &slot(methodof(System.Linq.Enumerable.Count<ComponentBay>()));
        L_1F5AC04:
        t1 = System.Linq.Enumerable.Count<object>(e);
        return (t1 > 1 ? 1 : 0);
    }

    // RVA: 0x1F5AC24 Offset: 0x1F5AC24
    internal int <ValidateDuplicateComponentBays>b__247_2(IGrouping<int, ComponentBay> e)
    {
        if ((*(0x3B0ADFB) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1F5AC50;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Linq.IGrouping<int, ComponentBay>));
        *(0x3B0ADFB) = 1;
        L_1F5AC50:
        if (e == 0) goto L_1F5ACBC;
        if (MEM16(MEM64(e) + 0x12A) == 0) {
            x1 = typeof(System.Linq.IGrouping<int, ComponentBay>);
            goto L_1F5AC8C;
        }
        x1 = typeof(System.Linq.IGrouping<int, ComponentBay>);
        x10 = (MEM64(MEM64(e) + 0xB0) + 8);
        x8 = MEM64(e);
        x9 = MEM16(MEM64(e) + 0x12A);
        L_1F5AC74:
        if (MEM64(x10 - 0x8) == x1) goto L_1F5AC9C;
        if (MEM64(x10 - 0x8) != x1) {
            x10 = (x10 + 0x10);
            x9 = (x9 - 1);
            goto L_1F5AC74;
        }
        L_1F5AC8C:
        il2cpp_helper_0xB00148(e);
        goto L_1F5ACA8;
        L_1F5AC9C:
        x0 = ((x8 + MEM64(x10)) + 0x138);
        L_1F5ACA8:
        goto MEM64(x0); // indirect jump / switch
        L_1F5ACBC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
