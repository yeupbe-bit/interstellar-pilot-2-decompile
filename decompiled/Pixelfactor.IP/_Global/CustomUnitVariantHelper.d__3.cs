// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2115
// ============================================================================
private sealed class CustomUnitVariantHelper.<GetAllComponentClasses>d__3 : IEnumerable<ComponentClass>, IEnumerable, IEnumerator<ComponentClass>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private ComponentClass <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x20
    private CustomUnitVariant customUnitVariant; // 0x28
    public CustomUnitVariant <>3__customUnitVariant; // 0x30
    private ComponentBay[] <>7__wrap1; // 0x38
    private int <>7__wrap2; // 0x40

    // ---- Methods ----

    // RVA: 0x2119A3C Offset: 0x2119A3C
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x211B9B4 Offset: 0x211B9B4
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // RVA: 0x211B9B8 Offset: 0x211B9B8
    private bool MoveNext()
    {
        if ((*(0x3B0BD40) & 1) != 0) {
            x0 = this;
            x19 = this;
            goto L_211B9F0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<ComponentBay>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0BD40) = 1;
        L_211B9F0:
        if (this.<>1__state == 1) goto L_211BA50;
        if (this.<>1__state != 0) goto L_211BAD4;
        this.<>1__state = -1;
        if (this.customUnitVariant == 0) goto L_211BB00;
        if (MEM64(this.customUnitVariant + 0x20) == 0) goto L_211BB00;
        if (MEM64(MEM64(this.customUnitVariant + 0x20) + 0xC8) == 0) {
            x0 = MEM64(MEM64(this.customUnitVariant + 0x20) + 0xC8);
            goto L_211BB00;
        }
        t1 = UnityEngine.Component.GetComponentsInChildren<object>(MEM64(MEM64(this.customUnitVariant + 0x20) + 0xC8));
        this.<>7__wrap1 = t1;
        IL2CPP_WRITE_BARRIER((this + 0x38), t1);
        MEM32((this + 0x38) + 0x8) = 0;
        x8 = 0;
        goto L_211BAB0;
        L_211BA50:
        this.<>1__state = -1;
        goto L_211BAA4;
        L_211BA5C:
        if (this.<>1__state >= 1) goto L_211BB04;
        t2 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.GetBayComponentClass(this.customUnitVariant, MEM64((x9 + x8) + 0x20));
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = t2;
            goto L_211BA90;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = t2;
        L_211BA90:
        t3 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t3 & 1) != 0) goto L_211BADC;
        L_211BAA4:
        this.<>7__wrap2 = (this.<>7__wrap2 + 1);
        x8 = (this.<>7__wrap2 + 1);
        L_211BAB0:
        if (this.<>7__wrap1 == 0) {
            x0 = (this + 0x38);
            goto L_211BB00;
        }
        if (x8 < MEM32(this.<>7__wrap1 + 0x18)) {
            x0 = (this + 0x38);
            x9 = this.<>7__wrap1;
            goto L_211BA5C;
        }
        MEM64((this + 0x38)) = 0;
        IL2CPP_WRITE_BARRIER((this + 0x38), 0);
        L_211BAD4:
        x0 = 0;
        goto L_211BAF4;
        L_211BADC:
        this.<>2__current = x20;
        IL2CPP_WRITE_BARRIER((this + 0x18), x20);
        MEM32((this + 0x18) - 0x8) = 1;
        x0 = 1;
        L_211BAF4:
        return x0;
        L_211BB00:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_211BB04:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // RVA: 0x211BB08 Offset: 0x211BB08
    private ComponentClass System.Collections.Generic.IEnumerator<Pixelfactor.IP.Engine.UnitComponents.ComponentClass>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x211BB10 Offset: 0x211BB10
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<GetAllComponentClasses>d__3.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x211BB50 Offset: 0x211BB50
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x211BB58 Offset: 0x211BB58
    private IEnumerator<ComponentClass> System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.UnitComponents.ComponentClass>.GetEnumerator()
    {
        if ((*(0x3B0BD41) & 1) != 0) {
            x19 = this;
            goto L_211BB84;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<GetAllComponentClasses>d__3));
        *(0x3B0BD41) = 1;
        L_211BB84:
        if (this.<>1__state != 2) goto L_211BBB0;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_211BBB0;
        this.<>1__state = 0;
        x20 = this;
        goto L_211BBE0;
        L_211BBB0:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<GetAllComponentClasses>d__3));
        if (x0 == 0) goto L_211BC00;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        x20 = x0;
        L_211BBE0:
        MEM64(x20 + 0x28) = this.<>3__customUnitVariant;
        IL2CPP_WRITE_BARRIER((x20 + 0x28), this.<>3__customUnitVariant);
        return x20;
        L_211BC00:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x211BC04 Offset: 0x211BC04
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.<GetAllComponentClasses>d__3.System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.UnitComponents.ComponentClass>.GetEnumerator(this); // tail call
    }
}
