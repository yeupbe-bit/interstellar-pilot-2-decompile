// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 922
// ============================================================================
private sealed class PopupMenu.<StartCloseCorourtine>d__17 : IEnumerator<object>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private object <>2__current; // 0x18
    public PopupMenu <>4__this; // 0x20

    // ---- Methods ----

    // RVA: 0x1EBB538 Offset: 0x1EBB538
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        return;
    }

    // RVA: 0x1EBB5C4 Offset: 0x1EBB5C4
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // RVA: 0x1EBB5C8 Offset: 0x1EBB5C8
    private bool MoveNext()
    {
        if ((*(0x3B0A7DD) & 1) != 0) {
            x19 = this;
            goto L_1EBB5F4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.WaitForSecondsRealtime));
        *(0x3B0A7DD) = 1;
        L_1EBB5F4:
        if (this.<>1__state == 1) goto L_1EBB650;
        if (this.<>1__state != 0) goto L_1EBB668;
        this.<>1__state = -1;
        il2cpp_helper_0xB0EBB0(typeof(UnityEngine.WaitForSecondsRealtime));
        if (x0 == 0) goto L_1EBB678;
        UnityEngine.WaitForSecondsRealtime.ctor(x0, 0);
        this.<>2__current = x0;
        IL2CPP_WRITE_BARRIER((this + 0x18), x0);
        MEM32((this + 0x18) - 0x8) = 1;
        x0 = 1;
        goto L_1EBB66C;
        L_1EBB650:
        MEM32(x19 + 0x10) = -1;
        if (MEM64(x19 + 0x20) == 0) {
            x0 = MEM64(x19 + 0x20);
            goto L_1EBB678;
        }
        Pixelfactor.IP.UI.Controls.PopupMenu.ToggleMenu(MEM64(x19 + 0x20), 0);
        L_1EBB668:
        x0 = 0;
        L_1EBB66C:
        return x0;
        L_1EBB678:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EBB67C Offset: 0x1EBB67C
    private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1EBB684 Offset: 0x1EBB684
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.UI.Controls.PopupMenu.<StartCloseCorourtine>d__17.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1EBB6C4 Offset: 0x1EBB6C4
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }
}
