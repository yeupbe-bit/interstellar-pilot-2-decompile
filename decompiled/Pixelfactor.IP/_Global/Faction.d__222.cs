// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1919
// ============================================================================
private sealed class Faction.<GetKnownFactionsWithOpinionGreaterThan>d__222 : IEnumerable<Faction>, IEnumerable, IEnumerator<Faction>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private Faction <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x20
    public Faction <>4__this; // 0x28
    private float opinion; // 0x30
    public float <>3__opinion; // 0x34
    private List.Enumerator<FactionAttitude> <>7__wrap1; // 0x38

    // ---- Methods ----

    // RVA: 0x20C6FA4 Offset: 0x20C6FA4
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x20CDBE0 Offset: 0x20CDBE0
    private void System.IDisposable.Dispose()
    {
        if (this.<>1__state == 1) goto L_20CDBF4;
        if (this.<>1__state != 3) goto L_20CDBF8;
        L_20CDBF4:
        Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionGreaterThan>d__222.<>m__Finally1(this); // tail call
        return;
        L_20CDBF8:
        return;
    }

    // RVA: 0x20CDBFC Offset: 0x20CDBFC
    private bool MoveNext()
    {
        local_48 = this;
        if ((*(0x3B0BAB3) & 1) != 0) {
            x0 = this;
            x20 = this;
            x8 = *(0x3B0BAB3);
            goto L_20CDC70;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.get_Current()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.GetEnumerator()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0BAB3) = 1;
        x8 = 1;
        L_20CDC70:
        local_38 = 0;
        local_40 = (sp + 0x48);
        if (this.<>1__state == 1) {
            x19 = this.<>4__this;
            goto L_20CDCE0;
        }
        if (this.<>1__state != 0) goto L_20CDE08;
        this.<>1__state = -1;
        if (this.<>4__this == 0) {
            x19 = this.<>4__this;
            goto L_20CDDB8;
        }
        if (MEM64(this.<>4__this + 0x170) == 0) {
            x0 = MEM64(this.<>4__this + 0x170);
            x19 = this.<>4__this;
            goto L_20CDDBC;
        }
        t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.<>4__this + 0x170));
        local_20 = local_8;
        local_30 = local_18;
        MEM64(this + 0x48) = local_18;
        this.<>7__wrap1 = local_8;
        IL2CPP_WRITE_BARRIER((this + 0x38), 0);
        x19 = this.<>4__this;
        L_20CDCE0:
        this.<>1__state = -3;
        x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
        x22 = &slot(typeof(UnityEngine.Object));
        L_20CDCF8:
        t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((this + 0x38));
        if ((t2 & 1) == 0) {
            x0 = this;
            goto L_20CDD78;
        }
        if (MEM64(this + 0x48) == 0) goto L_20CDDB0;
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x20 = MEM64(MEM64(this + 0x48) + 0x28);
            x23 = MEM64(this + 0x48);
            goto L_20CDD2C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x20 = MEM64(MEM64(this + 0x48) + 0x28);
        x23 = MEM64(this + 0x48);
        L_20CDD2C:
        t3 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t3 & 1) == 0) {
            x0 = t3;
            goto L_20CDD70;
        }
        if (MEM64(x23 + 0x28) == 0) {
            x0 = MEM64(x23 + 0x28);
            goto L_20CDDB4;
        }
        t4 = Pixelfactor.IP.Engine.Factions.Faction.GetEffectiveOpinionOrNull(MEM64(x23 + 0x28), x19);
        if ((t4 & 0xff) == 0) {
            x0 = t4;
            goto L_20CDD70;
        }
        if (this.opinion < 0) {
            x8 = this;
            goto L_20CDD90;
        }
        x0 = t4;
        L_20CDD70:
        goto L_20CDCF8;
        L_20CDD78:
        Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionGreaterThan>d__222.<>m__Finally1(x0);
        this.<>7__wrap1 = 0;
        MEM64(this + 0x40) = 0;
        MEM64(this + 0x48) = 0;
        x0 = 0;
        goto L_20CDE0C;
        L_20CDD90:
        MEM64(x8 + 0x18) = MEM64(x23 + 0x28);
        IL2CPP_WRITE_BARRIER((x8 + 0x18), MEM64(x23 + 0x28));
        this.<>1__state = 1;
        x0 = 1;
        goto L_20CDE0C;
        L_20CDDB0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_20CDDB4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_20CDDB8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_20CDDBC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_20CDDEC;
        L_20CDDEC:
        if (x1 != 1) goto L_20CDE38;
        t5 = __cxa_begin_catch(x0);
        local_38 = MEM64(t5);
        t6 = __cxa_end_catch(t5);
        if (MEM64(t5) != 0) {
            x0 = t6;
            x19 = MEM64(t5);
            goto L_20CDE20;
        }
        L_20CDE08:
        x0 = 0;
        L_20CDE0C:
        return x0;
        L_20CDE20:
        il2cpp_helper_0xA535B4(((sp + 0x38) + 8));
        il2cpp_helper_0xAF5570(x19);
        if (x19 != 0) goto L_20CDE3C;
        L_20CDE38:
        _Unwind_Resume(x0);
        L_20CDE3C:
        if (this.<>1__state == 1) {
            x0 = this;
            goto L_20CDE54;
        }
        if (this.<>1__state != 3) goto L_20CDE58;
        L_20CDE54:
        Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionGreaterThan>d__222.<>m__Finally1(this);
        L_20CDE58:
        il2cpp_helper_0xAF5570(x19);
        il2cpp_helper_0x8B290C(x0);
    }

    // RVA: 0x20CDE64 Offset: 0x20CDE64
    private void <>m__Finally1()
    {
        if ((*(0x3B0BAB4) & 1) != 0) {
            x0 = this;
            x19 = this;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            goto L_20CDE98;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
        *(0x3B0BAB4) = 1;
        x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
        L_20CDE98:
        this.<>1__state = -1;
        System.Collections.Generic.List.Enumerator<object>.Dispose((this + 0x38)); // tail call
        return;
    }

    // RVA: 0x20CDEB4 Offset: 0x20CDEB4
    private Faction System.Collections.Generic.IEnumerator<Pixelfactor.IP.Engine.Factions.Faction>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x20CDEBC Offset: 0x20CDEBC
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionGreaterThan>d__222.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x20CDEFC Offset: 0x20CDEFC
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x20CDF04 Offset: 0x20CDF04
    private IEnumerator<Faction> System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Factions.Faction>.GetEnumerator()
    {
        if ((*(0x3B0BAB5) & 1) != 0) {
            x19 = this;
            goto L_20CDF30;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionGreaterThan>d__222));
        *(0x3B0BAB5) = 1;
        L_20CDF30:
        if (this.<>1__state != 2) goto L_20CDF5C;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_20CDF5C;
        this.<>1__state = 0;
        x20 = this;
        goto L_20CDF9C;
        L_20CDF5C:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionGreaterThan>d__222));
        if (x0 == 0) goto L_20CDFB4;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        MEM64(x0 + 0x28) = this.<>4__this;
        IL2CPP_WRITE_BARRIER((x0 + 0x28), this.<>4__this);
        x20 = x0;
        L_20CDF9C:
        MEM32(x20 + 0x30) = this.<>3__opinion;
        return x20;
        L_20CDFB4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20CDFB8 Offset: 0x20CDFB8
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionGreaterThan>d__222.System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Factions.Faction>.GetEnumerator(this); // tail call
    }
}
