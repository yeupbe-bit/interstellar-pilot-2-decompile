// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1112
// ============================================================================
private sealed class GamePlayer.<get_VisitedUnits>d__29 : IEnumerable<Unit>, IEnumerable, IEnumerator<Unit>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private Unit <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x20
    public GamePlayer <>4__this; // 0x28
    private HashSet.Enumerator<int> <>7__wrap1; // 0x30

    // ---- Methods ----

    // RVA: 0x1F1B778 Offset: 0x1F1B778
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x1F1DE90 Offset: 0x1F1DE90
    private void System.IDisposable.Dispose()
    {
        if (this.<>1__state == 1) goto L_1F1DEA4;
        if (this.<>1__state != 3) goto L_1F1DEA8;
        L_1F1DEA4:
        Pixelfactor.IP.Engine.GamePlayer.<get_VisitedUnits>d__29.<>m__Finally1(this); // tail call
        return;
        L_1F1DEA8:
        return;
    }

    // RVA: 0x1F1DEAC Offset: 0x1F1DEAC
    private bool MoveNext()
    {
        local_48 = this;
        if ((*(0x3B0AB7F) & 1) != 0) {
            x0 = this;
            x19 = this;
            x8 = *(0x3B0AB7F);
            goto L_1F1DF08;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.get_Current()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.GetEnumerator()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0AB7F) = 1;
        x8 = 1;
        L_1F1DF08:
        local_38 = 0;
        local_40 = (sp + 0x48);
        if (this.<>1__state == 1) {
            x21 = this.<>4__this;
            goto L_1F1DF78;
        }
        if (this.<>1__state != 0) goto L_1F1E080;
        this.<>1__state = -1;
        if (this.<>4__this == 0) goto L_1F1E030;
        if (MEM64(this.<>4__this + 0x50) == 0) {
            x0 = MEM64(this.<>4__this + 0x50);
            goto L_1F1E034;
        }
        t1 = System.Collections.Generic.HashSet<int>.GetEnumerator(MEM64(this.<>4__this + 0x50));
        local_20 = local_8;
        local_30 = local_18;
        MEM64(this + 0x40) = local_18;
        this.<>7__wrap1 = local_8;
        IL2CPP_WRITE_BARRIER((this + 0x30), 0);
        x21 = this.<>4__this;
        L_1F1DF78:
        this.<>1__state = -3;
        x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
        x23 = &slot(typeof(UnityEngine.Object));
        L_1F1DF90:
        t2 = System.Collections.Generic.HashSet.Enumerator<int>.MoveNext((this + 0x30));
        if ((t2 & 1) == 0) {
            x0 = this;
            goto L_1F1E010;
        }
        if (x21 == 0) goto L_1F1E028;
        if (MEM64(x21 + 0x30) == 0) goto L_1F1E02C;
        t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(MEM64(x21 + 0x30), MEM32(this + 0x40));
        if (MEM32(MEM64(x23) + 0xE0) != 0) {
            x20 = t3;
            goto L_1F1DFD8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
        x20 = t3;
        L_1F1DFD8:
        t4 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t4 & 1) == 0) {
            x0 = t4;
            goto L_1F1DF90;
        }
        this.<>2__current = x20;
        IL2CPP_WRITE_BARRIER((this + 0x18), x20);
        this.<>1__state = 1;
        x0 = 1;
        goto L_1F1E084;
        L_1F1E010:
        Pixelfactor.IP.Engine.GamePlayer.<get_VisitedUnits>d__29.<>m__Finally1(x0);
        this.<>7__wrap1 = 0;
        MEM64(this + 0x38) = 0;
        MEM64(this + 0x40) = 0;
        x0 = 0;
        goto L_1F1E084;
        L_1F1E028:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1F1E02C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1F1E030:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1F1E034:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_1F1E064;
        L_1F1E064:
        if (x1 != 1) goto L_1F1E0B0;
        t5 = __cxa_begin_catch(x0);
        local_38 = MEM64(t5);
        t6 = __cxa_end_catch(t5);
        if (MEM64(t5) != 0) {
            x0 = t6;
            x19 = MEM64(t5);
            goto L_1F1E098;
        }
        L_1F1E080:
        x0 = 0;
        L_1F1E084:
        return x0;
        L_1F1E098:
        il2cpp_helper_0xA4FA78(((sp + 0x38) + 8));
        il2cpp_helper_0xAF5570(x19);
        if (x19 != 0) goto L_1F1E0B4;
        L_1F1E0B0:
        _Unwind_Resume(x0);
        L_1F1E0B4:
        if (this.<>1__state == 1) {
            x0 = this;
            goto L_1F1E0CC;
        }
        if (this.<>1__state != 3) goto L_1F1E0D0;
        L_1F1E0CC:
        Pixelfactor.IP.Engine.GamePlayer.<get_VisitedUnits>d__29.<>m__Finally1(this);
        L_1F1E0D0:
        il2cpp_helper_0xAF5570(x19);
        il2cpp_helper_0x8B290C(x0);
    }

    // RVA: 0x1F1E0DC Offset: 0x1F1E0DC
    private void <>m__Finally1()
    {
        if ((*(0x3B0AB80) & 1) != 0) {
            x0 = this;
            x19 = this;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
            goto L_1F1E110;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
        *(0x3B0AB80) = 1;
        x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
        L_1F1E110:
        this.<>1__state = -1;
        System.Collections.Generic.HashSet.Enumerator<int>.Dispose((this + 0x30)); // tail call
        return;
    }

    // RVA: 0x1F1E12C Offset: 0x1F1E12C
    private Unit System.Collections.Generic.IEnumerator<Pixelfactor.IP.Engine.Unit>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1F1E134 Offset: 0x1F1E134
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.GamePlayer.<get_VisitedUnits>d__29.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F1E174 Offset: 0x1F1E174
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1F1E17C Offset: 0x1F1E17C
    private IEnumerator<Unit> System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Unit>.GetEnumerator()
    {
        if ((*(0x3B0AB81) & 1) != 0) {
            x19 = this;
            goto L_1F1E1A8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GamePlayer.<get_VisitedUnits>d__29));
        *(0x3B0AB81) = 1;
        L_1F1E1A8:
        if (this.<>1__state != 2) goto L_1F1E1D0;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_1F1E1D0;
        this.<>1__state = 0;
        goto L_1F1E214;
        L_1F1E1D0:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.GamePlayer.<get_VisitedUnits>d__29));
        if (x0 == 0) goto L_1F1E224;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        MEM64(x0 + 0x28) = this.<>4__this;
        IL2CPP_WRITE_BARRIER((x0 + 0x28), this.<>4__this);
        x19 = x0;
        L_1F1E214:
        return x19;
        L_1F1E224:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F1E228 Offset: 0x1F1E228
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.Engine.GamePlayer.<get_VisitedUnits>d__29.System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Unit>.GetEnumerator(this); // tail call
    }
}
