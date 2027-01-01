// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1089
// ============================================================================
private sealed class EngineASX.<LoadScenesCoroutine>d__626 : IEnumerator<object>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private object <>2__current; // 0x18
    public EngineASX <>4__this; // 0x20

    // ---- Methods ----

    // RVA: 0x1F10440 Offset: 0x1F10440
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        return;
    }

    // RVA: 0x1F10468 Offset: 0x1F10468
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // RVA: 0x1F1046C Offset: 0x1F1046C
    private bool MoveNext()
    {
        if (this.<>1__state > 3) {
            x8 = 0;
            goto L_1F10528;
        }
        goto (0x1f104a8 + MEM8(0x2b42510[this.<>1__state])); // indirect jump / switch
        L_1F10528:
        return x8;
    }

    // RVA: 0x1F1053C Offset: 0x1F1053C
    private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1F10544 Offset: 0x1F10544
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.EngineASX.<LoadScenesCoroutine>d__626.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F10584 Offset: 0x1F10584
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }
}
