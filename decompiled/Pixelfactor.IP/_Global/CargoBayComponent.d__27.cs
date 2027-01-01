// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2130
// ============================================================================
private sealed class CargoBayComponent.<get_Cargos>d__27 : IEnumerable<KeyValuePair<CargoClass, int>>, IEnumerable, IEnumerator<KeyValuePair<CargoClass, int>>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private KeyValuePair<CargoClass, int> <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x28
    public CargoBayComponent <>4__this; // 0x30
    private Dictionary.Enumerator<CargoClass, int> <>7__wrap1; // 0x38

    // ---- Methods ----

    // RVA: 0x211EBB8 Offset: 0x211EBB8
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x212033C Offset: 0x212033C
    private void System.IDisposable.Dispose()
    {
        if (this.<>1__state == 1) goto L_2120350;
        if (this.<>1__state != 3) goto L_2120354;
        L_2120350:
        Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<get_Cargos>d__27.<>m__Finally1(this); // tail call
        return;
        L_2120354:
        return;
    }

    // RVA: 0x2120358 Offset: 0x2120358
    private bool MoveNext()
    {
        local_70 = x20;
        local_78 = this;
        if ((*(0x3B0BD77) & 1) != 0) {
            x0 = this;
            x19 = this;
            x8 = *(0x3B0BD77);
            goto L_21203A0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>.GetEnumerator()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.get_Current()));
        *(0x3B0BD77) = 1;
        x8 = 1;
        L_21203A0:
        local_60 = 0;
        local_68 = (sp + 0x78);
        if (this.<>1__state == 1) goto L_2120418;
        if (this.<>1__state != 0) goto L_21204BC;
        this.<>1__state = -1;
        if (this.<>4__this == 0) goto L_2120480;
        if (MEM64(this.<>4__this + 0x20) == 0) {
            x0 = MEM64(this.<>4__this + 0x20);
            goto L_2120484;
        }
        t1 = System.Collections.Generic.Dictionary<object, int>.GetEnumerator(MEM64(this.<>4__this + 0x20));
        local_30 = local_8;
        local_38 = local_18;
        local_50 = local_28;
        MEM64(this + 0x58) = local_28;
        MEM64(this + 0x48) = local_18;
        this.<>7__wrap1 = local_8;
        IL2CPP_WRITE_BARRIER((this + 0x38), 0);
        L_2120418:
        this.<>1__state = -3;
        t2 = System.Collections.Generic.Dictionary.Enumerator<object, int>.MoveNext((this + 0x38));
        if ((t2 & 1) == 0) {
            x0 = this;
            goto L_2120460;
        }
        this.<>2__current = MEM64(this + 0x48);
        IL2CPP_WRITE_BARRIER((this + 0x18), 0);
        this.<>1__state = 1;
        x0 = 1;
        goto L_21204C0;
        L_2120460:
        Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<get_Cargos>d__27.<>m__Finally1(x0);
        MEM64(this + 0x58) = 0;
        MEM64(this + 0x48) = f0;
        this.<>7__wrap1 = f0;
        x0 = 0;
        goto L_21204C0;
        L_2120480:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_2120484:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_21204A0;
        L_21204A0:
        if (x1 != 1) goto L_21204E8;
        t3 = __cxa_begin_catch(x0);
        local_60 = MEM64(t3);
        t4 = __cxa_end_catch(t3);
        if (MEM64(t3) != 0) {
            x0 = t4;
            x19 = MEM64(t3);
            goto L_21204D0;
        }
        L_21204BC:
        x0 = 0;
        L_21204C0:
        return x0;
        L_21204D0:
        il2cpp_helper_0xA54180(((sp + 0x60) + 8));
        il2cpp_helper_0xAF5570(x19);
        if (x19 != 0) goto L_21204EC;
        L_21204E8:
        _Unwind_Resume(x0);
        L_21204EC:
        if (this.<>1__state == 1) {
            x0 = this;
            goto L_2120504;
        }
        if (this.<>1__state != 3) goto L_2120508;
        L_2120504:
        Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<get_Cargos>d__27.<>m__Finally1(this);
        L_2120508:
        il2cpp_helper_0xAF5570(x19);
        il2cpp_helper_0x8B290C(x0);
    }

    // RVA: 0x2120514 Offset: 0x2120514
    private void <>m__Finally1()
    {
        if ((*(0x3B0BD78) & 1) != 0) {
            x0 = this;
            x19 = this;
            x20 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.Dispose()));
            goto L_2120548;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.Dispose()));
        *(0x3B0BD78) = 1;
        x20 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.Dispose()));
        L_2120548:
        this.<>1__state = -1;
        System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose((this + 0x38)); // tail call
        return;
    }

    // RVA: 0x2120564 Offset: 0x2120564
    private KeyValuePair<CargoClass, int> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<Pixelfactor.IP.Engine.CargoClass,System.Int32>>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x2120570 Offset: 0x2120570
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<get_Cargos>d__27.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x21205B0 Offset: 0x21205B0
    private object System.Collections.IEnumerator.get_Current()
    {
        if ((*(0x3B0BD79) & 1) != 0) {
            x19 = this;
            x20 = &slot(typeof(System.Collections.Generic.KeyValuePair<CargoClass, int>));
            goto L_21205E8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.KeyValuePair<CargoClass, int>));
        *(0x3B0BD79) = 1;
        x20 = &slot(typeof(System.Collections.Generic.KeyValuePair<CargoClass, int>));
        L_21205E8:
        local_0 = this.<>2__current;
        il2cpp_helper_0xB0EA88(MEM64(x20));
        return x0;
    }

    // RVA: 0x212060C Offset: 0x212060C
    private IEnumerator<KeyValuePair<CargoClass, int>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<Pixelfactor.IP.Engine.CargoClass,System.Int32>>.GetEnumerator()
    {
        if ((*(0x3B0BD7A) & 1) != 0) {
            x19 = this;
            goto L_2120638;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<get_Cargos>d__27));
        *(0x3B0BD7A) = 1;
        L_2120638:
        if (this.<>1__state != 2) goto L_2120660;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_2120660;
        this.<>1__state = 0;
        goto L_21206A4;
        L_2120660:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<get_Cargos>d__27));
        if (x0 == 0) goto L_21206B4;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x28) = t2;
        MEM64(x0 + 0x30) = this.<>4__this;
        IL2CPP_WRITE_BARRIER((x0 + 0x30), this.<>4__this);
        x19 = x0;
        L_21206A4:
        return x19;
        L_21206B4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21206B8 Offset: 0x21206B8
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<get_Cargos>d__27.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<Pixelfactor.IP.Engine.CargoClass,System.Int32>>.GetEnumerator(this); // tail call
    }
}
