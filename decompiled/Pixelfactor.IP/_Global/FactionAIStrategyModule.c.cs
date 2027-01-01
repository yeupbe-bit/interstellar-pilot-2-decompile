// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1953
// ============================================================================
private sealed class FactionAIStrategyModule.<>c
{
    // ---- Fields ----
    public static readonly FactionAIStrategyModule.<>c <>9; // 0x0
    public static Func<KeyValuePair<FactionStrategy, float>, float> <>9__2_1; // 0x8
    public static Func<KeyValuePair<FactionStrategy, float>, FactionStrategy> <>9__2_2; // 0x10

    // ---- Methods ----

    // RVA: 0x20EE1DC Offset: 0x20EE1DC
    private static void .cctor()
    {
        if ((*(0x3B0BBBC) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c));
            goto L_20EE20C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c));
        *(0x3B0BBBC) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c));
        L_20EE20C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_20EE248;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_20EE248:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20EE24C Offset: 0x20EE24C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20EE254 Offset: 0x20EE254
    internal float <GetBestStrategyForFleet>b__2_1(KeyValuePair<FactionStrategy, float> e)
    {
        if ((*(0x3B0BBBD) & 1) != 0) {
            f8 = (e >> 32);
            x0 = this;
            goto L_20EE284;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<FactionStrategy, float>.get_Value()));
        *(0x3B0BBBD) = 1;
        f8 = (e >> 32);
        L_20EE284:
        return x0;
    }

    // RVA: 0x20EE294 Offset: 0x20EE294
    internal FactionStrategy <GetBestStrategyForFleet>b__2_2(KeyValuePair<FactionStrategy, float> e)
    {
        if ((*(0x3B0BBBE) & 1) != 0) {
            x19 = e;
            goto L_20EE2C0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<FactionStrategy, float>.get_Key()));
        *(0x3B0BBBE) = 1;
        L_20EE2C0:
        return e;
    }
}
