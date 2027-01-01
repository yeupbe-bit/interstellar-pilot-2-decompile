// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 76
// ============================================================================
private sealed class AllScreensLoader.<LoadAndNavigateToScreenCoroutine>d__2 : IEnumerator<object>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private object <>2__current; // 0x18
    public AllScreensLoader <>4__this; // 0x20
    public ScreenNavigationRequestSimple request; // 0x28

    // ---- Methods ----

    // RVA: 0x1D76C90 Offset: 0x1D76C90
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        return;
    }

    // RVA: 0x1D76CC0 Offset: 0x1D76CC0
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // RVA: 0x1D76CC4 Offset: 0x1D76CC4
    private bool MoveNext()
    {
        if ((*(0x3B09D53) & 1) != 0) {
            x0 = this;
            x19 = this;
            goto L_1D76CF0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
        *(0x3B09D53) = 1;
        L_1D76CF0:
        if (this.<>1__state == 1) goto L_1D76D58;
        if (this.<>1__state != 0) goto L_1D76D88;
        this.<>1__state = -1;
        if (this.<>4__this == 0) goto L_1D76D98;
        if (MEM64(this.<>4__this + 0x18) == 0) {
            x0 = MEM64(this.<>4__this + 0x18);
            goto L_1D76D98;
        }
        Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(MEM64(this.<>4__this + 0x18), this.request);
        local_c = 0;
        il2cpp_helper_0xB0EA88(typeof(int));
        this.<>2__current = x0;
        IL2CPP_WRITE_BARRIER((this + 0x18), x0);
        MEM32((this + 0x18) - 0x8) = 1;
        x0 = 1;
        goto L_1D76D8C;
        L_1D76D58:
        MEM32(x19 + 0x10) = -1;
        if (MEM64(x19 + 0x28) == 0) goto L_1D76D98;
        if (MEM64(MEM64(x19 + 0x28) + 0x18) == 0) {
            x0 = MEM64(MEM64(x19 + 0x28) + 0x18);
            goto L_1D76D98;
        }
        t1 = UnityEngine.Component.get_gameObject(MEM64(MEM64(x19 + 0x28) + 0x18));
        if (t1 == 0) {
            x0 = t1;
            goto L_1D76D98;
        }
        UnityEngine.GameObject.SetActive(t1, 0);
        L_1D76D88:
        x0 = 0;
        L_1D76D8C:
        return x0;
        L_1D76D98:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D76D9C Offset: 0x1D76D9C
    private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1D76DA4 Offset: 0x1D76DA4
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.UI.AllScreensLoader.<LoadAndNavigateToScreenCoroutine>d__2.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1D76DE4 Offset: 0x1D76DE4
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }
}
