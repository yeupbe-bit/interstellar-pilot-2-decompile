// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 676
// ============================================================================
private sealed class InteractiveRebinder.<>c__DisplayClass13_0
{
    // ---- Fields ----
    public InteractiveRebinder <>4__this; // 0x10
    public InputAction action; // 0x18
    public bool allCompositeParts; // 0x20
    public int bindingIndex; // 0x24

    // ---- Methods ----

    // RVA: 0x21E9EEC Offset: 0x21E9EEC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21EA6E4 Offset: 0x21EA6E4
    internal void <PerformInteractiveRebind>g__CleanUp|0()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_21EA720;
        }
        if (MEM64(this.<>4__this + 0x28) == 0) {
            x0 = this.<>4__this;
            goto L_21EA710;
        }
        UnityEngine.InputSystem.InputActionRebindingExtensions.RebindingOperation.Dispose(MEM64(this.<>4__this + 0x28));
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_21EA720;
        }
        x0 = this.<>4__this;
        L_21EA710:
        MEM64(x0 + 0x28) = 0;
        IL2CPP_WRITE_BARRIER((x0 + 0x28), 0); // tail call
        return;
        L_21EA720:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21EA724 Offset: 0x21EA724
    internal void <PerformInteractiveRebind>b__1(InputActionRebindingExtensions.RebindingOperation operation)
    {
        if ((*(0x3B0C591) & 1) != 0) {
            x0 = this;
            x19 = this;
            x20 = operation;
            goto L_21EA754;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<InteractiveRebinder, InputActionRebindingExtensions.RebindingOperation>.Invoke()));
        *(0x3B0C591) = 1;
        L_21EA754:
        if (this.<>4__this == 0) {
            x1 = this.<>4__this;
            goto L_21EA7B4;
        }
        if (MEM64(this.<>4__this + 0x38) == 0) {
            x1 = this.<>4__this;
            goto L_21EA780;
        }
        UnityEngine.Events.UnityEvent<object, object>.Invoke(MEM64(this.<>4__this + 0x38), this.<>4__this, operation);
        if (this.<>4__this == 0) {
            x1 = this.<>4__this;
            goto L_21EA7B4;
        }
        x1 = this.<>4__this;
        L_21EA780:
        if (MEM64(x1 + 0x18) == 0) {
            x0 = MEM64(x1 + 0x18);
            goto L_21EA7B4;
        }
        UnityEngine.GameObject.SetActive(MEM64(x1 + 0x18), 0);
        Pixelfactor.IP.UI.Screens.KeyBindings.InteractiveRebinder.<>c__DisplayClass13_0.<PerformInteractiveRebind>g__CleanUp|0(this);
        if (this.action == 0) {
            x0 = this.action;
            goto L_21EA7B4;
        }
        UnityEngine.InputSystem.InputAction.Enable(this.action); // tail call
        return;
        L_21EA7B4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21EA7B8 Offset: 0x21EA7B8
    internal void <PerformInteractiveRebind>b__2(InputActionRebindingExtensions.RebindingOperation operation)
    {
        if ((*(0x3B0C592) & 1) != 0) {
            x0 = this;
            x1 = operation;
            x19 = this;
            x20 = operation;
            x21 = (sp + 0x70);
            goto L_21EA828;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Count()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<InteractiveRebinder, InputActionRebindingExtensions.RebindingOperation>.Invoke()));
        IL2CPP_RUNTIME_CLASS_INIT("Action [{0}] was rebound to path [{1}] ({2})" /* string literal */);
        *(0x3B0C592) = 1;
        x21 = (sp + 0x70);
        L_21EA828:
        local_d0 = 0;
        local_d8 = 0;
        local_c0 = 0;
        local_60 = 0;
        local_68 = 0;
        MEM64(x21 + 0x30) = f0;
        MEM64(x21 + 0x38) = f0;
        MEM64(x21 + 0x20) = f0;
        local_70 = f0;
        local_78 = f0;
        if (this.<>4__this == 0) goto L_21EAA74;
        if (MEM64(this.<>4__this + 0x18) == 0) {
            x0 = MEM64(this.<>4__this + 0x18);
            goto L_21EAA74;
        }
        UnityEngine.GameObject.SetActive(MEM64(this.<>4__this + 0x18), 0);
        if (this.<>4__this == 0) {
            x1 = this.<>4__this;
            goto L_21EAA74;
        }
        if (MEM64(this.<>4__this + 0x38) == 0) {
            x0 = MEM64(this.<>4__this + 0x38);
            x1 = this.<>4__this;
            goto L_21EA884;
        }
        UnityEngine.Events.UnityEvent<object, object>.Invoke(MEM64(this.<>4__this + 0x38), this.<>4__this, operation);
        L_21EA884:
        if (this.allCompositeParts == 0) goto L_21EA8D8;
        if (this.<>4__this == 0) goto L_21EAA74;
        t1 = Pixelfactor.IP.UI.Screens.KeyBindings.InteractiveRebinder.IsNewCompositeBindingDuplicate(x0, this.action, this.bindingIndex, 0);
        if ((t1 & 1) == 0) {
            x0 = t1;
            goto L_21EA8D8;
        }
        UnityEngine.InputSystem.InputActionRebindingExtensions.RemoveBindingOverride(this.action, this.bindingIndex);
        Pixelfactor.IP.UI.Screens.KeyBindings.InteractiveRebinder.<>c__DisplayClass13_0.<PerformInteractiveRebind>g__CleanUp|0(this);
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_21EAA74;
        }
        x0 = this.<>4__this;
        x1 = this.action;
        x2 = this.bindingIndex;
        x3 = this.allCompositeParts;
        goto L_21EAA2C;
        L_21EA8D8:
        if (this.action == 0) {
            x23 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            goto L_21EAA78;
        }
        t2 = UnityEngine.InputSystem.InputAction.get_bindings(this.action);
        local_d0 = t2;
        local_d8 = x1;
        t3 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0xd0), this.bindingIndex);
        memcpy((sp + 0x70), (sp + 8), 0x58);
        t4 = UnityEngine.InputSystem.InputBinding.get_effectivePath((sp + 0x70));
        t5 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.GetDisplayString(this.action, (sp + 0x68), (sp + 0x60));
        t6 = System.String.Format("Action [{0}] was rebound to path [{1}] ({2})" /* string literal */, this.action, t4, t5);
        if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
            x21 = t6;
            x23 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            goto L_21EA978;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
        x21 = t6;
        x23 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
        L_21EA978:
        UnityEngine.Debug.Log(x21);
        L_21EA984:
        Pixelfactor.IP.UI.Screens.KeyBindings.InteractiveRebinder.<>c__DisplayClass13_0.<PerformInteractiveRebind>g__CleanUp|0(this);
        if (this.allCompositeParts == 0) {
            x0 = this.<>4__this;
            goto L_21EAA38;
        }
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_21EAA74;
        }
        MEM32(this.<>4__this + 0x48) = (MEM32(this.<>4__this + 0x48) + 1);
        if (this.action == 0) {
            x0 = this.action;
            goto L_21EAA74;
        }
        t7 = UnityEngine.InputSystem.InputAction.get_bindings(this.action);
        local_d0 = t7;
        local_d8 = x1;
        if ((this.bindingIndex + 1) >= (x1 >> 32)) goto L_21EAA34;
        if (this.action == 0) {
            x0 = this.action;
            goto L_21EAA74;
        }
        t8 = UnityEngine.InputSystem.InputAction.get_bindings(this.action);
        local_d0 = t8;
        local_d8 = x1;
        t9 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0xd0), (this.bindingIndex + 1));
        memcpy((sp + 0x70), (sp + 8), 0x58);
        t10 = UnityEngine.InputSystem.InputBinding.get_isPartOfComposite((sp + 0x70));
        if ((t10 & 1) == 0) goto L_21EAA34;
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_21EAA74;
        }
        x0 = this.<>4__this;
        x1 = this.action;
        x2 = (this.bindingIndex + 1);
        x3 = 1;
        L_21EAA2C:
        Pixelfactor.IP.UI.Screens.KeyBindings.InteractiveRebinder.PerformInteractiveRebind(x0, x1, x2, x3);
        goto L_21EAA5C;
        L_21EAA34:
        x0 = this.<>4__this;
        L_21EAA38:
        if (x0 == 0) goto L_21EAA74;
        Pixelfactor.IP.UI.Screens.KeyBindings.InteractiveRebinder.OnInteractiveRebindCompleted(x0, this.action, this.bindingIndex, operation);
        if (this.action == 0) {
            x0 = this.action;
            goto L_21EAA74;
        }
        UnityEngine.InputSystem.InputAction.Enable(this.action);
        L_21EAA5C:
        return;
        L_21EAA74:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_21EAA78:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        goto L_21EAA90;
        L_21EAA90:
        if (x1 != 1) {
            x21 = x0;
            goto L_21EAAF4;
        }
        t11 = __cxa_begin_catch(x0);
        il2cpp_helper_0xB0E95C(typeof(object));
        il2cpp_helper_0xB0EEE4(x0);
        if ((x0 & 1) == 0) {
            x21 = t11;
            goto L_21EAACC;
        }
        __cxa_end_catch(x0);
        x21 = t11;
        goto L_21EA984;
        L_21EAACC:
        t12 = __cxa_allocate_exception(8);
        MEM64(t12) = MEM64(x21);
        t13 = __cxa_throw(t12);
        __cxa_end_catch(t13);
        x21 = t13;
        L_21EAAF4:
        t14 = _Unwind_Resume(x21);
        il2cpp_helper_0x8B290C(t14);
    }
}
