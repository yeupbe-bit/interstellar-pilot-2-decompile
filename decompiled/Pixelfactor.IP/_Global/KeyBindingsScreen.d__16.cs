// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 682
// ============================================================================
private sealed class KeyBindingsScreen.<GetKeyBindingItems>d__16 : IEnumerable<KeyBindingWrapper>, IEnumerable, IEnumerator<KeyBindingWrapper>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private KeyBindingWrapper <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x20
    public KeyBindingsScreen <>4__this; // 0x28
    private ReadOnlyArray.Enumerator<InputAction> <>7__wrap1; // 0x30

    // ---- Methods ----

    // RVA: 0x21ECF68 Offset: 0x21ECF68
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x21ED378 Offset: 0x21ED378
    private void System.IDisposable.Dispose()
    {
        if (this.<>1__state == 1) goto L_21ED38C;
        if (this.<>1__state != 3) goto L_21ED390;
        L_21ED38C:
        Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.<GetKeyBindingItems>d__16.<>m__Finally1(this); // tail call
        return;
        L_21ED390:
        return;
    }

    // RVA: 0x21ED394 Offset: 0x21ED394
    private bool MoveNext()
    {
        local_58 = this;
        if ((*(0x3B0C5B2) & 1) != 0) {
            x0 = this;
            x19 = this;
            x8 = *(0x3B0C5B2);
            goto L_21ED3EC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputAction>.MoveNext()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputAction>.get_Current()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingWrapper));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputAction>.GetEnumerator()));
        *(0x3B0C5B2) = 1;
        x8 = 1;
        L_21ED3EC:
        local_48 = 0;
        local_50 = 0;
        local_38 = 0;
        local_40 = (sp + 0x58);
        if (this.<>1__state == 1) {
            x21 = this.<>4__this;
            goto L_21ED488;
        }
        if (this.<>1__state != 0) goto L_21ED5B8;
        this.<>1__state = -1;
        if (this.<>4__this == 0) goto L_21ED558;
        if (MEM64(this.<>4__this + 0xB0) == 0) {
            x0 = MEM64(this.<>4__this + 0xB0);
            goto L_21ED55C;
        }
        t1 = UnityEngine.InputSystem.InputActionAsset.FindActionMap(MEM64(this.<>4__this + 0xB0), MEM64(this.<>4__this + 0xB8), 0);
        if (t1 == 0) {
            x0 = t1;
            goto L_21ED5BC;
        }
        t2 = UnityEngine.InputSystem.InputActionMap.get_actions(t1);
        local_48 = t2;
        local_50 = x1;
        t3 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<object>.GetEnumerator((sp + 0x48));
        local_20 = local_8;
        local_30 = local_18;
        MEM64(this + 0x40) = local_18;
        this.<>7__wrap1 = local_8;
        IL2CPP_WRITE_BARRIER((this + 0x30), 0);
        x21 = this.<>4__this;
        L_21ED488:
        this.<>1__state = -3;
        t4 = UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<object>.MoveNext((this + 0x30));
        if ((t4 & 1) == 0) {
            x0 = this;
            goto L_21ED540;
        }
        t5 = UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<object>.get_Current((this + 0x30));
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingWrapper));
        if (x0 == 0) {
            x19 = x0;
            goto L_21ED560;
        }
        System.Object.ctor(x0);
        MEM64(x0 + 0x10) = t5;
        IL2CPP_WRITE_BARRIER((x0 + 0x10), t5);
        if (x21 == 0) {
            x19 = x0;
            goto L_21ED564;
        }
        MEM64(x0 + 0x18) = MEM64(x21 + 0xB0);
        IL2CPP_WRITE_BARRIER((x0 + 0x18), MEM64(x21 + 0xB0));
        MEM64(x0 + 0x20) = MEM64(x21 + 0xB8);
        IL2CPP_WRITE_BARRIER((x0 + 0x20), MEM64(x21 + 0xB8));
        this.<>2__current = x0;
        IL2CPP_WRITE_BARRIER((this + 0x18), x0);
        this.<>1__state = 1;
        x0 = 1;
        goto L_21ED5BC;
        L_21ED540:
        Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.<GetKeyBindingItems>d__16.<>m__Finally1(x0);
        this.<>7__wrap1 = 0;
        MEM64(this + 0x38) = 0;
        MEM64(this + 0x40) = 0;
        x0 = 0;
        goto L_21ED5BC;
        L_21ED558:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_21ED55C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_21ED560:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_21ED564:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_21ED59C;
        L_21ED59C:
        if (x1 != 1) goto L_21ED5E4;
        t6 = __cxa_begin_catch(x0);
        local_38 = MEM64(t6);
        t7 = __cxa_end_catch(t6);
        if (MEM64(t6) != 0) {
            x0 = t7;
            x19 = MEM64(t6);
            goto L_21ED5CC;
        }
        L_21ED5B8:
        x0 = 0;
        L_21ED5BC:
        return x0;
        L_21ED5CC:
        il2cpp_helper_0xA580A4(((sp + 0x38) + 8));
        il2cpp_helper_0xAF5570(x19);
        if (x19 != 0) goto L_21ED5E8;
        L_21ED5E4:
        _Unwind_Resume(x0);
        L_21ED5E8:
        if (this.<>1__state == 1) {
            x0 = this;
            goto L_21ED600;
        }
        if (this.<>1__state != 3) goto L_21ED604;
        L_21ED600:
        Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.<GetKeyBindingItems>d__16.<>m__Finally1(this);
        L_21ED604:
        il2cpp_helper_0xAF5570(x19);
        il2cpp_helper_0x8B290C(x0);
    }

    // RVA: 0x21ED618 Offset: 0x21ED618
    private void <>m__Finally1()
    {
        if ((*(0x3B0C5B3) & 1) != 0) {
            x0 = this;
            x19 = this;
            x20 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputAction>.Dispose()));
            goto L_21ED64C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputAction>.Dispose()));
        *(0x3B0C5B3) = 1;
        x20 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputAction>.Dispose()));
        L_21ED64C:
        this.<>1__state = -1;
        UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<object>.Dispose((this + 0x30)); // tail call
        return;
    }

    // RVA: 0x21ED668 Offset: 0x21ED668
    private KeyBindingWrapper System.Collections.Generic.IEnumerator<Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingWrapper>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x21ED670 Offset: 0x21ED670
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.<GetKeyBindingItems>d__16.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x21ED6B0 Offset: 0x21ED6B0
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x21ED6B8 Offset: 0x21ED6B8
    private IEnumerator<KeyBindingWrapper> System.Collections.Generic.IEnumerable<Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingWrapper>.GetEnumerator()
    {
        if ((*(0x3B0C5B4) & 1) != 0) {
            x19 = this;
            goto L_21ED6E4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.<GetKeyBindingItems>d__16));
        *(0x3B0C5B4) = 1;
        L_21ED6E4:
        if (this.<>1__state != 2) goto L_21ED70C;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_21ED70C;
        this.<>1__state = 0;
        goto L_21ED750;
        L_21ED70C:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.<GetKeyBindingItems>d__16));
        if (x0 == 0) goto L_21ED760;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        MEM64(x0 + 0x28) = this.<>4__this;
        IL2CPP_WRITE_BARRIER((x0 + 0x28), this.<>4__this);
        x19 = x0;
        L_21ED750:
        return x19;
        L_21ED760:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21ED764 Offset: 0x21ED764
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.<GetKeyBindingItems>d__16.System.Collections.Generic.IEnumerable<Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingWrapper>.GetEnumerator(this); // tail call
    }
}
