// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 949
// ============================================================================
private sealed class TestHelper.<GetSectorHostiles>d__17 : IEnumerable<Unit>, IEnumerable, IEnumerator<Unit>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private Unit <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x20
    private Sector sector; // 0x28
    public Sector <>3__sector; // 0x30
    private Faction localFaction; // 0x38
    public Faction <>3__localFaction; // 0x40
    private UnitType[] <>7__wrap1; // 0x48
    private int <>7__wrap2; // 0x50
    private List.Enumerator<Unit> <>7__wrap3; // 0x58

    // ---- Methods ----

    // RVA: 0x1EC2ADC Offset: 0x1EC2ADC
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x1EC3E38 Offset: 0x1EC3E38
    private void System.IDisposable.Dispose()
    {
        if (this.<>1__state == 1) goto L_1EC3E4C;
        if (this.<>1__state != 3) goto L_1EC3E50;
        L_1EC3E4C:
        Pixelfactor.IP.Testing.TestHelper.<GetSectorHostiles>d__17.<>m__Finally1(this); // tail call
        return;
        L_1EC3E50:
        return;
    }

    // RVA: 0x1EC3E54 Offset: 0x1EC3E54
    private bool MoveNext()
    {
        local_50 = x22;
        local_58 = this;
        if ((*(0x3B0A842) & 1) != 0) {
            x0 = this;
            x19 = this;
            x8 = *(0x3B0A842);
            goto L_1EC3EDC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Unit>()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT(metadata(Field$<PrivateImplementationDetails>.F5C26B880E1711334A1DA469A5652FD7E7D219EC077A79C3A17FDEBFB9D3647A));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitType[]));
        *(0x3B0A842) = 1;
        x8 = 1;
        L_1EC3EDC:
        local_40 = 0;
        local_48 = (sp + 0x58);
        if (this.<>1__state == 1) goto L_1EC3FF4;
        if (this.<>1__state != 0) goto L_1EC3F54;
        this.<>1__state = -1;
        il2cpp_helper_0xB0E9F0(typeof(Pixelfactor.IP.Engine.UnitType[]));
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(x0, metadata(Field$<PrivateImplementationDetails>.F5C26B880E1711334A1DA469A5652FD7E7D219EC077A79C3A17FDEBFB9D3647A));
        this.<>7__wrap1 = x0;
        IL2CPP_WRITE_BARRIER((this + 0x48), x0);
        this.<>7__wrap2 = 0;
        x10 = this;
        x19 = x0;
        x9 = 0;
        goto L_1EC3F5C;
        L_1EC3F54:
        x0 = 0;
        goto L_1EC40B4;
        L_1EC3F5C:
        if (this.<>7__wrap1 == 0) goto L_1EC40E4;
        if (x9 >= MEM32(this.<>7__wrap1 + 0x18)) {
            x8 = (this + 0x48);
            goto L_1EC40C8;
        }
        if (x9 >= MEM32(this.<>7__wrap1 + 0x18)) goto L_1EC40E0;
        if (this.sector == 0) {
            x0 = this.sector;
            goto L_1EC40E8;
        }
        t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(this.sector, MEM32((this.<>7__wrap1 + x9) + 0x20));
        if (t1 == 0) {
            x0 = t1;
            goto L_1EC4084;
        }
        if (MEM32(t1 + 0x20) < 1) {
            x0 = t1;
            goto L_1EC4084;
        }
        t2 = System.Linq.Enumerable.ToList<object>(t1);
        if (t2 == 0) {
            x0 = t2;
            goto L_1EC40EC;
        }
        t3 = System.Collections.Generic.List<object>.GetEnumerator(t2);
        local_20 = local_8;
        local_30 = local_18;
        MEM64(this + 0x68) = local_18;
        this.<>7__wrap3 = local_8;
        IL2CPP_WRITE_BARRIER((this + 0x58), 0);
        L_1EC3FF4:
        MEM32(x19 + 0x10) = -3;
        x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
        x22 = &slot(typeof(UnityEngine.Object));
        goto L_1EC405C;
        L_1EC4010:
        if (MEM64(x0 + 0x68) == 0) {
            x19 = MEM64(x0 + 0x68);
            goto L_1EC40DC;
        }
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x19 = MEM64(x0 + 0x68);
            x20 = MEM64(MEM64(x0 + 0x68) + 0x90);
            goto L_1EC402C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x19 = MEM64(x0 + 0x68);
        x20 = MEM64(MEM64(x0 + 0x68) + 0x90);
        L_1EC402C:
        t4 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t4 & 1) == 0) {
            x0 = t4;
            goto L_1EC4058;
        }
        t5 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(x19, this.localFaction);
        if ((t5 & 1) != 0) goto L_1EC4098;
        x0 = t5;
        L_1EC4058:
        L_1EC405C:
        t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((x19 + 0x58));
        if ((t6 & 1) != 0) {
            x0 = this;
            goto L_1EC4010;
        }
        Pixelfactor.IP.Testing.TestHelper.<GetSectorHostiles>d__17.<>m__Finally1(this);
        this.<>7__wrap3 = 0;
        MEM64(this + 0x60) = 0;
        MEM64(this + 0x68) = 0;
        L_1EC4084:
        this.<>7__wrap2 = (this.<>7__wrap2 + 1);
        x10 = this;
        x9 = (this.<>7__wrap2 + 1);
        goto L_1EC3F5C;
        L_1EC4098:
        this.<>2__current = x19;
        IL2CPP_WRITE_BARRIER((this + 0x18), x19);
        this.<>1__state = 1;
        x0 = 1;
        L_1EC40B4:
        return x0;
        L_1EC40C8:
        MEM64(x8) = 0;
        IL2CPP_WRITE_BARRIER(x8, 0);
        goto L_1EC3F54;
        L_1EC40DC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1EC40E0:
        il2cpp_helper_0xB0EBC8(x0);
        L_1EC40E4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1EC40E8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1EC40EC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_1EC4124;
        L_1EC4124:
        if (x1 != 1) goto L_1EC4158;
        t7 = __cxa_begin_catch(x0);
        local_40 = MEM64(t7);
        t8 = __cxa_end_catch(t7);
        if (MEM64(t7) == 0) goto L_1EC3F54;
        il2cpp_helper_0xA4CD74(((sp + 0x40) + 8));
        il2cpp_helper_0xAF5570(MEM64(t7));
        if (MEM64(t7) != 0) {
            x19 = MEM64(t7);
            goto L_1EC415C;
        }
        x19 = MEM64(t7);
        L_1EC4158:
        _Unwind_Resume(x0);
        L_1EC415C:
        if (this.<>1__state == 1) {
            x0 = this;
            goto L_1EC4174;
        }
        if (this.<>1__state != 3) goto L_1EC4178;
        L_1EC4174:
        Pixelfactor.IP.Testing.TestHelper.<GetSectorHostiles>d__17.<>m__Finally1(this);
        L_1EC4178:
        il2cpp_helper_0xAF5570(x19);
        il2cpp_helper_0x8B290C(x0);
    }

    // RVA: 0x1EC4184 Offset: 0x1EC4184
    private void <>m__Finally1()
    {
        if ((*(0x3B0A843) & 1) != 0) {
            x0 = this;
            x19 = this;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            goto L_1EC41B8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
        *(0x3B0A843) = 1;
        x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
        L_1EC41B8:
        this.<>1__state = -1;
        System.Collections.Generic.List.Enumerator<object>.Dispose((this + 0x58)); // tail call
        return;
    }

    // RVA: 0x1EC41D4 Offset: 0x1EC41D4
    private Unit System.Collections.Generic.IEnumerator<Pixelfactor.IP.Engine.Unit>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1EC41DC Offset: 0x1EC41DC
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Testing.TestHelper.<GetSectorHostiles>d__17.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1EC421C Offset: 0x1EC421C
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1EC4224 Offset: 0x1EC4224
    private IEnumerator<Unit> System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Unit>.GetEnumerator()
    {
        if ((*(0x3B0A844) & 1) != 0) {
            x19 = this;
            goto L_1EC4250;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.TestHelper.<GetSectorHostiles>d__17));
        *(0x3B0A844) = 1;
        L_1EC4250:
        if (this.<>1__state != 2) goto L_1EC427C;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_1EC427C;
        this.<>1__state = 0;
        x20 = this;
        goto L_1EC42AC;
        L_1EC427C:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Testing.TestHelper.<GetSectorHostiles>d__17));
        if (x0 == 0) goto L_1EC42DC;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        x20 = x0;
        L_1EC42AC:
        MEM64(x20 + 0x38) = this.<>3__localFaction;
        IL2CPP_WRITE_BARRIER((x20 + 0x38), this.<>3__localFaction);
        MEM64(x20 + 0x28) = this.<>3__sector;
        IL2CPP_WRITE_BARRIER((x20 + 0x28), this.<>3__sector);
        return x20;
        L_1EC42DC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1EC42E0 Offset: 0x1EC42E0
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.Testing.TestHelper.<GetSectorHostiles>d__17.System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Unit>.GetEnumerator(this); // tail call
    }
}
