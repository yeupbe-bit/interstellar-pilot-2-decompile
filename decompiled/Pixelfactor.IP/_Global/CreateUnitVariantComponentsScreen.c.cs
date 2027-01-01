// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 789
// ============================================================================
private sealed class CreateUnitVariantComponentsScreen.<>c
{
    // ---- Fields ----
    public static readonly CreateUnitVariantComponentsScreen.<>c <>9; // 0x0
    public static Func<ComponentBay, bool> <>9__38_0; // 0x8
    public static Func<ComponentBay, int> <>9__38_1; // 0x10
    public static Func<ComponentBay, string> <>9__38_2; // 0x18

    // ---- Methods ----

    // RVA: 0x1E90028 Offset: 0x1E90028
    private static void .cctor()
    {
        if ((*(0x3B0A5F1) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.<>c));
            goto L_1E90058;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.<>c));
        *(0x3B0A5F1) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.<>c));
        L_1E90058:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1E90094;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1E90094:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E90098 Offset: 0x1E90098
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E900A0 Offset: 0x1E900A0
    internal bool <GetSelectableBays>b__38_0(ComponentBay e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E900C4;
        }
        if (MEM64(e + 0x18) == 0) goto L_1E900C4;
        return (MEM8(MEM64(e + 0x18) + 0x30) == 0 ? 1 : 0);
        L_1E900C4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E900C8 Offset: 0x1E900C8
    internal int <GetSelectableBays>b__38_1(ComponentBay e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E900E4;
        }
        if (MEM64(e + 0x18) == 0) goto L_1E900E4;
        return MEM32(MEM64(e + 0x18) + 0x34);
        L_1E900E4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E900E8 Offset: 0x1E900E8
    internal string <GetSelectableBays>b__38_2(ComponentBay e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E900F8;
        }
        return UnityEngine.Object.get_name(e); // tail call
        L_1E900F8:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
