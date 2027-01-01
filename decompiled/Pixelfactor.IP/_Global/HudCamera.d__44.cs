// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1175
// ============================================================================
private sealed class HudCamera.<CameraUpdateRoutine>d__44 : IEnumerator<object>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private object <>2__current; // 0x18
    public HudCamera <>4__this; // 0x20

    // ---- Methods ----

    // RVA: 0x1F3C7F0 Offset: 0x1F3C7F0
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        return;
    }

    // RVA: 0x1F3D6B8 Offset: 0x1F3D6B8
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // RVA: 0x1F3D6BC Offset: 0x1F3D6BC
    private bool MoveNext()
    {
        if (this.<>1__state > 1) goto L_1F3D720;
        this.<>1__state = -1;
        if (this.<>4__this == 0) {
            x0 = this;
            goto L_1F3D730;
        }
        t1 = UnityEngine.Behaviour.get_enabled(this.<>4__this);
        if ((t1 & 1) == 0) {
            x19 = this;
            x20 = this.<>4__this;
            goto L_1F3D704;
        }
        UnityEngine.Time.get_deltaTime();
        Pixelfactor.IP.Engine.HudCamera.Reposition(this.<>4__this, x1);
        x20 = this.<>4__this;
        L_1F3D704:
        this.<>2__current = MEM64(x20 + 0x18);
        IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(x20 + 0x18));
        MEM32((this + 0x18) - 0x8) = 1;
        x0 = 1;
        goto L_1F3D724;
        L_1F3D720:
        x0 = 0;
        L_1F3D724:
        return x0;
        L_1F3D730:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F3D734 Offset: 0x1F3D734
    private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1F3D73C Offset: 0x1F3D73C
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.HudCamera.<CameraUpdateRoutine>d__44.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F3D77C Offset: 0x1F3D77C
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }
}
