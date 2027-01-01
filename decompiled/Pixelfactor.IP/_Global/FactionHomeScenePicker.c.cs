// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1969
// ============================================================================
private sealed class FactionHomeScenePicker.<>c
{
    // ---- Fields ----
    public static readonly FactionHomeScenePicker.<>c <>9; // 0x0
    public static Func<FactionHomeScenePicker.HomeSectorScore, float> <>9__1_0; // 0x8
    public static Func<Faction, bool> <>9__5_0; // 0x10

    // ---- Methods ----

    // RVA: 0x20F2598 Offset: 0x20F2598
    private static void .cctor()
    {
        if ((*(0x3B0BBDF) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c));
            goto L_20F25C8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c));
        *(0x3B0BBDF) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c));
        L_20F25C8:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_20F2604;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_20F2604:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20F2608 Offset: 0x20F2608
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20F2610 Offset: 0x20F2610
    internal float <PickFromOwnedUnits>b__1_0(FactionHomeScenePicker.HomeSectorScore e)
    {
        return this;
    }

    // RVA: 0x20F2618 Offset: 0x20F2618
    internal bool <GetHomeSectorScore>b__5_0(Faction otherFaction)
    {
        if (otherFaction == 0) {
            x0 = this;
            x1 = otherFaction;
            goto L_20F2660;
        }
        t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(otherFaction);
        if ((t1 & 1) == 0) {
            x19 = otherFaction;
            goto L_20F263C;
        }
        x0 = 0;
        goto L_20F2658;
        L_20F263C:
        t2 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(otherFaction);
        x0 = (t2 > 0xf ? 1 : 0);
        L_20F2658:
        return x0;
        L_20F2660:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
