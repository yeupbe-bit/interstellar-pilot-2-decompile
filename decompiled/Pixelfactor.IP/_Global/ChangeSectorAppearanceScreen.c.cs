// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 428
// ============================================================================
private sealed class ChangeSectorAppearanceScreen.<>c
{
    // ---- Fields ----
    public static readonly ChangeSectorAppearanceScreen.<>c <>9; // 0x0
    public static UnityAction<float> <>9__13_0; // 0x8
    public static UnityAction<float> <>9__13_1; // 0x10

    // ---- Methods ----

    // RVA: 0x219506C Offset: 0x219506C
    private static void .cctor()
    {
        if ((*(0x3B0C21C) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.<>c));
            goto L_219509C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.<>c));
        *(0x3B0C21C) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.ChangeSectorAppearanceScreen.<>c));
        L_219509C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_21950D8;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_21950D8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21950DC Offset: 0x21950DC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21950E4 Offset: 0x21950E4
    internal void <awake>b__13_0(float value)
    {
        if ((*(0x3B0C21D) & 1) != 0) {
            f8 = f0;
            x1 = value;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_2195128;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C21D) = 1;
        f8 = f0;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_2195128:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2195138;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_2195138:
        if (*(0x3B067FB) != 0) {
            x21 = 0x3b06000;
            goto L_2195158;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        x21 = 0x3b06000;
        L_2195158:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_219516C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_219516C:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2195210;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            goto L_2195194;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
        L_2195194:
        t1 = UnityEngine.Object.op_Inequality(x19, 0);
        if ((t1 & 1) == 0) goto L_2195200;
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21951B8;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_21951B8:
        if (MEM8(x21 + 0x7FB) != 0) goto L_21951D4;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        MEM8(x21 + 0x7FB) = 1;
        L_21951D4:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_21951E8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_21951E8:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2195210;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) goto L_2195210;
        MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) + 0x104) = f8;
        L_2195200:
        return;
        L_2195210:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2195214 Offset: 0x2195214
    internal void <awake>b__13_1(float value)
    {
        if ((*(0x3B0C21E) & 1) != 0) {
            f8 = f0;
            x1 = value;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_2195258;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C21E) = 1;
        f8 = f0;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_2195258:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2195268;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_2195268:
        if (*(0x3B067FB) != 0) {
            x21 = 0x3b06000;
            goto L_2195288;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        x21 = 0x3b06000;
        L_2195288:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_219529C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_219529C:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2195340;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            goto L_21952C4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
        L_21952C4:
        t1 = UnityEngine.Object.op_Inequality(x19, 0);
        if ((t1 & 1) == 0) goto L_2195330;
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21952E8;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_21952E8:
        if (MEM8(x21 + 0x7FB) != 0) goto L_2195304;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        MEM8(x21 + 0x7FB) = 1;
        L_2195304:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_2195318;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_2195318:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2195340;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) goto L_2195340;
        MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) + 0x30) = f8;
        L_2195330:
        return;
        L_2195340:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
