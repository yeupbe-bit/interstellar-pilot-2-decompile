// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1051
// ============================================================================
private sealed class FleetUtils.<>c
{
    // ---- Fields ----
    public static readonly FleetUtils.<>c <>9; // 0x0
    public static Func<UnitComponentHolder, int> <>9__1_1; // 0x8

    // ---- Methods ----

    // RVA: 0x1F068D8 Offset: 0x1F068D8
    private static void .cctor()
    {
        if ((*(0x3B0AAC3) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.<>c));
            goto L_1F06908;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.<>c));
        *(0x3B0AAC3) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Assets.Scripts.Engine.Core.FleetUtils.<>c));
        L_1F06908:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F06944;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F06944:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F06948 Offset: 0x1F06948
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F06950 Offset: 0x1F06950
    internal int <SplitFleet>b__1_1(UnitComponentHolder e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F06974;
        }
        t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_UnitClass(e);
        if (t1 == 0) {
            x0 = t1;
            goto L_1F06974;
        }
        return MEM32(t1 + 0xC0);
        L_1F06974:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
