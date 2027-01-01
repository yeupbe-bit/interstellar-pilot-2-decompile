// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1917
// ============================================================================
private sealed class Faction.<GetFactionsWithNeutrality>d__220 : IEnumerable<Faction>, IEnumerable, IEnumerator<Faction>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private Faction <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x20
    public Faction <>4__this; // 0x28
    private Neutrality neutrality; // 0x30
    public Neutrality <>3__neutrality; // 0x34
    private List.Enumerator<FactionAttitude> <>7__wrap1; // 0x38

    // ---- Methods ----

    // RVA: 0x20C6E14 Offset: 0x20C6E14
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x20CD4C4 Offset: 0x20CD4C4
    private void System.IDisposable.Dispose()
    {
        if (this.<>1__state == 1) goto L_20CD4D8;
        if (this.<>1__state != 3) goto L_20CD4DC;
        L_20CD4D8:
        Pixelfactor.IP.Engine.Factions.Faction.<GetFactionsWithNeutrality>d__220.<>m__Finally1(this); // tail call
        return;
        L_20CD4DC:
        return;
    }

    // RVA: 0x20CD4E0 Offset: 0x20CD4E0
    private bool MoveNext()
    {
        local_50 = x20;
        local_58 = this;
        if ((*(0x3B0BAAD) & 1) != 0) {
            x0 = this;
            x19 = this;
            x8 = *(0x3B0BAAD);
            goto L_20CD528;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.get_Current()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.GetEnumerator()));
        *(0x3B0BAAD) = 1;
        x8 = 1;
        L_20CD528:
        local_40 = 0;
        local_48 = (sp + 0x58);
        if (this.<>1__state == 1) goto L_20CD598;
        if (this.<>1__state != 0) goto L_20CD654;
        this.<>1__state = -1;
        if (this.<>4__this == 0) goto L_20CD614;
        if (MEM64(this.<>4__this + 0x170) == 0) {
            x0 = MEM64(this.<>4__this + 0x170);
            goto L_20CD618;
        }
        t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.<>4__this + 0x170));
        local_20 = local_8;
        local_30 = local_18;
        MEM64(this + 0x48) = local_18;
        this.<>7__wrap1 = local_8;
        IL2CPP_WRITE_BARRIER((this + 0x38), 0);
        L_20CD598:
        this.<>1__state = -3;
        x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
        L_20CD5A8:
        t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((this + 0x38));
        if ((t2 & 1) == 0) goto L_20CD5F4;
        if (MEM64(this + 0x48) == 0) {
            x0 = t2;
            goto L_20CD610;
        }
        if (MEM32(MEM64(this + 0x48) + 0x18) != this.neutrality) {
            x0 = t2;
            goto L_20CD5A8;
        }
        this.<>2__current = MEM64(MEM64(this + 0x48) + 0x28);
        IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(this + 0x48) + 0x28));
        this.<>1__state = 1;
        x0 = 1;
        goto L_20CD658;
        L_20CD5F4:
        Pixelfactor.IP.Engine.Factions.Faction.<GetFactionsWithNeutrality>d__220.<>m__Finally1(x19);
        this.<>7__wrap1 = 0;
        MEM64(this + 0x40) = 0;
        MEM64(this + 0x48) = 0;
        x0 = 0;
        goto L_20CD658;
        L_20CD610:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_20CD614:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_20CD618:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_20CD638;
        L_20CD638:
        if (x1 != 1) goto L_20CD680;
        t3 = __cxa_begin_catch(x0);
        local_40 = MEM64(t3);
        t4 = __cxa_end_catch(t3);
        if (MEM64(t3) != 0) {
            x0 = t4;
            x19 = MEM64(t3);
            goto L_20CD668;
        }
        L_20CD654:
        x0 = 0;
        L_20CD658:
        return x0;
        L_20CD668:
        il2cpp_helper_0xA53574(((sp + 0x40) + 8));
        il2cpp_helper_0xAF5570(x19);
        if (x19 != 0) goto L_20CD684;
        L_20CD680:
        _Unwind_Resume(x0);
        L_20CD684:
        if (this.<>1__state == 1) {
            x0 = this;
            goto L_20CD69C;
        }
        if (this.<>1__state != 3) goto L_20CD6A0;
        L_20CD69C:
        Pixelfactor.IP.Engine.Factions.Faction.<GetFactionsWithNeutrality>d__220.<>m__Finally1(this);
        L_20CD6A0:
        il2cpp_helper_0xAF5570(x19);
        il2cpp_helper_0x8B290C(x0);
    }

    // RVA: 0x20CD6AC Offset: 0x20CD6AC
    private void <>m__Finally1()
    {
        if ((*(0x3B0BAAE) & 1) != 0) {
            x0 = this;
            x19 = this;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            goto L_20CD6E0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
        *(0x3B0BAAE) = 1;
        x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
        L_20CD6E0:
        this.<>1__state = -1;
        System.Collections.Generic.List.Enumerator<object>.Dispose((this + 0x38)); // tail call
        return;
    }

    // RVA: 0x20CD6FC Offset: 0x20CD6FC
    private Faction System.Collections.Generic.IEnumerator<Pixelfactor.IP.Engine.Factions.Faction>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x20CD704 Offset: 0x20CD704
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.Factions.Faction.<GetFactionsWithNeutrality>d__220.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x20CD744 Offset: 0x20CD744
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x20CD74C Offset: 0x20CD74C
    private IEnumerator<Faction> System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Factions.Faction>.GetEnumerator()
    {
        if ((*(0x3B0BAAF) & 1) != 0) {
            x19 = this;
            goto L_20CD778;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction.<GetFactionsWithNeutrality>d__220));
        *(0x3B0BAAF) = 1;
        L_20CD778:
        if (this.<>1__state != 2) goto L_20CD7A4;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_20CD7A4;
        this.<>1__state = 0;
        x20 = this;
        goto L_20CD7E4;
        L_20CD7A4:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.Faction.<GetFactionsWithNeutrality>d__220));
        if (x0 == 0) goto L_20CD7FC;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        MEM64(x0 + 0x28) = this.<>4__this;
        IL2CPP_WRITE_BARRIER((x0 + 0x28), this.<>4__this);
        x20 = x0;
        L_20CD7E4:
        MEM32(x20 + 0x30) = this.<>3__neutrality;
        return x20;
        L_20CD7FC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20CD800 Offset: 0x20CD800
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.Engine.Factions.Faction.<GetFactionsWithNeutrality>d__220.System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Factions.Faction>.GetEnumerator(this); // tail call
    }
}
