// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1533
// ============================================================================
private sealed class FudgeSectorLightDirectionSeeder.<>c
{
    // ---- Fields ----
    public static readonly FudgeSectorLightDirectionSeeder.<>c <>9; // 0x0
    public static Func<Unit, bool> <>9__0_0; // 0x8

    // ---- Methods ----

    // RVA: 0x200A7E4 Offset: 0x200A7E4
    private static void .cctor()
    {
        if ((*(0x3B0B442) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Misc.FudgeSectorLightDirectionSeeder.<>c));
            goto L_200A814;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Misc.FudgeSectorLightDirectionSeeder.<>c));
        *(0x3B0B442) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Misc.FudgeSectorLightDirectionSeeder.<>c));
        L_200A814:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_200A850;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_200A850:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x200A854 Offset: 0x200A854
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x200A85C Offset: 0x200A85C
    internal bool <SeedLayer>b__0_0(Unit e)
    {
        if ((*(0x3B0B443) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_200A894;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Moon>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B443) = 1;
        L_200A894:
        if (e == 0) goto L_200A8E4;
        t1 = UnityEngine.Component.GetComponent<object>(e);
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = t1;
            goto L_200A8CC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = t1;
        L_200A8CC:
        return UnityEngine.Object.op_Equality(x19, 0); // tail call
        L_200A8E4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
