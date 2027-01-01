// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1091
// ============================================================================
private sealed class EngineASX.<LoadHudScreenCoroutine>d__628 : IEnumerator<object>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private object <>2__current; // 0x18
    public EngineASX <>4__this; // 0x20
    private ScreenNavigationRequest<HudScreen> <request>5__2; // 0x28

    // ---- Methods ----

    // RVA: 0x1F107A8 Offset: 0x1F107A8
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        return;
    }

    // RVA: 0x1F107D0 Offset: 0x1F107D0
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // RVA: 0x1F107D4 Offset: 0x1F107D4
    private bool MoveNext()
    {
        if ((*(0x3B0AB06) & 1) != 0) {
            x19 = this;
            goto L_1F10858;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<HudScreen>..ctor()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<HudScreen>.get_ResultConcrete()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<HudScreen>.set_LoadOnly()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<HudScreen>));
        IL2CPP_RUNTIME_CLASS_INIT("Failed to find HudScreen" /* string literal */);
        *(0x3B0AB06) = 1;
        L_1F10858:
        if (this.<>1__state == 1) goto L_1F1092C;
        if (this.<>1__state != 0) goto L_1F109F8;
        this.<>1__state = -1;
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<HudScreen>));
        if (x0 == 0) goto L_1F10A0C;
        Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
        MEM8(x0 + 0x10) = 1;
        this.<request>5__2 = x0;
        IL2CPP_WRITE_BARRIER((this + 0x28), x0);
        if (*(0x3B067FC) != 0) goto L_1F108CC;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        L_1F108CC:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F10A0C;
        if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
            x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            goto L_1F10A0C;
        }
        Pixelfactor.IP.UI.Screens.ScreenNavigator.LoadAndNavigateToScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.<request>5__2);
        local_c = 0;
        il2cpp_helper_0xB0EA88(typeof(int));
        this.<>2__current = x0;
        IL2CPP_WRITE_BARRIER((this + 0x18), x0);
        MEM32((this + 0x18) - 0x8) = 1;
        x0 = 1;
        goto L_1F109FC;
        L_1F1092C:
        MEM32(x19 + 0x10) = -1;
        if (MEM64(x19 + 0x28) == 0) {
            x0 = MEM64(x19 + 0x28);
            goto L_1F10A0C;
        }
        t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(MEM64(x19 + 0x28));
        if (MEM64(x19 + 0x20) == 0) {
            x0 = t1;
            goto L_1F10A0C;
        }
        Pixelfactor.IP.Engine.EngineASX.set_Hud(MEM64(x19 + 0x20), t1);
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(MEM64(x19 + 0x20) + 0x480);
            x20 = MEM64(x19 + 0x20);
            goto L_1F1097C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(MEM64(x19 + 0x20) + 0x480);
        x20 = MEM64(x19 + 0x20);
        L_1F1097C:
        t2 = UnityEngine.Object.op_Inequality(x19, 0);
        if ((t2 & 1) == 0) goto L_1F109C8;
        if (MEM64(x20 + 0x480) == 0) {
            x0 = MEM64(x20 + 0x480);
            goto L_1F10A0C;
        }
        MEM64(MEM64(x20 + 0x480) + 0xA8) = x20;
        IL2CPP_WRITE_BARRIER((MEM64(x20 + 0x480) + 0xA8), x20);
        if (MEM64(x20 + 0x480) == 0) {
            x0 = MEM64(x20 + 0x480);
            goto L_1F10A0C;
        }
        t3 = UnityEngine.Component.get_gameObject(MEM64(x20 + 0x480));
        if (t3 == 0) {
            x0 = t3;
            goto L_1F10A0C;
        }
        UnityEngine.GameObject.SetActive(t3, 0);
        goto L_1F109F8;
        L_1F109C8:
        if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
            x19 = &slot("Failed to find HudScreen" /* string literal */);
            goto L_1F109E8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
        x19 = &slot("Failed to find HudScreen" /* string literal */);
        L_1F109E8:
        UnityEngine.Debug.LogError(MEM64(x19), x20);
        L_1F109F8:
        x0 = 0;
        L_1F109FC:
        return x0;
        L_1F10A0C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F10A10 Offset: 0x1F10A10
    private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1F10A18 Offset: 0x1F10A18
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.EngineASX.<LoadHudScreenCoroutine>d__628.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F10A58 Offset: 0x1F10A58
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }
}
