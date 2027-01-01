// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1918
// ============================================================================
private sealed class Faction.<GetKnownFactionsWithOpinionLessThan>d__221 : IEnumerable<Faction>, IEnumerable, IEnumerator<Faction>, IEnumerator, IDisposable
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

    // RVA: 0x20C6EDC Offset: 0x20C6EDC
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x20CD804 Offset: 0x20CD804
    private void System.IDisposable.Dispose()
    {
        if (this.<>1__state == 1) goto L_20CD818;
        if (this.<>1__state != 3) goto L_20CD81C;
        L_20CD818:
        Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionLessThan>d__221.<>m__Finally1(this); // tail call
        return;
        L_20CD81C:
        return;
    }

    // RVA: 0x20CD820 Offset: 0x20CD820
    private bool MoveNext()
    {
        local_48 = this;
        if ((*(0x3B0BAB0) & 1) != 0) {
            x0 = this;
            x20 = this;
            x8 = *(0x3B0BAB0);
            goto L_20CD894;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.get_Current()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.GetEnumerator()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0BAB0) = 1;
        x8 = 1;
        L_20CD894:
        local_38 = 0;
        local_40 = (sp + 0x48);
        if (this.<>1__state == 1) {
            x19 = this.<>4__this;
            goto L_20CD904;
        }
        if (this.<>1__state != 0) goto L_20CDA2C;
        this.<>1__state = -1;
        if (this.<>4__this == 0) {
            x19 = this.<>4__this;
            goto L_20CD9DC;
        }
        if (MEM64(this.<>4__this + 0x170) == 0) {
            x0 = MEM64(this.<>4__this + 0x170);
            x19 = this.<>4__this;
            goto L_20CD9E0;
        }
        t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.<>4__this + 0x170));
        local_20 = local_8;
        local_30 = local_18;
        MEM64(this + 0x48) = local_18;
        this.<>7__wrap1 = local_8;
        IL2CPP_WRITE_BARRIER((this + 0x38), 0);
        x19 = this.<>4__this;
        L_20CD904:
        this.<>1__state = -3;
        x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
        x22 = &slot(typeof(UnityEngine.Object));
        L_20CD91C:
        t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((this + 0x38));
        if ((t2 & 1) == 0) {
            x0 = this;
            goto L_20CD99C;
        }
        if (MEM64(this + 0x48) == 0) goto L_20CD9D4;
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x20 = MEM64(MEM64(this + 0x48) + 0x28);
            x23 = MEM64(this + 0x48);
            goto L_20CD950;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x20 = MEM64(MEM64(this + 0x48) + 0x28);
        x23 = MEM64(this + 0x48);
        L_20CD950:
        t3 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t3 & 1) == 0) {
            x0 = t3;
            goto L_20CD994;
        }
        if (MEM64(x23 + 0x28) == 0) {
            x0 = MEM64(x23 + 0x28);
            goto L_20CD9D8;
        }
        t4 = Pixelfactor.IP.Engine.Factions.Faction.GetEffectiveOpinionOrNull(MEM64(x23 + 0x28), x19);
        if ((t4 & 0xff) == 0) {
            x0 = t4;
            goto L_20CD994;
        }
        if (this.opinion > (t4 >> 32)) {
            x8 = this;
            goto L_20CD9B4;
        }
        x0 = t4;
        L_20CD994:
        goto L_20CD91C;
        L_20CD99C:
        Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionLessThan>d__221.<>m__Finally1(x0);
        this.<>7__wrap1 = 0;
        MEM64(this + 0x40) = 0;
        MEM64(this + 0x48) = 0;
        x0 = 0;
        goto L_20CDA30;
        L_20CD9B4:
        MEM64(x8 + 0x18) = MEM64(x23 + 0x28);
        IL2CPP_WRITE_BARRIER((x8 + 0x18), MEM64(x23 + 0x28));
        this.<>1__state = 1;
        x0 = 1;
        goto L_20CDA30;
        L_20CD9D4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_20CD9D8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_20CD9DC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_20CD9E0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_20CDA10;
        L_20CDA10:
        if (x1 != 1) goto L_20CDA5C;
        t5 = __cxa_begin_catch(x0);
        local_38 = MEM64(t5);
        t6 = __cxa_end_catch(t5);
        if (MEM64(t5) != 0) {
            x0 = t6;
            x19 = MEM64(t5);
            goto L_20CDA44;
        }
        L_20CDA2C:
        x0 = 0;
        L_20CDA30:
        return x0;
        L_20CDA44:
        il2cpp_helper_0xA53594(((sp + 0x38) + 8));
        il2cpp_helper_0xAF5570(x19);
        if (x19 != 0) goto L_20CDA60;
        L_20CDA5C:
        _Unwind_Resume(x0);
        L_20CDA60:
        if (this.<>1__state == 1) {
            x0 = this;
            goto L_20CDA78;
        }
        if (this.<>1__state != 3) goto L_20CDA7C;
        L_20CDA78:
        Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionLessThan>d__221.<>m__Finally1(this);
        L_20CDA7C:
        il2cpp_helper_0xAF5570(x19);
        il2cpp_helper_0x8B290C(x0);
    }

    // RVA: 0x20CDA88 Offset: 0x20CDA88
    private void <>m__Finally1()
    {
        if ((*(0x3B0BAB1) & 1) != 0) {
            x0 = this;
            x19 = this;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            goto L_20CDABC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
        *(0x3B0BAB1) = 1;
        x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
        L_20CDABC:
        this.<>1__state = -1;
        System.Collections.Generic.List.Enumerator<object>.Dispose((this + 0x38)); // tail call
        return;
    }

    // RVA: 0x20CDAD8 Offset: 0x20CDAD8
    private Faction System.Collections.Generic.IEnumerator<Pixelfactor.IP.Engine.Factions.Faction>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x20CDAE0 Offset: 0x20CDAE0
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionLessThan>d__221.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x20CDB20 Offset: 0x20CDB20
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x20CDB28 Offset: 0x20CDB28
    private IEnumerator<Faction> System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Factions.Faction>.GetEnumerator()
    {
        if ((*(0x3B0BAB2) & 1) != 0) {
            x19 = this;
            goto L_20CDB54;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionLessThan>d__221));
        *(0x3B0BAB2) = 1;
        L_20CDB54:
        if (this.<>1__state != 2) goto L_20CDB80;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_20CDB80;
        this.<>1__state = 0;
        x20 = this;
        goto L_20CDBC0;
        L_20CDB80:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionLessThan>d__221));
        if (x0 == 0) goto L_20CDBD8;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        MEM64(x0 + 0x28) = this.<>4__this;
        IL2CPP_WRITE_BARRIER((x0 + 0x28), this.<>4__this);
        x20 = x0;
        L_20CDBC0:
        MEM32(x20 + 0x30) = this.<>3__opinion;
        return x20;
        L_20CDBD8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20CDBDC Offset: 0x20CDBDC
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.Engine.Factions.Faction.<GetKnownFactionsWithOpinionLessThan>d__221.System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Factions.Faction>.GetEnumerator(this); // tail call
    }
}
