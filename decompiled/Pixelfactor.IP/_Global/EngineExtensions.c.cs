// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1276
// ============================================================================
private sealed class EngineExtensions.<>c
{
    // ---- Fields ----
    public static readonly EngineExtensions.<>c <>9; // 0x0
    public static Func<Sector, bool> <>9__7_0; // 0x8
    public static Func<Sector, bool> <>9__8_0; // 0x10
    public static Func<Sector, bool> <>9__9_0; // 0x18

    // ---- Methods ----

    // RVA: 0x1F720DC Offset: 0x1F720DC
    private static void .cctor()
    {
        if ((*(0x3B0AF07) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c));
            goto L_1F7210C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c));
        *(0x3B0AF07) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c));
        L_1F7210C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F72148;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1F72148:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F7214C Offset: 0x1F7214C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F72154 Offset: 0x1F72154
    internal bool <GetNearestBountyBoardToPlayer>b__7_0(Sector e)
    {
        if ((*(0x3B0AF08) & 1) != 0) {
            x19 = e;
            goto L_1F72180;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0AF08) = 1;
        L_1F72180:
        t1 = Pixelfactor.IP.Engine.SectorExtensions.IsDiscoveredByLocalFaction(e);
        if ((t1 & 1) == 0) goto L_1F721F8;
        if (e == 0) {
            x0 = t1;
            goto L_1F72208;
        }
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = MEM64(e + 0x110);
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_1F721B0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = MEM64(e + 0x110);
        x21 = &slot(typeof(UnityEngine.Object));
        L_1F721B0:
        t2 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t2 & 1) == 0) goto L_1F721F8;
        if (MEM64(e + 0x110) == 0) {
            x0 = t2;
            goto L_1F72208;
        }
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x19 = MEM64(MEM64(e + 0x110) + 0x108);
            goto L_1F721E0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x19 = MEM64(MEM64(e + 0x110) + 0x108);
        L_1F721E0:
        return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        L_1F721F8:
        return 0;
        L_1F72208:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F7220C Offset: 0x1F7220C
    internal bool <GetNearestBountyBoardToPlayerSector>b__8_0(Sector e)
    {
        if ((*(0x3B0AF09) & 1) != 0) {
            x19 = e;
            goto L_1F72238;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0AF09) = 1;
        L_1F72238:
        t1 = Pixelfactor.IP.Engine.SectorExtensions.IsDiscoveredByLocalFaction(e);
        if ((t1 & 1) == 0) goto L_1F722B0;
        if (e == 0) {
            x0 = t1;
            goto L_1F722C0;
        }
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = MEM64(e + 0x110);
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_1F72268;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = MEM64(e + 0x110);
        x21 = &slot(typeof(UnityEngine.Object));
        L_1F72268:
        t2 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t2 & 1) == 0) goto L_1F722B0;
        if (MEM64(e + 0x110) == 0) {
            x0 = t2;
            goto L_1F722C0;
        }
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x19 = MEM64(MEM64(e + 0x110) + 0x108);
            goto L_1F72298;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x19 = MEM64(MEM64(e + 0x110) + 0x108);
        L_1F72298:
        return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        L_1F722B0:
        return 0;
        L_1F722C0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F722C4 Offset: 0x1F722C4
    internal bool <GetNearestBountyBoardToSector>b__9_0(Sector e)
    {
        if ((*(0x3B0AF0A) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1F722F0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0AF0A) = 1;
        L_1F722F0:
        if (e == 0) goto L_1F72368;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = MEM64(e + 0x110);
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_1F72310;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = MEM64(e + 0x110);
        x21 = &slot(typeof(UnityEngine.Object));
        L_1F72310:
        t1 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t1 & 1) == 0) goto L_1F72358;
        if (MEM64(e + 0x110) == 0) {
            x0 = t1;
            goto L_1F72368;
        }
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x19 = MEM64(MEM64(e + 0x110) + 0x108);
            goto L_1F72340;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x19 = MEM64(MEM64(e + 0x110) + 0x108);
        L_1F72340:
        return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        L_1F72358:
        return 0;
        L_1F72368:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
