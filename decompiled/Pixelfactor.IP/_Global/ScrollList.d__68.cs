// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 244
// ============================================================================
private sealed class ScrollList.<StartVisibleItemRefreshCoroutine>d__68<T_Item> : IEnumerator<object>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x0
    private object <>2__current; // 0x0
    public ScrollList<T_Item> <>4__this; // 0x0

    // ---- Methods ----

    public void .ctor(int <>1__state) { /* no native body (RVA: -1) */ }

    // GenericInstMethod: ScrollList.<StartVisibleItemRefreshCoroutine>d__68<object>..ctor
    // RVA: 0xF085C0 Offset: 0xF085C0
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        MEM32(this + 0x10) = <>1__state;
        return;
    }

    private void System.IDisposable.Dispose() { /* no native body (RVA: -1) */ }

    // GenericInstMethod: ScrollList.<StartVisibleItemRefreshCoroutine>d__68<object>.System.IDisposable.Dispose
    // RVA: 0xF085E8 Offset: 0xF085E8
    private void System.IDisposable.Dispose()
    {
        return;
    }

    private bool MoveNext() { /* no native body (RVA: -1) */ }

    // GenericInstMethod: ScrollList.<StartVisibleItemRefreshCoroutine>d__68<object>.MoveNext
    // RVA: 0xF085EC Offset: 0xF085EC
    private bool MoveNext()
    {
        if (MEM32(this + 0x10) == 1) {
            x19 = this;
            goto L_F08628;
        }
        if (MEM32(this + 0x10) != 0) goto L_F08648;
        MEM64(this + 0x18) = 0;
        MEM32((this + 0x18) - 0x8) = -1;
        IL2CPP_WRITE_BARRIER((this + 0x18), 0);
        MEM32((this + 0x18) - 0x8) = 1;
        x0 = 1;
        goto L_F0864C;
        L_F08628:
        MEM32(x19 + 0x10) = -1;
        if (MEM64(x19 + 0x20) == 0) {
            x0 = MEM64(x19 + 0x20);
            goto L_F08654;
        }
        Pixelfactor.IP.UI.ScrollList<object>.RefreshVisibleItemsIfRequired(MEM64(x19 + 0x20));
        L_F08648:
        x0 = 0;
        L_F0864C:
        return x0;
        L_F08654:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { /* no native body (RVA: -1) */ }

    // GenericInstMethod: ScrollList.<StartVisibleItemRefreshCoroutine>d__68<object>.System.Collections.Generic.IEnumerator<System.Object>.get_Current
    // RVA: 0xF08658 Offset: 0xF08658
    private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
    {
        return MEM64(this + 0x18);
    }

    private void System.Collections.IEnumerator.Reset() { /* no native body (RVA: -1) */ }

    // GenericInstMethod: ScrollList.<StartVisibleItemRefreshCoroutine>d__68<object>.System.Collections.IEnumerator.Reset
    // RVA: 0xF08660 Offset: 0xF08660
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.UI.ScrollList.<StartVisibleItemRefreshCoroutine>d__68<object>.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    private object System.Collections.IEnumerator.get_Current() { /* no native body (RVA: -1) */ }

    // GenericInstMethod: ScrollList.<StartVisibleItemRefreshCoroutine>d__68<object>.System.Collections.IEnumerator.get_Current
    // RVA: 0xF086A0 Offset: 0xF086A0
    private object System.Collections.IEnumerator.get_Current()
    {
        return MEM64(this + 0x18);
    }
}
