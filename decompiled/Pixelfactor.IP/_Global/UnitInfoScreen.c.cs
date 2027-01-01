// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 401
// ============================================================================
private sealed class UnitInfoScreen.<>c
{
    // ---- Fields ----
    public static readonly UnitInfoScreen.<>c <>9; // 0x0
    public static Func<ComponentBay, bool> <>9__36_0; // 0x8
    public static Func<ComponentBay, int> <>9__36_1; // 0x10
    public static Func<ComponentBay, string> <>9__36_2; // 0x18
    public static Func<UnitHangarBay, ShipHullType> <>9__37_0; // 0x20

    // ---- Methods ----

    // RVA: 0x21895B0 Offset: 0x21895B0
    private static void .cctor()
    {
        if ((*(0x3B0C1AA) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.<>c));
            goto L_21895E0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.<>c));
        *(0x3B0C1AA) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.<>c));
        L_21895E0:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_218961C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_218961C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2189620 Offset: 0x2189620
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2189628 Offset: 0x2189628
    internal bool <RefreshComponentBaysList>b__36_0(ComponentBay e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2189644;
        }
        if (MEM64(e + 0x18) == 0) goto L_2189644;
        return MEM8(MEM64(e + 0x18) + 0x38);
        L_2189644:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2189648 Offset: 0x2189648
    internal int <RefreshComponentBaysList>b__36_1(ComponentBay e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2189664;
        }
        if (MEM64(e + 0x18) == 0) goto L_2189664;
        return MEM32(MEM64(e + 0x18) + 0x34);
        L_2189664:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2189668 Offset: 0x2189668
    internal string <RefreshComponentBaysList>b__36_2(ComponentBay e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2189678;
        }
        return UnityEngine.Object.get_name(e); // tail call
        L_2189678:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2189680 Offset: 0x2189680
    internal ShipHullType <RefreshHangarBayList>b__37_0(UnitHangarBay e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2189694;
        }
        return MEM32(e + 0x1C);
        L_2189694:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
