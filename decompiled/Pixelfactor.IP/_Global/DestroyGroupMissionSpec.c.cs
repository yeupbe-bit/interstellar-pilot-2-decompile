// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1755
// ============================================================================
private sealed class DestroyGroupMissionSpec.<>c
{
    // ---- Fields ----
    public static readonly DestroyGroupMissionSpec.<>c <>9; // 0x0
    public static Func<FleetSpawnShipParams, UnitClass> <>9__5_0; // 0x8

    // ---- Methods ----

    // RVA: 0x2072BE4 Offset: 0x2072BE4
    private static void .cctor()
    {
        if ((*(0x3B0B6F6) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec.<>c));
            goto L_2072C14;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec.<>c));
        *(0x3B0B6F6) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec.<>c));
        L_2072C14:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2072C50;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2072C50:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2072C54 Offset: 0x2072C54
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2072C5C Offset: 0x2072C5C
    internal UnitClass <CalculateBrief>b__5_0(FleetSpawnShipParams e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2072C70;
        }
        return MEM64(e + 0x20);
        L_2072C70:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
