// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1973
// ============================================================================
private sealed class FactionIntel.<GetUndiscoveredUnitsInScene>d__35 : IEnumerable<Unit>, IEnumerable, IEnumerator<Unit>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private Unit <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x20
    private Sector sector; // 0x28
    public Sector <>3__sector; // 0x30
    public FactionIntel <>4__this; // 0x38
    private UnitType[] <>7__wrap1; // 0x40
    private int <>7__wrap2; // 0x48
    private HashSet.Enumerator<Unit> <>7__wrap3; // 0x50

    // ---- Methods ----

    // RVA: 0x20F469C Offset: 0x20F469C
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x20F89C0 Offset: 0x20F89C0
    private void System.IDisposable.Dispose()
    {
        if (this.<>1__state == 1) goto L_20F89D4;
        if (this.<>1__state != 3) goto L_20F89D8;
        L_20F89D4:
        Pixelfactor.IP.Engine.Factions.FactionIntel.<GetUndiscoveredUnitsInScene>d__35.<>m__Finally1(this); // tail call
        return;
        L_20F89D8:
        return;
    }

    // RVA: 0x20F89DC Offset: 0x20F89DC
    private bool MoveNext()
    {
        local_50 = x22;
        local_58 = this;
        if ((*(0x3B0BC21) & 1) != 0) {
            x0 = this;
            x20 = this;
            x8 = *(0x3B0BC21);
            goto L_20F8A34;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
        *(0x3B0BC21) = 1;
        x8 = 1;
        L_20F8A34:
        local_40 = 0;
        local_48 = (sp + 0x58);
        if (this.<>1__state == 1) {
            x19 = this.<>4__this;
            goto L_20F8B70;
        }
        if (this.<>1__state != 0) goto L_20F8ADC;
        this.<>1__state = -1;
        if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
            x19 = this.<>4__this;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_20F8A70;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
        x19 = this.<>4__this;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_20F8A70:
        if (*(0x3B067FB) != 0) goto L_20F8A90;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_20F8A90:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x0 = MEM64(x21);
            goto L_20F8AA4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x0 = MEM64(x21);
        L_20F8AA4:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20F8AD0;
        this.<>7__wrap1 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xC8);
        IL2CPP_WRITE_BARRIER((this + 0x40), MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xC8));
        this.<>7__wrap2 = 0;
        x8 = this;
        x9 = 0;
        goto L_20F8AE4;
        L_20F8AD0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_20F8C74;
        L_20F8ADC:
        x0 = 0;
        goto L_20F8C08;
        L_20F8AE4:
        if (MEM64(x8 + 0x40) == 0) goto L_20F8C3C;
        if (x9 >= MEM32(MEM64(x8 + 0x40) + 0x18)) {
            x8 = (x8 + 0x40);
            goto L_20F8C1C;
        }
        if (x9 >= MEM32(MEM64(x8 + 0x40) + 0x18)) goto L_20F8C38;
        t1 = Pixelfactor.IP.Engine.Unit.UnitTypeIsDiscoverable(MEM32((MEM64(x8 + 0x40) + x9) + 0x20));
        if ((t1 & 1) == 0) {
            x0 = t1;
            goto L_20F8BD8;
        }
        if (this.sector == 0) {
            x0 = this.sector;
            goto L_20F8C40;
        }
        t2 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(this.sector, MEM32((MEM64(x8 + 0x40) + x9) + 0x20));
        if (t2 == 0) {
            x0 = t2;
            goto L_20F8BD8;
        }
        t3 = System.Collections.Generic.HashSet<object>.GetEnumerator(t2);
        local_20 = local_8;
        local_30 = local_18;
        MEM64(this + 0x60) = local_18;
        this.<>7__wrap3 = local_8;
        IL2CPP_WRITE_BARRIER((this + 0x50), 0);
        x20 = MEM32((MEM64(x8 + 0x40) + x9) + 0x20);
        L_20F8B70:
        MEM32(x20 + 0x10) = -3;
        x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
        goto L_20F8BB0;
        L_20F8B84:
        if (MEM64(x20 + 0x60) == 0) goto L_20F8C30;
        if (MEM8(MEM64(x20 + 0x60) + 0x30) == 0) goto L_20F8BB0;
        if (x19 == 0) goto L_20F8C34;
        t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredOrOwned(x19, MEM64(x20 + 0x60), 0);
        if ((t4 & 1) == 0) {
            x21 = MEM64(x20 + 0x60);
            goto L_20F8BEC;
        }
        x0 = t4;
        L_20F8BB0:
        t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((x20 + 0x50));
        if ((t5 & 1) != 0) {
            x0 = t5;
            goto L_20F8B84;
        }
        Pixelfactor.IP.Engine.Factions.FactionIntel.<GetUndiscoveredUnitsInScene>d__35.<>m__Finally1(x20);
        this.<>7__wrap3 = 0;
        MEM64(this + 0x58) = 0;
        MEM64(this + 0x60) = 0;
        L_20F8BD8:
        this.<>7__wrap2 = (this.<>7__wrap2 + 1);
        x8 = this;
        x9 = (this.<>7__wrap2 + 1);
        goto L_20F8AE4;
        L_20F8BEC:
        this.<>2__current = x21;
        IL2CPP_WRITE_BARRIER((this + 0x18), x21);
        this.<>1__state = 1;
        x0 = 1;
        L_20F8C08:
        return x0;
        L_20F8C1C:
        MEM64(x8) = 0;
        IL2CPP_WRITE_BARRIER(x8, 0);
        goto L_20F8ADC;
        L_20F8C30:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_20F8C34:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_20F8C38:
        il2cpp_helper_0xB0EBC8(x0);
        L_20F8C3C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_20F8C40:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_20F8C74;
        L_20F8C74:
        if (x1 != 1) goto L_20F8CA8;
        t6 = __cxa_begin_catch(x0);
        local_40 = MEM64(t6);
        t7 = __cxa_end_catch(t6);
        if (MEM64(t6) == 0) goto L_20F8ADC;
        il2cpp_helper_0xA53930(((sp + 0x40) + 8));
        il2cpp_helper_0xAF5570(MEM64(t6));
        if (MEM64(t6) != 0) {
            x19 = MEM64(t6);
            goto L_20F8CAC;
        }
        x19 = MEM64(t6);
        L_20F8CA8:
        _Unwind_Resume(x0);
        L_20F8CAC:
        if (this.<>1__state == 1) {
            x0 = this;
            goto L_20F8CC4;
        }
        if (this.<>1__state != 3) goto L_20F8CC8;
        L_20F8CC4:
        Pixelfactor.IP.Engine.Factions.FactionIntel.<GetUndiscoveredUnitsInScene>d__35.<>m__Finally1(this);
        L_20F8CC8:
        il2cpp_helper_0xAF5570(x19);
        il2cpp_helper_0x8B290C(x0);
    }

    // RVA: 0x20F8CD4 Offset: 0x20F8CD4
    private void <>m__Finally1()
    {
        if ((*(0x3B0BC22) & 1) != 0) {
            x0 = this;
            x19 = this;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            goto L_20F8D08;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
        *(0x3B0BC22) = 1;
        x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
        L_20F8D08:
        this.<>1__state = -1;
        System.Collections.Generic.HashSet.Enumerator<object>.Dispose((this + 0x50)); // tail call
        return;
    }

    // RVA: 0x20F8D24 Offset: 0x20F8D24
    private Unit System.Collections.Generic.IEnumerator<Pixelfactor.IP.Engine.Unit>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x20F8D2C Offset: 0x20F8D2C
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.Factions.FactionIntel.<GetUndiscoveredUnitsInScene>d__35.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x20F8D6C Offset: 0x20F8D6C
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x20F8D74 Offset: 0x20F8D74
    private IEnumerator<Unit> System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Unit>.GetEnumerator()
    {
        if ((*(0x3B0BC23) & 1) != 0) {
            x19 = this;
            goto L_20F8DA0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<GetUndiscoveredUnitsInScene>d__35));
        *(0x3B0BC23) = 1;
        L_20F8DA0:
        if (this.<>1__state != 2) goto L_20F8DCC;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_20F8DCC;
        this.<>1__state = 0;
        x20 = this;
        goto L_20F8E0C;
        L_20F8DCC:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<GetUndiscoveredUnitsInScene>d__35));
        if (x0 == 0) goto L_20F8E2C;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        MEM64(x0 + 0x38) = this.<>4__this;
        IL2CPP_WRITE_BARRIER((x0 + 0x38), this.<>4__this);
        x20 = x0;
        L_20F8E0C:
        MEM64(x20 + 0x28) = this.<>3__sector;
        IL2CPP_WRITE_BARRIER((x20 + 0x28), this.<>3__sector);
        return x20;
        L_20F8E2C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20F8E30 Offset: 0x20F8E30
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.Engine.Factions.FactionIntel.<GetUndiscoveredUnitsInScene>d__35.System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Unit>.GetEnumerator(this); // tail call
    }
}
