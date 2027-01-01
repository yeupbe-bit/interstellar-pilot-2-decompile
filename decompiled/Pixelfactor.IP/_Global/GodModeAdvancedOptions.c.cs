// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 438
// ============================================================================
private sealed class GodModeAdvancedOptions.<>c
{
    // ---- Fields ----
    public static readonly GodModeAdvancedOptions.<>c <>9; // 0x0
    public static UnityAction<bool> <>9__9_0; // 0x8
    public static UnityAction<bool> <>9__9_1; // 0x10
    public static UnityAction<bool> <>9__9_2; // 0x18
    public static UnityAction<bool> <>9__9_3; // 0x20
    public static UnityAction<bool> <>9__9_4; // 0x28
    public static UnityAction<bool> <>9__9_5; // 0x30
    public static UnityAction<bool> <>9__9_6; // 0x38
    public static UnityAction<bool> <>9__9_7; // 0x40
    public static UnityAction<bool> <>9__9_8; // 0x48

    // ---- Methods ----

    // RVA: 0x219700C Offset: 0x219700C
    private static void .cctor()
    {
        if ((*(0x3B0C22B) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c));
            goto L_219703C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c));
        *(0x3B0C22B) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c));
        L_219703C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2197078;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2197078:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x219707C Offset: 0x219707C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2197084 Offset: 0x2197084
    internal void <Awake>b__9_0(bool value)
    {
        if ((*(0x3B0C22C) & 1) != 0) {
            x1 = value;
            x19 = value;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            goto L_21970B8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B0C22C) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
        L_21970B8:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21970C8;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_21970C8:
        if (*(0x3B07B16) != 0) goto L_21970E8;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B07B16) = 1;
        L_21970E8:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_21970FC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_21970FC:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_219712C;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_219712C;
        if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_219712C;
        MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x24) = (value & 1);
        return;
        L_219712C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2197130 Offset: 0x2197130
    internal void <Awake>b__9_1(bool value)
    {
        if ((*(0x3B0C22D) & 1) != 0) {
            x1 = value;
            x19 = value;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            goto L_2197164;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B0C22D) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
        L_2197164:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2197174;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_2197174:
        if (*(0x3B07B16) != 0) goto L_2197194;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B07B16) = 1;
        L_2197194:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_21971A8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_21971A8:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21971D8;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21971D8;
        if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_21971D8;
        MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x2E) = (value & 1);
        return;
        L_21971D8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21971DC Offset: 0x21971DC
    internal void <Awake>b__9_2(bool value)
    {
        if ((*(0x3B0C22E) & 1) != 0) {
            x1 = value;
            x19 = value;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            goto L_2197210;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B0C22E) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
        L_2197210:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2197220;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_2197220:
        if (*(0x3B07B16) != 0) goto L_2197240;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B07B16) = 1;
        L_2197240:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_2197254;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_2197254:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2197284;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2197284;
        if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_2197284;
        MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x2F) = (value & 1);
        return;
        L_2197284:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2197288 Offset: 0x2197288
    internal void <Awake>b__9_3(bool value)
    {
        if ((*(0x3B0C22F) & 1) != 0) {
            x1 = value;
            x19 = value;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            goto L_21972BC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B0C22F) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
        L_21972BC:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21972CC;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_21972CC:
        if (*(0x3B07B16) != 0) goto L_21972EC;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B07B16) = 1;
        L_21972EC:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_2197300;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_2197300:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2197330;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2197330;
        if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_2197330;
        MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x1B) = (value & 1);
        return;
        L_2197330:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2197334 Offset: 0x2197334
    internal void <Awake>b__9_4(bool value)
    {
        if ((*(0x3B0C230) & 1) != 0) {
            x1 = value;
            x19 = value;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            goto L_2197368;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B0C230) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
        L_2197368:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2197378;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_2197378:
        if (*(0x3B07B16) != 0) goto L_2197398;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B07B16) = 1;
        L_2197398:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_21973AC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_21973AC:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21973DC;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21973DC;
        if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_21973DC;
        MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x31) = (value & 1);
        return;
        L_21973DC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21973E0 Offset: 0x21973E0
    internal void <Awake>b__9_5(bool value)
    {
        if ((*(0x3B0C231) & 1) != 0) {
            x1 = value;
            x19 = value;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            goto L_2197414;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B0C231) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
        L_2197414:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2197424;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_2197424:
        if (*(0x3B07B16) != 0) goto L_2197444;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B07B16) = 1;
        L_2197444:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_2197458;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_2197458:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2197488;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2197488;
        if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_2197488;
        MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x32) = (value & 1);
        return;
        L_2197488:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x219748C Offset: 0x219748C
    internal void <Awake>b__9_6(bool value)
    {
        if ((*(0x3B0C232) & 1) != 0) {
            x1 = value;
            x19 = value;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            goto L_21974C0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B0C232) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
        L_21974C0:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21974D0;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_21974D0:
        if (*(0x3B07B16) != 0) goto L_21974F0;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B07B16) = 1;
        L_21974F0:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_2197504;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_2197504:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2197534;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2197534;
        if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_2197534;
        MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x1E) = (value & 1);
        return;
        L_2197534:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2197538 Offset: 0x2197538
    internal void <Awake>b__9_7(bool value)
    {
        if ((*(0x3B0C233) & 1) != 0) {
            x1 = value;
            x19 = value;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            goto L_219756C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B0C233) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
        L_219756C:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_219757C;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_219757C:
        if (*(0x3B07B16) != 0) goto L_219759C;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B07B16) = 1;
        L_219759C:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_21975B0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_21975B0:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21975E0;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21975E0;
        if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_21975E0;
        MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x1D) = (value & 1);
        return;
        L_21975E0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21975E4 Offset: 0x21975E4
    internal void <Awake>b__9_8(bool value)
    {
        if ((*(0x3B0C234) & 1) != 0) {
            x1 = value;
            x19 = value;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            goto L_2197618;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B0C234) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
        L_2197618:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2197628;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_2197628:
        if (*(0x3B07B16) != 0) goto L_2197648;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B07B16) = 1;
        L_2197648:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_219765C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_219765C:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_219768C;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_219768C;
        if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_219768C;
        MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x33) = (value & 1);
        return;
        L_219768C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
