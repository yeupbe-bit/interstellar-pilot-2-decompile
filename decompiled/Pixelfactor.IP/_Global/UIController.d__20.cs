// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 300
// ============================================================================
private sealed class UIController.<LoadMessageBoxSceneCoroutine>d__20 : IEnumerator<object>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private object <>2__current; // 0x18
    public UIController <>4__this; // 0x20
    private ScreenNavigationRequest<MessageBoxScreen> <request>5__2; // 0x28

    // ---- Methods ----

    // RVA: 0x20B870C Offset: 0x20B870C
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        return;
    }

    // RVA: 0x20B8B94 Offset: 0x20B8B94
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // RVA: 0x20B8B98 Offset: 0x20B8B98
    private bool MoveNext()
    {
        if ((*(0x3B0B9ED) & 1) != 0) {
            x19 = this;
            goto L_20B8C04;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MessageBoxScreen>..ctor()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MessageBoxScreen>.get_ResultConcrete()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MessageBoxScreen>.set_LoadOnly()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MessageBoxScreen>));
        *(0x3B0B9ED) = 1;
        L_20B8C04:
        if (this.<>1__state == 1) {
            x20 = this.<>4__this;
            goto L_20B8CAC;
        }
        if (this.<>1__state != 0) goto L_20B8D34;
        this.<>1__state = -1;
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MessageBoxScreen>));
        if (x0 == 0) goto L_20B8D48;
        Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
        MEM8(x0 + 0x10) = 1;
        this.<request>5__2 = x0;
        IL2CPP_WRITE_BARRIER((this + 0x28), x0);
        if (this.<>4__this == 0) goto L_20B8D48;
        if (MEM64(this.<>4__this + 0x58) == 0) {
            x0 = MEM64(this.<>4__this + 0x58);
            goto L_20B8D48;
        }
        Pixelfactor.IP.UI.Screens.ScreenNavigator.LoadAndNavigateToScreen(MEM64(this.<>4__this + 0x58), this.<request>5__2);
        local_c = 0;
        il2cpp_helper_0xB0EA88(typeof(int));
        this.<>2__current = x0;
        IL2CPP_WRITE_BARRIER((this + 0x18), x0);
        MEM32((this + 0x18) - 0x8) = 1;
        x0 = 1;
        goto L_20B8D38;
        L_20B8CAC:
        MEM32(x19 + 0x10) = -1;
        if (MEM64(x19 + 0x28) == 0) {
            x0 = MEM64(x19 + 0x28);
            goto L_20B8D48;
        }
        t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(MEM64(x19 + 0x28));
        if (x20 == 0) {
            x0 = t1;
            goto L_20B8D48;
        }
        MEM64(x20 + 0x50) = t1;
        IL2CPP_WRITE_BARRIER((x20 + 0x50), t1);
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = (x20 + 0x50);
            x21 = MEM64((x20 + 0x50));
            goto L_20B8D00;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = (x20 + 0x50);
        x21 = MEM64((x20 + 0x50));
        L_20B8D00:
        t2 = UnityEngine.Object.op_Inequality(x21, 0);
        if ((t2 & 1) == 0) goto L_20B8D2C;
        if (MEM64(x19) == 0) {
            x0 = MEM64(x19);
            goto L_20B8D48;
        }
        Pixelfactor.IP.UI.Screens.ScreenBase.SetActive(MEM64(x19), 0);
        goto L_20B8D34;
        L_20B8D2C:
        Pixelfactor.IP.UI.UIController.LogMessageBoxScreenLoadFailure(x20);
        L_20B8D34:
        x0 = 0;
        L_20B8D38:
        return x0;
        L_20B8D48:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20B8D4C Offset: 0x20B8D4C
    private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x20B8D54 Offset: 0x20B8D54
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.UI.UIController.<LoadMessageBoxSceneCoroutine>d__20.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x20B8D94 Offset: 0x20B8D94
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }
}
