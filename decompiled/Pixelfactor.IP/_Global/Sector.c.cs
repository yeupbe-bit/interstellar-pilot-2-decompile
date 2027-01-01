// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1128
// ============================================================================
private sealed class Sector.<>c
{
    // ---- Fields ----
    public static readonly Sector.<>c <>9; // 0x0
    public static Func<Sector, bool> <>9__108_0; // 0x8

    // ---- Methods ----

    // RVA: 0x1F29520 Offset: 0x1F29520
    private static void .cctor()
    {
        if ((*(0x3B0ABFA) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Sector.<>c));
            goto L_1F29550;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Sector.<>c));
        *(0x3B0ABFA) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.Sector.<>c));
        L_1F29550:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F2958C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F2958C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F29590 Offset: 0x1F29590
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F29598 Offset: 0x1F29598
    internal bool <CalculateNearestControlledSector>b__108_0(Sector e)
    {
        if ((*(0x3B0ABFB) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1F295C4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0ABFB) = 1;
        L_1F295C4:
        if (e == 0) goto L_1F295FC;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(e + 0x110);
            goto L_1F295E4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(e + 0x110);
        L_1F295E4:
        return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        L_1F295FC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
