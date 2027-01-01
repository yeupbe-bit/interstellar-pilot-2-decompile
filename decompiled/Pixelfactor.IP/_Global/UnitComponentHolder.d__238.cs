// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1204
// ============================================================================
private sealed class UnitComponentHolder.<YieldAllCompatibleAmmoCargoClasses>d__238 : IEnumerable<CargoClass>, IEnumerable, IEnumerator<CargoClass>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private CargoClass <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x20
    public UnitComponentHolder <>4__this; // 0x28
    private List.Enumerator<TurretComponent> <>7__wrap1; // 0x30
    private List.Enumerator<ProjectileClass> <>7__wrap2; // 0x48

    // ---- Methods ----

    // RVA: 0x1F57AB0 Offset: 0x1F57AB0
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x1F5A5D4 Offset: 0x1F5A5D4
    private void System.IDisposable.Dispose()
    {
        if ((this.<>1__state & 0xfffffffe) != 4) {
            x19 = this;
            x8 = this.<>1__state;
            goto L_1F5A604;
        }
        if (this.<>1__state == 1) goto L_1F5A60C;
        if (this.<>1__state == 4) goto L_1F5A60C;
        goto L_1F5A614;
        L_1F5A604:
        if (x8 != 1) goto L_1F5A64C;
        L_1F5A60C:
        Pixelfactor.IP.Engine.UnitComponentHolder.<YieldAllCompatibleAmmoCargoClasses>d__238.<>m__Finally2(this);
        L_1F5A614:
        Pixelfactor.IP.Engine.UnitComponentHolder.<YieldAllCompatibleAmmoCargoClasses>d__238.<>m__Finally1(this); // tail call
        return;
        L_1F5A64C:
        return;
    }

    // RVA: 0x1F5A68C Offset: 0x1F5A68C
    private bool MoveNext()
    {
        local_50 = x22;
        local_58 = this;
        if ((*(0x3B0ADF5) & 1) != 0) {
            x0 = this;
            x19 = this;
            x8 = *(0x3B0ADF5);
            goto L_1F5A714;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.get_Current()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.GetEnumerator()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
        *(0x3B0ADF5) = 1;
        x8 = 1;
        L_1F5A714:
        local_40 = 0;
        local_48 = (sp + 0x58);
        if (this.<>1__state == 1) goto L_1F5A85C;
        if (this.<>1__state != 0) goto L_1F5A7A8;
        this.<>1__state = -1;
        if (this.<>4__this == 0) goto L_1F5A790;
        if (MEM64(this.<>4__this + 0x178) == 0) {
            x0 = MEM64(this.<>4__this + 0x178);
            goto L_1F5A794;
        }
        t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.<>4__this + 0x178));
        local_20 = local_8;
        local_30 = local_18;
        MEM64(this + 0x40) = local_18;
        this.<>7__wrap1 = local_8;
        IL2CPP_WRITE_BARRIER((this + 0x30), 0);
        this.<>1__state = -3;
        x0 = this;
        goto L_1F5A7B0;
        L_1F5A790:
        IL2CPP_THROW_NULL_REFERENCE(this);
        L_1F5A794:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_1F5A954;
        L_1F5A7A8:
        x0 = 0;
        goto L_1F5A90C;
        L_1F5A7B0:
        x19 = &slot(methodof(System.Collections.Generic.List<ProjectileClass>.GetEnumerator()));
        x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
        x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
        L_1F5A7C8:
        t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((x0 + 0x30));
        if ((t2 & 1) == 0) {
            x0 = this;
            goto L_1F5A8C4;
        }
        if (MEM64(this + 0x40) == 0) goto L_1F5A7C8;
        if (MEM8(MEM64(MEM64(this + 0x40)) + 0x12C) < MEM8(MEM64(x21) + 0x12C)) goto L_1F5A7C8;
        if (MEM64((MEM64(MEM64(MEM64(this + 0x40)) + 0xC8) + MEM8(MEM64(x21) + 0x12C)) - 0x8) != MEM64(x21)) goto L_1F5A7C8;
        if (MEM64(MEM64(this + 0x40) + 0x88) == 0) goto L_1F5A928;
        if (MEM64(MEM64(MEM64(this + 0x40) + 0x88) + 0x108) == 0) {
            x0 = MEM64(MEM64(MEM64(this + 0x40) + 0x88) + 0x108);
            goto L_1F5A924;
        }
        t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(this + 0x40) + 0x88) + 0x108));
        local_20 = local_8;
        local_30 = local_18;
        MEM64(this + 0x58) = local_18;
        this.<>7__wrap2 = local_8;
        IL2CPP_WRITE_BARRIER((this + 0x48), 0);
        L_1F5A85C:
        MEM32(x19 + 0x10) = -4;
        x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.MoveNext()));
        x21 = &slot(typeof(UnityEngine.Object));
        L_1F5A874:
        t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((x19 + 0x48));
        if ((t4 & 1) == 0) {
            x0 = this;
            goto L_1F5A8DC;
        }
        if (MEM64(this + 0x58) == 0) goto L_1F5A920;
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x19 = MEM64(MEM64(this + 0x58) + 0x38);
            x22 = MEM64(this + 0x58);
            goto L_1F5A8A8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x19 = MEM64(MEM64(this + 0x58) + 0x38);
        x22 = MEM64(this + 0x58);
        L_1F5A8A8:
        t5 = UnityEngine.Object.op_Inequality(x19, 0);
        if ((t5 & 1) != 0) goto L_1F5A8F0;
        x0 = t5;
        goto L_1F5A874;
        L_1F5A8C4:
        Pixelfactor.IP.Engine.UnitComponentHolder.<YieldAllCompatibleAmmoCargoClasses>d__238.<>m__Finally1(x0);
        this.<>7__wrap1 = 0;
        MEM64(this + 0x38) = 0;
        MEM64(this + 0x40) = 0;
        x0 = 0;
        goto L_1F5A90C;
        L_1F5A8DC:
        Pixelfactor.IP.Engine.UnitComponentHolder.<YieldAllCompatibleAmmoCargoClasses>d__238.<>m__Finally2(x0);
        this.<>7__wrap2 = 0;
        MEM64(this + 0x50) = 0;
        MEM64(this + 0x58) = 0;
        x0 = this;
        goto L_1F5A7B0;
        L_1F5A8F0:
        this.<>2__current = MEM64(x22 + 0x38);
        IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(x22 + 0x38));
        this.<>1__state = 1;
        x0 = 1;
        L_1F5A90C:
        return x0;
        L_1F5A920:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1F5A924:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_1F5A928:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_1F5A954;
        L_1F5A954:
        if (x1 != 1) goto L_1F5A988;
        t6 = __cxa_begin_catch(x0);
        local_40 = MEM64(t6);
        t7 = __cxa_end_catch(t6);
        if (MEM64(t6) == 0) goto L_1F5A7A8;
        il2cpp_helper_0xA50794(((sp + 0x40) + 8));
        il2cpp_helper_0xAF5570(MEM64(t6));
        if (MEM64(t6) != 0) {
            x19 = MEM64(t6);
            goto L_1F5A98C;
        }
        x19 = MEM64(t6);
        L_1F5A988:
        _Unwind_Resume(x0);
        L_1F5A98C:
        Pixelfactor.IP.Engine.UnitComponentHolder.<YieldAllCompatibleAmmoCargoClasses>d__238.System.IDisposable.Dispose(this);
        il2cpp_helper_0xAF5570(x19);
        il2cpp_helper_0x8B290C(x0);
    }

    // RVA: 0x1F5A9F0 Offset: 0x1F5A9F0
    private void <>m__Finally1()
    {
        if ((*(0x3B0ADF6) & 1) != 0) {
            x0 = this;
            x19 = this;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            goto L_1F5AA24;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
        *(0x3B0ADF6) = 1;
        x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
        L_1F5AA24:
        this.<>1__state = -1;
        System.Collections.Generic.List.Enumerator<object>.Dispose((this + 0x30)); // tail call
        return;
    }

    // RVA: 0x1F5A9A0 Offset: 0x1F5A9A0
    private void <>m__Finally2()
    {
        if ((*(0x3B0ADF7) & 1) != 0) {
            x0 = this;
            x19 = this;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.Dispose()));
            goto L_1F5A9D4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.Dispose()));
        *(0x3B0ADF7) = 1;
        x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.Dispose()));
        L_1F5A9D4:
        this.<>1__state = -3;
        System.Collections.Generic.List.Enumerator<object>.Dispose((this + 0x48)); // tail call
        return;
    }

    // RVA: 0x1F5AA40 Offset: 0x1F5AA40
    private CargoClass System.Collections.Generic.IEnumerator<Pixelfactor.IP.Engine.CargoClass>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1F5AA48 Offset: 0x1F5AA48
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.UnitComponentHolder.<YieldAllCompatibleAmmoCargoClasses>d__238.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x1F5AA88 Offset: 0x1F5AA88
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x1F5AA90 Offset: 0x1F5AA90
    private IEnumerator<CargoClass> System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.CargoClass>.GetEnumerator()
    {
        if ((*(0x3B0ADF8) & 1) != 0) {
            x19 = this;
            goto L_1F5AABC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponentHolder.<YieldAllCompatibleAmmoCargoClasses>d__238));
        *(0x3B0ADF8) = 1;
        L_1F5AABC:
        if (this.<>1__state != 2) goto L_1F5AAE4;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_1F5AAE4;
        this.<>1__state = 0;
        goto L_1F5AB28;
        L_1F5AAE4:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.UnitComponentHolder.<YieldAllCompatibleAmmoCargoClasses>d__238));
        if (x0 == 0) goto L_1F5AB38;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        MEM64(x0 + 0x28) = this.<>4__this;
        IL2CPP_WRITE_BARRIER((x0 + 0x28), this.<>4__this);
        x19 = x0;
        L_1F5AB28:
        return x19;
        L_1F5AB38:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F5AB3C Offset: 0x1F5AB3C
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.Engine.UnitComponentHolder.<YieldAllCompatibleAmmoCargoClasses>d__238.System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.CargoClass>.GetEnumerator(this); // tail call
    }
}
