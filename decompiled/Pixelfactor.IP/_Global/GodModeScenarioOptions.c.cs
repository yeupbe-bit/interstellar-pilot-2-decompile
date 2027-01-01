// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 448
// ============================================================================
private sealed class GodModeScenarioOptions.<>c
{
    // ---- Fields ----
    public static readonly GodModeScenarioOptions.<>c <>9; // 0x0
    public static UnityAction<bool> <>9__3_0; // 0x8
    public static UnityAction<bool> <>9__3_1; // 0x10
    public static UnityAction<bool> <>9__3_2; // 0x18

    // ---- Methods ----

    // RVA: 0x219E1B4 Offset: 0x219E1B4
    private static void .cctor()
    {
        if ((*(0x3B0C266) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeScenarioOptions.<>c));
            goto L_219E1E4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeScenarioOptions.<>c));
        *(0x3B0C266) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeScenarioOptions.<>c));
        L_219E1E4:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_219E220;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_219E220:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x219E224 Offset: 0x219E224
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x219E22C Offset: 0x219E22C
    internal void <Awake>b__3_0(bool value)
    {
        if ((*(0x3B0C267) & 1) != 0) {
            x1 = value;
            x19 = value;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_219E260;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B0C267) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_219E260:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_219E270;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_219E270:
        if (*(0x3B067FB) != 0) goto L_219E290;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_219E290:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_219E2A4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_219E2A4:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219E2D8;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
            x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
            goto L_219E2D8;
        }
        t1 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
        if (t1 == 0) {
            x0 = t1;
            goto L_219E2D8;
        }
        MEM8(t1 + 0x28) = (value & 1);
        return;
        L_219E2D8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x219E2DC Offset: 0x219E2DC
    internal void <Awake>b__3_1(bool value)
    {
        if ((*(0x3B0C268) & 1) != 0) {
            x1 = value;
            x19 = value;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_219E310;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B0C268) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_219E310:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_219E320;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_219E320:
        if (*(0x3B067FB) != 0) goto L_219E340;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_219E340:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_219E354;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_219E354:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219E388;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
            x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
            goto L_219E388;
        }
        t1 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
        if (t1 == 0) {
            x0 = t1;
            goto L_219E388;
        }
        MEM8(t1 + 0x27) = (value & 1);
        return;
        L_219E388:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x219E38C Offset: 0x219E38C
    internal void <Awake>b__3_2(bool value)
    {
        if ((*(0x3B0C269) & 1) != 0) {
            x1 = value;
            x19 = value;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_219E3C0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B0C269) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_219E3C0:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_219E3D0;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_219E3D0:
        if (*(0x3B067FB) != 0) goto L_219E3F0;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_219E3F0:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_219E404;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_219E404:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219E438;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
            x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
            goto L_219E438;
        }
        t1 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
        if (t1 == 0) {
            x0 = t1;
            goto L_219E438;
        }
        MEM8(t1 + 0x24) = (value & 1);
        return;
        L_219E438:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
