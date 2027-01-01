// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1090
// ============================================================================
private sealed class EngineASX.<LoadCinematicBoxScene>d__627 : IEnumerator<object>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private object <>2__current; // 0x18
    public EngineASX <>4__this; // 0x20
    private ScreenNavigationRequest<CinematicScreen> <request>5__2; // 0x28

    // ---- Methods ----

    // RVA: 0x1F1058C Offset: 0x1F1058C
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        return;
    }

    // RVA: 0x1F105B4 Offset: 0x1F105B4
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // RVA: 0x1F105B8 Offset: 0x1F105B8
    private bool MoveNext()
    {
        if ((*(0x3B0AB05) & 1) != 0) {
            x19 = this;
            goto L_1F10618;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CinematicScreen>..ctor()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CinematicScreen>.get_ResultConcrete()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CinematicScreen>.set_LoadOnly()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CinematicScreen>));
        *(0x3B0AB05) = 1;
        L_1F10618:
        if (this.<>1__state == 1) goto L_1F106EC;
        if (this.<>1__state != 0) goto L_1F10740;
        this.<>1__state = -1;
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CinematicScreen>));
        if (x0 == 0) goto L_1F10754;
        Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
        MEM8(x0 + 0x10) = 1;
        this.<request>5__2 = x0;
        IL2CPP_WRITE_BARRIER((this + 0x28), x0);
        if (*(0x3B067FC) != 0) goto L_1F1068C;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
        *(0x3B067FC) = 1;
        L_1F1068C:
        if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F10754;
        if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
            x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            goto L_1F10754;
        }
        Pixelfactor.IP.UI.Screens.ScreenNavigator.LoadAndNavigateToScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.<request>5__2);
        local_c = 0;
        il2cpp_helper_0xB0EA88(typeof(int));
        this.<>2__current = x0;
        IL2CPP_WRITE_BARRIER((this + 0x18), x0);
        MEM32((this + 0x18) - 0x8) = 1;
        x0 = 1;
        goto L_1F10744;
        L_1F106EC:
        MEM32(x19 + 0x10) = -1;
        if (MEM64(x19 + 0x28) == 0) {
            x0 = MEM64(x19 + 0x28);
            goto L_1F10754;
        }
        t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(MEM64(x19 + 0x28));
        if (MEM64(x19 + 0x20) == 0) {
            x0 = t1;
            goto L_1F10754;
        }
        Pixelfactor.IP.Engine.EngineASX.set_CinematicScreen(MEM64(x19 + 0x20), t1);
        if (MEM64(MEM64(x19 + 0x20) + 0x3A0) == 0) {
            x0 = MEM64(MEM64(x19 + 0x20) + 0x3A0);
            goto L_1F10754;
        }
        t2 = UnityEngine.Component.get_gameObject(MEM64(MEM64(x19 + 0x20) + 0x3A0));
        if (t2 == 0) {
            x0 = t2;
            goto L_1F10754;
        }
        UnityEngine.GameObject.SetActive(t2, 0);
        L_1F10740:
        x0 = 0;
        L_1F10744:
        return x0;
        L_1F10754:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F10758 Offset: 0x1F10758
    private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1F10760 Offset: 0x1F10760
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.EngineASX.<LoadCinematicBoxScene>d__627.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F107A0 Offset: 0x1F107A0
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }
}
