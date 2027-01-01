// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 231
// ============================================================================
private sealed class MissionsScreenItemList.<>c
{
    // ---- Fields ----
    public static readonly MissionsScreenItemList.<>c <>9; // 0x0
    public static Func<Mission, bool> <>9__6_0; // 0x8
    public static Func<Mission, double> <>9__6_1; // 0x10

    // ---- Methods ----

    // RVA: 0x20A3D34 Offset: 0x20A3D34
    private static void .cctor()
    {
        if ((*(0x3B0B910) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.MissionsScreenItemList.<>c));
            goto L_20A3D64;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.MissionsScreenItemList.<>c));
        *(0x3B0B910) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.MissionsScreenItemList.<>c));
        L_20A3D64:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_20A3DA0;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_20A3DA0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20A3DA4 Offset: 0x20A3DA4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20A3DAC Offset: 0x20A3DAC
    internal bool <OnRefreshing>b__6_0(Mission e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_20A3DC0;
        }
        return MEM8(e + 0x54);
        L_20A3DC0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20A3DC4 Offset: 0x20A3DC4
    internal double <OnRefreshing>b__6_1(Mission e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_20A3DDC;
        }
        return this;
        L_20A3DDC:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }
}
