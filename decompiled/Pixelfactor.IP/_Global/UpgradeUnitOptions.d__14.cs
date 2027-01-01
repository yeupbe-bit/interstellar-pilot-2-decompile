// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 480
// ============================================================================
private sealed class UpgradeUnitOptions.<FindBaysForComponentClass>d__14 : IEnumerable<ComponentBay>, IEnumerable, IEnumerator<ComponentBay>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private ComponentBay <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x20
    private Unit unit; // 0x28
    public Unit <>3__unit; // 0x30
    private ComponentClass componentClass; // 0x38
    public ComponentClass <>3__componentClass; // 0x40
    private List.Enumerator<ComponentBay> <>7__wrap1; // 0x48

    // ---- Methods ----

    // RVA: 0x21AA888 Offset: 0x21AA888
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x21AACD4 Offset: 0x21AACD4
    private void System.IDisposable.Dispose()
    {
        if (this.<>1__state == 1) goto L_21AACE8;
        if (this.<>1__state != 3) goto L_21AACEC;
        L_21AACE8:
        Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<FindBaysForComponentClass>d__14.<>m__Finally1(this); // tail call
        return;
        L_21AACEC:
        return;
    }

    // RVA: 0x21AACF0 Offset: 0x21AACF0
    private bool MoveNext()
    {
        local_48 = this;
        if ((*(0x3B0C2D6) & 1) != 0) {
            x0 = this;
            x19 = this;
            x8 = *(0x3B0C2D6);
            goto L_21AAD4C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.get_Current()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.GetEnumerator()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0C2D6) = 1;
        x8 = 1;
        L_21AAD4C:
        local_38 = 0;
        local_40 = (sp + 0x48);
        if (this.<>1__state == 1) goto L_21AADC4;
        if (this.<>1__state != 0) goto L_21AAECC;
        this.<>1__state = -1;
        if (this.unit == 0) goto L_21AAE78;
        if (MEM64(this.unit + 0x88) == 0) goto L_21AAE7C;
        if (MEM64(MEM64(this.unit + 0x88) + 0xB8) == 0) {
            x0 = MEM64(MEM64(this.unit + 0x88) + 0xB8);
            goto L_21AAE80;
        }
        t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this.unit + 0x88) + 0xB8));
        local_20 = local_8;
        local_30 = local_18;
        MEM64(this + 0x58) = local_18;
        this.<>7__wrap1 = local_8;
        IL2CPP_WRITE_BARRIER((this + 0x48), 0);
        L_21AADC4:
        this.<>1__state = -3;
        x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
        x23 = &slot(typeof(UnityEngine.Object));
        L_21AADDC:
        t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((this + 0x48));
        if ((t2 & 1) == 0) {
            x0 = this;
            goto L_21AAE38;
        }
        if (MEM64(this + 0x58) == 0) {
            x19 = MEM64(this + 0x58);
            goto L_21AAE70;
        }
        if (this.componentClass == 0) {
            x19 = MEM64(this + 0x58);
            goto L_21AAE74;
        }
        if (MEM32(MEM64(x23) + 0xE0) != 0) {
            x19 = MEM64(this + 0x58);
            x20 = MEM64(MEM64(this + 0x58) + 0x18);
            x21 = MEM64(this.componentClass + 0x38);
            goto L_21AAE1C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
        x19 = MEM64(this + 0x58);
        x20 = MEM64(MEM64(this + 0x58) + 0x18);
        x21 = MEM64(this.componentClass + 0x38);
        L_21AAE1C:
        t3 = UnityEngine.Object.op_Equality(x20, x21);
        if ((t3 & 1) != 0) goto L_21AAE50;
        x0 = t3;
        goto L_21AADDC;
        L_21AAE38:
        Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<FindBaysForComponentClass>d__14.<>m__Finally1(x0);
        this.<>7__wrap1 = 0;
        MEM64(this + 0x50) = 0;
        MEM64(this + 0x58) = 0;
        x0 = 0;
        goto L_21AAED0;
        L_21AAE50:
        this.<>2__current = x19;
        IL2CPP_WRITE_BARRIER((this + 0x18), x19);
        this.<>1__state = 1;
        x0 = 1;
        goto L_21AAED0;
        L_21AAE70:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_21AAE74:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_21AAE78:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_21AAE7C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_21AAE80:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_21AAEB0;
        L_21AAEB0:
        if (x1 != 1) goto L_21AAEFC;
        t4 = __cxa_begin_catch(x0);
        local_38 = MEM64(t4);
        t5 = __cxa_end_catch(t4);
        if (MEM64(t4) != 0) {
            x0 = t5;
            x19 = MEM64(t4);
            goto L_21AAEE4;
        }
        L_21AAECC:
        x0 = 0;
        L_21AAED0:
        return x0;
        L_21AAEE4:
        il2cpp_helper_0xA56AA4(((sp + 0x38) + 8));
        il2cpp_helper_0xAF5570(x19);
        if (x19 != 0) goto L_21AAF00;
        L_21AAEFC:
        _Unwind_Resume(x0);
        L_21AAF00:
        if (this.<>1__state == 1) {
            x0 = this;
            goto L_21AAF18;
        }
        if (this.<>1__state != 3) goto L_21AAF1C;
        L_21AAF18:
        Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<FindBaysForComponentClass>d__14.<>m__Finally1(this);
        L_21AAF1C:
        il2cpp_helper_0xAF5570(x19);
        il2cpp_helper_0x8B290C(x0);
    }

    // RVA: 0x21AAF28 Offset: 0x21AAF28
    private void <>m__Finally1()
    {
        if ((*(0x3B0C2D7) & 1) != 0) {
            x0 = this;
            x19 = this;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            goto L_21AAF5C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
        *(0x3B0C2D7) = 1;
        x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
        L_21AAF5C:
        this.<>1__state = -1;
        System.Collections.Generic.List.Enumerator<object>.Dispose((this + 0x48)); // tail call
        return;
    }

    // RVA: 0x21AAF78 Offset: 0x21AAF78
    private ComponentBay System.Collections.Generic.IEnumerator<Pixelfactor.IP.Engine.UnitComponents.ComponentBay>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x21AAF80 Offset: 0x21AAF80
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<FindBaysForComponentClass>d__14.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x21AAFC0 Offset: 0x21AAFC0
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x21AAFC8 Offset: 0x21AAFC8
    private IEnumerator<ComponentBay> System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.UnitComponents.ComponentBay>.GetEnumerator()
    {
        if ((*(0x3B0C2D8) & 1) != 0) {
            x19 = this;
            goto L_21AAFF4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<FindBaysForComponentClass>d__14));
        *(0x3B0C2D8) = 1;
        L_21AAFF4:
        if (this.<>1__state != 2) goto L_21AB020;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_21AB020;
        this.<>1__state = 0;
        x20 = this;
        goto L_21AB050;
        L_21AB020:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<FindBaysForComponentClass>d__14));
        if (x0 == 0) goto L_21AB080;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        x20 = x0;
        L_21AB050:
        MEM64(x20 + 0x28) = this.<>3__unit;
        IL2CPP_WRITE_BARRIER((x20 + 0x28), this.<>3__unit);
        MEM64(x20 + 0x38) = this.<>3__componentClass;
        IL2CPP_WRITE_BARRIER((x20 + 0x38), this.<>3__componentClass);
        return x20;
        L_21AB080:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21AB084 Offset: 0x21AB084
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<FindBaysForComponentClass>d__14.System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.UnitComponents.ComponentBay>.GetEnumerator(this); // tail call
    }
}
