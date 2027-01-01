// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1130
// ============================================================================
private sealed class SectorExtensions.<GetMajorBanditStations>d__34 : IEnumerable<Unit>, IEnumerable, IEnumerator<Unit>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private Unit <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x20
    private Sector sector; // 0x28
    public Sector <>3__sector; // 0x30
    private HashSet.Enumerator<Unit> <>7__wrap1; // 0x38

    // ---- Methods ----

    // RVA: 0x1F2C540 Offset: 0x1F2C540
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x1F2C754 Offset: 0x1F2C754
    private void System.IDisposable.Dispose()
    {
        if (this.<>1__state == 1) goto L_1F2C768;
        if (this.<>1__state != 3) goto L_1F2C76C;
        L_1F2C768:
        Pixelfactor.IP.Engine.SectorExtensions.<GetMajorBanditStations>d__34.<>m__Finally1(this); // tail call
        return;
        L_1F2C76C:
        return;
    }

    // RVA: 0x1F2C770 Offset: 0x1F2C770
    private bool MoveNext()
    {
        local_50 = x22;
        local_58 = this;
        if ((*(0x3B0AC1D) & 1) != 0) {
            x0 = this;
            x19 = this;
            x8 = *(0x3B0AC1D);
            goto L_1F2C7C8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        *(0x3B0AC1D) = 1;
        x8 = 1;
        L_1F2C7C8:
        local_40 = 0;
        local_48 = (sp + 0x58);
        if (this.<>1__state == 1) goto L_1F2C83C;
        if (this.<>1__state != 0) goto L_1F2C910;
        this.<>1__state = -1;
        if (this.sector == 0) {
            x0 = this.sector;
            goto L_1F2C8D0;
        }
        t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(this.sector, 2);
        if (t1 == 0) {
            x0 = t1;
            goto L_1F2C914;
        }
        t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
        local_20 = local_8;
        local_30 = local_18;
        MEM64(this + 0x48) = local_18;
        this.<>7__wrap1 = local_8;
        IL2CPP_WRITE_BARRIER((this + 0x38), 0);
        L_1F2C83C:
        this.<>1__state = -3;
        x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
        x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        L_1F2C854:
        t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((this + 0x38));
        if ((t3 & 1) == 0) {
            x0 = this;
            goto L_1F2C8B8;
        }
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x20 = MEM64(this + 0x48);
            goto L_1F2C884;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x20 = MEM64(this + 0x48);
        L_1F2C884:
        t4 = Pixelfactor.IP.Engine.UnitExtensions.IsMajorBanditStation(x20);
        if ((t4 & 1) == 0) {
            x0 = t4;
            goto L_1F2C854;
        }
        this.<>2__current = x20;
        IL2CPP_WRITE_BARRIER((this + 0x18), x20);
        this.<>1__state = 1;
        x0 = 1;
        goto L_1F2C914;
        L_1F2C8B8:
        Pixelfactor.IP.Engine.SectorExtensions.<GetMajorBanditStations>d__34.<>m__Finally1(x0);
        this.<>7__wrap1 = 0;
        MEM64(this + 0x40) = 0;
        MEM64(this + 0x48) = 0;
        x0 = 0;
        goto L_1F2C914;
        L_1F2C8D0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_1F2C8F4;
        L_1F2C8F4:
        if (x1 != 1) goto L_1F2C940;
        t5 = __cxa_begin_catch(x0);
        local_40 = MEM64(t5);
        t6 = __cxa_end_catch(t5);
        if (MEM64(t5) != 0) {
            x0 = t6;
            x19 = MEM64(t5);
            goto L_1F2C928;
        }
        L_1F2C910:
        x0 = 0;
        L_1F2C914:
        return x0;
        L_1F2C928:
        il2cpp_helper_0xA4FA98(((sp + 0x40) + 8));
        il2cpp_helper_0xAF5570(x19);
        if (x19 != 0) goto L_1F2C944;
        L_1F2C940:
        _Unwind_Resume(x0);
        L_1F2C944:
        if (this.<>1__state == 1) {
            x0 = this;
            goto L_1F2C95C;
        }
        if (this.<>1__state != 3) goto L_1F2C960;
        L_1F2C95C:
        Pixelfactor.IP.Engine.SectorExtensions.<GetMajorBanditStations>d__34.<>m__Finally1(this);
        L_1F2C960:
        il2cpp_helper_0xAF5570(x19);
        il2cpp_helper_0x8B290C(x0);
    }

    // RVA: 0x1F2C96C Offset: 0x1F2C96C
    private void <>m__Finally1()
    {
        if ((*(0x3B0AC1E) & 1) != 0) {
            x0 = this;
            x19 = this;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            goto L_1F2C9A0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
        *(0x3B0AC1E) = 1;
        x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
        L_1F2C9A0:
        this.<>1__state = -1;
        System.Collections.Generic.HashSet.Enumerator<object>.Dispose((this + 0x38)); // tail call
        return;
    }

    // RVA: 0x1F2C9BC Offset: 0x1F2C9BC
    private Unit System.Collections.Generic.IEnumerator<Pixelfactor.IP.Engine.Unit>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1F2C9C4 Offset: 0x1F2C9C4
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.SectorExtensions.<GetMajorBanditStations>d__34.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F2CA04 Offset: 0x1F2CA04
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1F2CA0C Offset: 0x1F2CA0C
    private IEnumerator<Unit> System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Unit>.GetEnumerator()
    {
        if ((*(0x3B0AC1F) & 1) != 0) {
            x19 = this;
            goto L_1F2CA38;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorExtensions.<GetMajorBanditStations>d__34));
        *(0x3B0AC1F) = 1;
        L_1F2CA38:
        if (this.<>1__state != 2) goto L_1F2CA64;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_1F2CA64;
        this.<>1__state = 0;
        x20 = this;
        goto L_1F2CA94;
        L_1F2CA64:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.SectorExtensions.<GetMajorBanditStations>d__34));
        if (x0 == 0) goto L_1F2CAB4;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        x20 = x0;
        L_1F2CA94:
        MEM64(x20 + 0x28) = this.<>3__sector;
        IL2CPP_WRITE_BARRIER((x20 + 0x28), this.<>3__sector);
        return x20;
        L_1F2CAB4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F2CAB8 Offset: 0x1F2CAB8
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.Engine.SectorExtensions.<GetMajorBanditStations>d__34.System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Unit>.GetEnumerator(this); // tail call
    }
}
