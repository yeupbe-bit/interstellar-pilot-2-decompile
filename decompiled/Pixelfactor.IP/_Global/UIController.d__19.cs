// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 299
// ============================================================================
private sealed class UIController.<LoadPausedSceneCoroutine>d__19 : IEnumerator<object>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private object <>2__current; // 0x18
    public UIController <>4__this; // 0x20
    private ScreenNavigationRequest<PauseMenuUI> <request>5__2; // 0x28

    // ---- Methods ----

    // RVA: 0x20B86E4 Offset: 0x20B86E4
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        return;
    }

    // RVA: 0x20B89E8 Offset: 0x20B89E8
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // RVA: 0x20B89EC Offset: 0x20B89EC
    private bool MoveNext()
    {
        if ((*(0x3B0B9EC) & 1) != 0) {
            x0 = this;
            x19 = this;
            goto L_20B8A4C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PauseMenuUI>..ctor()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PauseMenuUI>.get_ScreenResult()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PauseMenuUI>.set_LoadOnly()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PauseMenuUI>));
        *(0x3B0B9EC) = 1;
        L_20B8A4C:
        if (this.<>1__state == 1) {
            x21 = this.<>4__this;
            goto L_20B8AF4;
        }
        if (this.<>1__state != 0) goto L_20B8B2C;
        this.<>1__state = -1;
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PauseMenuUI>));
        if (x0 == 0) goto L_20B8B40;
        Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
        MEM8(x0 + 0x10) = 1;
        this.<request>5__2 = x0;
        IL2CPP_WRITE_BARRIER((this + 0x28), x0);
        if (this.<>4__this == 0) goto L_20B8B40;
        if (MEM64(this.<>4__this + 0x58) == 0) {
            x0 = MEM64(this.<>4__this + 0x58);
            goto L_20B8B40;
        }
        Pixelfactor.IP.UI.Screens.ScreenNavigator.LoadAndNavigateToScreen(MEM64(this.<>4__this + 0x58), this.<request>5__2);
        local_c = 0;
        il2cpp_helper_0xB0EA88(typeof(int));
        this.<>2__current = x0;
        IL2CPP_WRITE_BARRIER((this + 0x18), x0);
        MEM32((this + 0x18) - 0x8) = 1;
        x0 = 1;
        goto L_20B8B30;
        L_20B8AF4:
        MEM32(x19 + 0x10) = -1;
        if (MEM64(x19 + 0x28) == 0) goto L_20B8B40;
        if (MEM64(MEM64(x19 + 0x28) + 0x18) == 0) {
            x0 = MEM64(MEM64(x19 + 0x28) + 0x18);
            goto L_20B8B40;
        }
        Pixelfactor.IP.UI.Screens.ScreenBase.SetActive(MEM64(MEM64(x19 + 0x28) + 0x18), 0);
        if (x21 == 0) goto L_20B8B40;
        MEM8(x21 + 0x68) = 1;
        x0 = 0;
        goto L_20B8B30;
        L_20B8B2C:
        x0 = 0;
        L_20B8B30:
        return x0;
        L_20B8B40:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20B8B44 Offset: 0x20B8B44
    private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x20B8B4C Offset: 0x20B8B4C
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.UI.UIController.<LoadPausedSceneCoroutine>d__19.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x20B8B8C Offset: 0x20B8B8C
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }
}
