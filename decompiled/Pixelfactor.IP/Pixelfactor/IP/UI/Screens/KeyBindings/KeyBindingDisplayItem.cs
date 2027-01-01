// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.KeyBindings
// TypeDefIndex: 678
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.KeyBindings
{
    public class KeyBindingDisplayItem : ScrollListItem<KeyBindingWrapper>
    {
        // ---- Fields ----
        public TextMeshProUGUI ActionNameText; // 0x38
        public TextMeshProUGUI BindingPathText; // 0x40
        public Button ResetButton; // 0x48
        public Button ClearButton; // 0x50
        public Button RebindButton; // 0x58
        public Button RebindCompositeButton; // 0x60
        private Color defaultTextColor; // 0x68
        public Color DuplicateColor; // 0x78
        private bool isDuplicate; // 0x88

        // ---- Methods ----

        // RVA: 0x21EAD0C Offset: 0x21EAD0C
        public bool get_IsDuplicateState()
        {
            return this.isDuplicate;
        }

        // RVA: 0x21EAD14 Offset: 0x21EAD14
        protected override void awake()
        {
            if ((*(0x3B0C593) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<KeyBindingWrapper>.awake()));
                goto L_21EAD88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingDisplayItem.<awake>b__11_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingDisplayItem.<awake>b__11_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingDisplayItem.<awake>b__11_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingDisplayItem.<awake>b__11_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<KeyBindingWrapper>.awake()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C593) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<KeyBindingWrapper>.awake()));
            L_21EAD88:
            Pixelfactor.IP.UI.ScrollListItem<object>.awake(this);
            if (this.BindingPathText == 0) {
                x0 = this.BindingPathText;
                goto L_21EAEE8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.BindingPathText) + 0x298))(this.BindingPathText, MEM64(MEM64(this.BindingPathText) + 0x2A0), x2, x3, x4, x5, x6, x7);
            this.defaultTextColor = f0;
            MEM64(this + 0x70) = f1;
            MEM64(this + 0x70) = f2;
            this.DuplicateColor = f3;
            if (this.ResetButton == 0) {
                x0 = t1;
                goto L_21EAEE8;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21EAEE8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingDisplayItem.<awake>b__11_0()));
            if (MEM64(this.ResetButton + 0xF8) == 0) goto L_21EAEE8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ResetButton + 0xF8), x0);
            if (this.ClearButton == 0) goto L_21EAEE8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21EAEE8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingDisplayItem.<awake>b__11_1()));
            if (MEM64(this.ClearButton + 0xF8) == 0) goto L_21EAEE8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ClearButton + 0xF8), x0);
            if (this.RebindButton == 0) goto L_21EAEE8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21EAEE8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingDisplayItem.<awake>b__11_2()));
            if (MEM64(this.RebindButton + 0xF8) == 0) goto L_21EAEE8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RebindButton + 0xF8), x0);
            if (this.RebindCompositeButton == 0) goto L_21EAEE8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21EAEE8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingDisplayItem.<awake>b__11_3()));
            if (MEM64(this.RebindCompositeButton + 0xF8) == 0) goto L_21EAEE8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RebindCompositeButton + 0xF8), x0); // tail call
            return;
            L_21EAEE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EAEEC Offset: 0x21EAEEC
        private bool AnyBindingHasEffectivePath()
        {
            if ((*(0x3B0C594) & 1) != 0) {
                x0 = this;
                x19 = this;
                x22 = (sp + 0x60);
                goto L_21EAF4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.GetEnumerator()));
            *(0x3B0C594) = 1;
            x22 = (sp + 0x60);
            L_21EAF4C:
            local_d8 = 0;
            local_e0 = 0;
            local_c8 = 0;
            local_d0 = 0;
            local_c0 = 0;
            local_b0 = 0;
            MEM64(x22 + 0x30) = f0;
            MEM64(x22 + 0x38) = f0;
            local_70 = f0;
            local_78 = f0;
            local_60 = f0;
            if (MEM64(this + 0x18) == 0) goto L_21EB078;
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x10);
                goto L_21EB078;
            }
            t1 = UnityEngine.InputSystem.InputAction.get_bindings(MEM64(MEM64(this + 0x18) + 0x10));
            local_c0 = t1;
            local_c8 = x1;
            t2 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.GetEnumerator((sp + 0xc0));
            MEM64(x22 + 0x70) = local_8;
            local_e0 = local_18;
            x0 = t2;
            x19 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.Dispose()));
            x20 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.MoveNext()));
            x21 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.get_Current()));
            L_21EAFCC:
            t3 = UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.MoveNext((sp + 0xd0));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21EB040;
            }
            t4 = UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.get_Current((sp + 0xd0));
            memcpy((sp + 0x60), (sp + 8), 0x58);
            t5 = UnityEngine.InputSystem.InputBinding.get_isPartOfComposite((sp + 0x60));
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_21EB01C;
            }
            t6 = UnityEngine.InputSystem.InputBinding.get_isComposite((sp + 0x60));
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_21EAFCC;
            }
            x0 = t6;
            L_21EB01C:
            t7 = UnityEngine.InputSystem.InputBinding.get_effectivePath((sp + 0x60));
            t8 = System.String.IsNullOrEmpty(t7);
            if ((t8 & 1) != 0) {
                x0 = t8;
                goto L_21EAFCC;
            }
            x0 = t8;
            x20 = 1;
            x21 = 5;
            goto L_21EB048;
            L_21EB040:
            x20 = 0;
            x21 = 6;
            L_21EB048:
            UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.Dispose((sp + 0xd0));
            L_21EB054:
            return (x20 & (x21 == 5 ? 1 : 0));
            L_21EB078:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21EB090;
            L_21EB090:
            if (x1 != 1) {
                x19 = x0;
                x21 = x19;
                goto L_21EB0C8;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.Dispose((sp + 0xd0));
            if (MEM64(t9) != 0) {
                x20 = MEM64(t9);
                x21 = x19;
                goto L_21EB0D0;
            }
            x20 = MEM64(t9);
            x21 = 0;
            goto L_21EB054;
            L_21EB0C8:
            x20 = 0;
            goto L_21EB0DC;
            L_21EB0D0:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_21EB0DC:
            UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.Dispose((sp + 0xd0));
            if (x20 != 0) goto L_21EB0F4;
            _Unwind_Resume(x19);
            L_21EB0F4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21EB100 Offset: 0x21EB100
        private bool AnyBindingHasOverrides()
        {
            if ((*(0x3B0C595) & 1) != 0) {
                x0 = this;
                x19 = this;
                x22 = (sp + 0x60);
                goto L_21EB160;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.GetEnumerator()));
            *(0x3B0C595) = 1;
            x22 = (sp + 0x60);
            L_21EB160:
            local_d8 = 0;
            local_e0 = 0;
            local_c8 = 0;
            local_d0 = 0;
            local_c0 = 0;
            local_b0 = 0;
            MEM64(x22 + 0x30) = f0;
            MEM64(x22 + 0x38) = f0;
            local_70 = f0;
            local_78 = f0;
            local_60 = f0;
            if (MEM64(this + 0x18) == 0) goto L_21EB270;
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x10);
                goto L_21EB270;
            }
            t1 = UnityEngine.InputSystem.InputAction.get_bindings(MEM64(MEM64(this + 0x18) + 0x10));
            local_c0 = t1;
            local_c8 = x1;
            t2 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.GetEnumerator((sp + 0xc0));
            MEM64(x22 + 0x70) = local_8;
            local_e0 = local_18;
            x0 = t2;
            x19 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.Dispose()));
            x20 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.MoveNext()));
            x21 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.get_Current()));
            L_21EB1E0:
            t3 = UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.MoveNext((sp + 0xd0));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21EB238;
            }
            t4 = UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.get_Current((sp + 0xd0));
            memcpy((sp + 0x60), (sp + 8), 0x58);
            t5 = UnityEngine.InputSystem.InputBinding.get_effectivePath((sp + 0x60));
            t6 = System.String.op_Inequality(t5, f0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_21EB1E0;
            }
            x0 = t6;
            x20 = 1;
            x21 = 4;
            goto L_21EB240;
            L_21EB238:
            x20 = 0;
            x21 = 5;
            L_21EB240:
            UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.Dispose((sp + 0xd0));
            L_21EB24C:
            return (x20 & (x21 == 4 ? 1 : 0));
            L_21EB270:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21EB280;
            L_21EB280:
            if (x1 != 1) {
                x19 = x0;
                x21 = x19;
                goto L_21EB2B8;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.Dispose((sp + 0xd0));
            if (MEM64(t7) != 0) {
                x20 = MEM64(t7);
                x21 = x19;
                goto L_21EB2C0;
            }
            x20 = MEM64(t7);
            x21 = 0;
            goto L_21EB24C;
            L_21EB2B8:
            x20 = 0;
            goto L_21EB2CC;
            L_21EB2C0:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_21EB2CC:
            UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.Dispose((sp + 0xd0));
            if (x20 != 0) goto L_21EB2E4;
            _Unwind_Resume(x19);
            L_21EB2E4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21EB2F0 Offset: 0x21EB2F0
        private static void RefreshBindngsScreenVisible()
        {
            if ((*(0x3B0C596) & 1) != 0) goto L_21EB318;
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.GetCurrentScreenOfType<KeyBindingsScreen>()));
            *(0x3B0C596) = 1;
            L_21EB318:
            local_8 = 0;
            if (*(0x3B067FC) != 0) goto L_21EB33C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21EB33C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21EB38C;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_21EB38C;
            }
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.GetCurrentScreenOfType<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), (sp + 8));
            if ((t1 & 1) == 0) goto L_21EB380;
            if (0 == 0) {
                x0 = 0;
                goto L_21EB38C;
            }
            Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.RefreshScrollListVisible(0);
            L_21EB380:
            return;
            L_21EB38C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EB404 Offset: 0x21EB404
        private static void DirtyBindingsScreen()
        {
            if ((*(0x3B0C597) & 1) != 0) goto L_21EB42C;
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.GetCurrentScreenOfType<KeyBindingsScreen>()));
            *(0x3B0C597) = 1;
            L_21EB42C:
            local_8 = 0;
            if (*(0x3B067FC) != 0) goto L_21EB450;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21EB450:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21EB4A4;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_21EB4A4;
            }
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.GetCurrentScreenOfType<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), (sp + 8));
            if ((t1 & 1) == 0) goto L_21EB498;
            if (0 == 0) {
                x0 = t1;
                goto L_21EB4A4;
            }
            *(0xC0) = 1;
            L_21EB498:
            return;
            L_21EB4A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EB4A8 Offset: 0x21EB4A8
        public override void Refresh()
        {
            if ((*(0x3B0C598) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<KeyBindingWrapper>.Refresh()));
                goto L_21EB4EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<KeyBindingWrapper>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(" (Duplicate)" /* string literal */);
            *(0x3B0C598) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<KeyBindingWrapper>.Refresh()));
            L_21EB4EC:
            local_0 = 0;
            local_8 = 0;
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            this.isDuplicate = 0;
            if (MEM64(this + 0x18) == 0) goto L_21EB678;
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) goto L_21EB678;
            if (this.RebindCompositeButton == 0) {
                x0 = this.RebindCompositeButton;
                goto L_21EB688;
            }
            t1 = UnityEngine.Component.get_gameObject(this.RebindCompositeButton);
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_21EB688;
            }
            t2 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.DoesActionHaveCompositeKeyboardInput(MEM64(MEM64(this + 0x18) + 0x10));
            if (t1 == 0) {
                x0 = t2;
                goto L_21EB688;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1));
            if (MEM64(this + 0x18) == 0) goto L_21EB688;
            t3 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.HasDuplicateBinding(MEM64(MEM64(this + 0x18) + 0x10), MEM64(MEM64(this + 0x18) + 0x18), MEM64(MEM64(this + 0x18) + 0x20));
            this.isDuplicate = (t3 & 1);
            if (MEM64(this + 0x18) == 0) {
                x0 = t3;
                goto L_21EB688;
            }
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) {
                x0 = t3;
                goto L_21EB688;
            }
            if (this.ActionNameText == 0) {
                x0 = this.ActionNameText;
                goto L_21EB688;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.ActionNameText) + 0x558))(this.ActionNameText, MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x10), MEM64(MEM64(this.ActionNameText) + 0x560), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t4;
                goto L_21EB688;
            }
            t5 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.GetDisplayString(MEM64(MEM64(this + 0x18) + 0x10), (sp + 8), sp);
            if (this.isDuplicate == 0) {
                x0 = t5;
                x20 = t5;
                goto L_21EB5F4;
            }
            t6 = System.String.Concat(t5, " (Duplicate)" /* string literal */);
            if (MEM8((this + 0x40) + 0x48) == 0) {
                x0 = t6;
                x20 = t6;
                x21 = (this + 0x40);
                x8 = this.BindingPathText;
                goto L_21EB5FC;
            }
            if (this.BindingPathText == 0) {
                x0 = t6;
                goto L_21EB688;
            }
            x20 = t6;
            x21 = (this + 0x40);
            x8 = this.BindingPathText;
            x9 = MEM64(this.BindingPathText);
            goto L_21EB60C;
            L_21EB5F4:
            x21 = (this + 0x40);
            x8 = this.BindingPathText;
            L_21EB5FC:
            if (x8 == 0) goto L_21EB688;
            x9 = MEM64(x8);
            L_21EB60C:
            t7 = INDIRECT_CALL(MEM64(x9 + 0x2A8))(x8, MEM64(x9 + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_21EB688;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(MEM64(x21)) + 0x558))(MEM64(x21), x20, MEM64(MEM64(MEM64(x21)) + 0x560), x3, x4, x5, x6, x7);
            t9 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingDisplayItem.AnyBindingHasOverrides(this);
            if (this.ResetButton == 0) {
                x0 = t9;
                goto L_21EB688;
            }
            UnityEngine.UI.Selectable.set_interactable(this.ResetButton, (t9 & 1));
            t10 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingDisplayItem.AnyBindingHasEffectivePath(this);
            if (this.ClearButton == 0) {
                x0 = t10;
                goto L_21EB688;
            }
            UnityEngine.UI.Selectable.set_interactable(this.ClearButton, (t10 & 1));
            L_21EB678:
            return;
            L_21EB688:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EBC64 Offset: 0x21EBC64
        public void .ctor()
        {
            if ((*(0x3B0C599) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<KeyBindingWrapper>..ctor()));
                goto L_21EBC98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<KeyBindingWrapper>..ctor()));
            *(0x3B0C599) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<KeyBindingWrapper>..ctor()));
            L_21EBC98:
            this.defaultTextColor = ?;
            this.DuplicateColor = *(0x2B42460);
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }

        // RVA: 0x21EBCC0 Offset: 0x21EBCC0
        private void <awake>b__11_0()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = this;
                goto L_21EBCF8;
            }
            Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.RemoveBindingOverride(MEM64(MEM64(this + 0x18) + 0x10), 0);
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x188))(this, MEM64(MEM64(this) + 0x190), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingDisplayItem.RefreshBindngsScreenVisible();
            Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingDisplayItem.DirtyBindingsScreen(); // tail call
            return;
            L_21EBCF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EBE4C Offset: 0x21EBE4C
        private void <awake>b__11_1()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = this;
                goto L_21EBE80;
            }
            Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.EraseAllBindings(MEM64(MEM64(this + 0x18) + 0x10));
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x188))(this, MEM64(MEM64(this) + 0x190), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingDisplayItem.RefreshBindngsScreenVisible();
            Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingDisplayItem.DirtyBindingsScreen(); // tail call
            return;
            L_21EBE80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EBF08 Offset: 0x21EBF08
        private void <awake>b__11_2()
        {
            if ((*(0x3B0C59A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21EBF34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.GetCurrentScreenOfType<KeyBindingsScreen>()));
            *(0x3B0C59A) = 1;
            L_21EBF34:
            local_8 = 0;
            if (*(0x3B067FC) != 0) goto L_21EBF58;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21EBF58:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21EBFC0;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_21EBFC0;
            }
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.GetCurrentScreenOfType<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), (sp + 8));
            if ((t1 & 1) == 0) goto L_21EBFB4;
            if (0 == 0) {
                x0 = t1;
                goto L_21EBFC0;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_21EBFC0;
            }
            if (*(0xD0) == 0) {
                x0 = *(0xD0);
                goto L_21EBFC0;
            }
            Pixelfactor.IP.UI.Screens.KeyBindings.InteractiveRebinder.StartInteractiveRebind(*(0xD0), MEM64(MEM64(this + 0x18) + 0x10));
            Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingDisplayItem.DirtyBindingsScreen();
            L_21EBFB4:
            return;
            L_21EBFC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EBFC4 Offset: 0x21EBFC4
        private void <awake>b__11_3()
        {
            if ((*(0x3B0C59B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21EBFF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.GetCurrentScreenOfType<KeyBindingsScreen>()));
            *(0x3B0C59B) = 1;
            L_21EBFF0:
            local_8 = 0;
            if (*(0x3B067FC) != 0) goto L_21EC014;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21EC014:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21EC07C;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_21EC07C;
            }
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.GetCurrentScreenOfType<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), (sp + 8));
            if ((t1 & 1) == 0) goto L_21EC070;
            if (0 == 0) {
                x0 = t1;
                goto L_21EC07C;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_21EC07C;
            }
            if (*(0xD0) == 0) {
                x0 = *(0xD0);
                goto L_21EC07C;
            }
            Pixelfactor.IP.UI.Screens.KeyBindings.InteractiveRebinder.StartCompositeInteractiveRebind(*(0xD0), MEM64(MEM64(this + 0x18) + 0x10));
            Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingDisplayItem.DirtyBindingsScreen();
            L_21EC070:
            return;
            L_21EC07C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
