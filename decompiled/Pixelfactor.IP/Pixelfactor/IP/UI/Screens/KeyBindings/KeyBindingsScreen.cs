// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.KeyBindings
// TypeDefIndex: 683
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.KeyBindings
{
    public class KeyBindingsScreen : ScreenBase
    {
        // ---- Fields ----
        public KeyBindingsScrollList KeyBindingsScrollList; // 0xA8
        public InputActionAsset InputActionAsset; // 0xB0
        public string ActionMapName; // 0xB8
        private bool <BindingsDirty>k__BackingField; // 0xC0
        public Button ResetAllBindingsButton; // 0xC8
        public InteractiveRebinder InteractiveRebinder; // 0xD0

        // ---- Methods ----

        // RVA: 0x21ECA8C Offset: 0x21ECA8C
        public bool get_BindingsDirty()
        {
            return this.<BindingsDirty>k__BackingField;
        }

        // RVA: 0x21ECA94 Offset: 0x21ECA94
        public void set_BindingsDirty(bool value)
        {
            this.<BindingsDirty>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x21ECAA0 Offset: 0x21ECAA0
        protected override void awake()
        {
            if ((*(0x3B0C5A9) & 1) != 0) {
                x19 = this;
                goto L_21ECAFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.<awake>b__9_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.<awake>b__9_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<InteractiveRebinder, InputActionRebindingExtensions.RebindingOperation>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<InteractiveRebinder, InputActionRebindingExtensions.RebindingOperation>.AddListener()));
            *(0x3B0C5A9) = 1;
            L_21ECAFC:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.ResetAllBindingsButton == 0) goto L_21ECBB8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21ECBB8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.<awake>b__9_0()));
            if (MEM64(this.ResetAllBindingsButton + 0xF8) == 0) goto L_21ECBB8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ResetAllBindingsButton + 0xF8), x0);
            if (this.InteractiveRebinder == 0) goto L_21ECBB8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<InteractiveRebinder, InputActionRebindingExtensions.RebindingOperation>));
            if (x0 == 0) goto L_21ECBB8;
            UnityEngine.Events.UnityAction<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.<awake>b__9_1()));
            if (MEM64(this.InteractiveRebinder + 0x40) == 0) goto L_21ECBB8;
            UnityEngine.Events.UnityEvent<object, object>.AddListener(MEM64(this.InteractiveRebinder + 0x40), x0); // tail call
            return;
            L_21ECBB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21ECBBC Offset: 0x21ECBBC
        private void OnConfirmBindingsReset(MessageBoxScreen sender, MessageBoxResult result)
        {
            if ((*(0x3B0C5AA) & 1) != 0) {
                x19 = this;
                x2 = result;
                x20 = result;
                goto L_21ECBEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT("All bindings were reset to default" /* string literal */);
            *(0x3B0C5AA) = 1;
            L_21ECBEC:
            if (result != 1) goto L_21ECC70;
            Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.RemoveAllBindingOverrides(this.InputActionAsset, this.ActionMapName);
            Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.RefreshScrollListVisible(this);
            Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsIO.SaveBindings();
            if (*(0x3B067FC) != 0) goto L_21ECC28;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21ECC28:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_21ECC7C;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "All bindings were reset to default" /* string literal */, 1, 0, 3, 0, 0x202); // tail call
            return;
            L_21ECC70:
            return;
            L_21ECC7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EB390 Offset: 0x21EB390
        public void RefreshScrollListVisible()
        {
            if ((*(0x3B0C5AB) & 1) != 0) {
                x19 = this;
                goto L_21EB3C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<KeyBindingWrapper>.MarkAllItemsAsNeedRefresh()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<KeyBindingWrapper>.RefreshVisibleItems()));
            *(0x3B0C5AB) = 1;
            L_21EB3C8:
            if (this.KeyBindingsScrollList == 0) {
                x0 = this.KeyBindingsScrollList;
                goto L_21EB400;
            }
            Pixelfactor.IP.UI.ScrollList<object>.MarkAllItemsAsNeedRefresh(this.KeyBindingsScrollList);
            if (this.KeyBindingsScrollList == 0) {
                x0 = this.KeyBindingsScrollList;
                goto L_21EB400;
            }
            Pixelfactor.IP.UI.ScrollList<object>.RefreshVisibleItems(this.KeyBindingsScrollList); // tail call
            return;
            L_21EB400:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21ECC80 Offset: 0x21ECC80
        protected override void onEnable()
        {
            if ((*(0x3B0C5AC) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Action<object, InputActionChange>));
                goto L_21ECCCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<object, InputActionChange>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.InputSystem.InputSystem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.OnActionChange()));
            *(0x3B0C5AC) = 1;
            x20 = &slot(typeof(System.Action<object, InputActionChange>));
            L_21ECCCC:
            Pixelfactor.IP.UI.Screens.ScreenBase.onEnable(this);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21ECD2C;
            System.Action<object, Int32Enum>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.OnActionChange()));
            if (MEM32(typeof(UnityEngine.InputSystem.InputSystem) + 0xE0) != 0) {
                x20 = x0;
                goto L_21ECD18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.InputSystem.InputSystem));
            x20 = x0;
            L_21ECD18:
            UnityEngine.InputSystem.InputSystem.add_onActionChange(x20); // tail call
            return;
            L_21ECD2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21ECD30 Offset: 0x21ECD30
        protected override void onDisable()
        {
            if ((*(0x3B0C5AD) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Action<object, InputActionChange>));
                goto L_21ECD7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<object, InputActionChange>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.InputSystem.InputSystem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.OnActionChange()));
            *(0x3B0C5AD) = 1;
            x20 = &slot(typeof(System.Action<object, InputActionChange>));
            L_21ECD7C:
            Pixelfactor.IP.UI.Screens.ScreenBase.onDisable(this);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21ECDDC;
            System.Action<object, Int32Enum>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.OnActionChange()));
            if (MEM32(typeof(UnityEngine.InputSystem.InputSystem) + 0xE0) != 0) {
                x20 = x0;
                goto L_21ECDC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.InputSystem.InputSystem));
            x20 = x0;
            L_21ECDC8:
            UnityEngine.InputSystem.InputSystem.remove_onActionChange(x20); // tail call
            return;
            L_21ECDDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21ECDE0 Offset: 0x21ECDE0
        private void OnActionChange(object obj, InputActionChange change)
        {
            if (this.InteractiveRebinder == 0) {
                x0 = this;
                x1 = obj;
                x2 = change;
                goto L_21ECE28;
            }
            if (MEM64(this.InteractiveRebinder + 0x18) == 0) {
                x0 = MEM64(this.InteractiveRebinder + 0x18);
                goto L_21ECE28;
            }
            t1 = UnityEngine.GameObject.get_activeInHierarchy(MEM64(this.InteractiveRebinder + 0x18));
            if (change != 8) goto L_21ECE1C;
            if ((t1 & 1) != 0) goto L_21ECE1C;
            Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.RefreshScrollListVisible(this);
            L_21ECE1C:
            return;
            L_21ECE28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            if (x1 != 1) {
                x19 = x0;
                goto L_21ECE94;
            }
            t2 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(object));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t2;
                goto L_21ECE6C;
            }
            return __cxa_end_catch(x0); // tail call
            L_21ECE6C:
            t3 = __cxa_allocate_exception(8);
            MEM64(t3) = MEM64(x19);
            t4 = __cxa_throw(t3);
            __cxa_end_catch(t4);
            x19 = t4;
            L_21ECE94:
            t5 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t5);
        }

        // RVA: 0x21ECEA0 Offset: 0x21ECEA0
        protected override void refresh()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            t1 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.GetKeyBindingItems(this);
            if (this.KeyBindingsScrollList == 0) {
                x0 = t1;
                goto L_21ECEE0;
            }
            goto MEM64(MEM64(this.KeyBindingsScrollList) + 0x1E8); // indirect jump / switch
            L_21ECEE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21ECEE4 Offset: 0x21ECEE4
        private IEnumerable<KeyBindingWrapper> GetKeyBindingItems()
        {
            if ((*(0x3B0C5AE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.<GetKeyBindingItems>d__16));
                goto L_21ECF18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.<GetKeyBindingItems>d__16));
            *(0x3B0C5AE) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.<GetKeyBindingItems>d__16));
            L_21ECF18:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21ECF64;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x28) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), this);
            return x0;
            L_21ECF64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21ECF9C Offset: 0x21ECF9C
        protected override bool onNavigatingBack()
        {
            if ((*(0x3B0C5AF) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0c000;
                goto L_21ECFC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Cannot continue when actions are bound to the same key." /* string literal */);
            *(0x3B0C5AF) = 1;
            x20 = 0x3b0c000;
            L_21ECFC8:
            t1 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.HasAnyDuplicateBindings(this);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21ED044;
            }
            if (*(0x3B067FC) != 0) goto L_21ECFF4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21ECFF4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_21ED100;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Cannot continue when actions are bound to the same key." /* string literal */, 1, 0, 1, 0, 0x202);
            return 0;
            L_21ED044:
            if (MEM8(x19 + 0xC0) == 0) goto L_21ED050;
            Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsIO.SaveBindings();
            L_21ED050:
            return Pixelfactor.IP.UI.Screens.ScreenBase.onNavigatingBack(x19); // tail call
            L_21ED100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            t2 = __cxa_allocate_exception(8);
            MEM64(t2) = MEM64(x20);
            t3 = __cxa_throw(t2);
            __cxa_end_catch(t3);
            t4 = _Unwind_Resume(t3);
            il2cpp_helper_0x8B290C(t4);
        }

        // RVA: 0x21ED138 Offset: 0x21ED138
        private bool HasAnyDuplicateBindings()
        {
            if ((*(0x3B0C5B0) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21ED198;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingDisplayItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<KeyBindingWrapper>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScrollListItem<KeyBindingWrapper>>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<KeyBindingWrapper>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<KeyBindingWrapper>.get_UIItemPool()));
            *(0x3B0C5B0) = 1;
            L_21ED198:
            if (this.KeyBindingsScrollList == 0) goto L_21ED220;
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List<ScrollListItem<KeyBindingWrapper>>.get_Item()));
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingDisplayItem));
            x8 = this.KeyBindingsScrollList;
            L_21ED1B4:
            if (MEM64(x8 + 0x40) == 0) goto L_21ED220;
            if (x20 >= MEM32(MEM64(x8 + 0x40) + 0x18)) goto L_21ED224;
            if (MEM64(x8 + 0x90) == 0) {
                x0 = MEM64(x8 + 0x90);
                goto L_21ED220;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(x8 + 0x90), x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_21ED220;
            }
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(MEM64(x22) + 0x12C)) {
                x0 = t1;
                x1 = MEM64(x22);
                goto L_21ED240;
            }
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(MEM64(x22) + 0x12C)) - 0x8) != MEM64(x22)) {
                x0 = t1;
                x1 = MEM64(x22);
                goto L_21ED240;
            }
            if (MEM8(t1 + 0x88) != 0) goto L_21ED22C;
            if (this.KeyBindingsScrollList != 0) {
                x0 = t1;
                x1 = MEM64(x22);
                x20 = (x20 + 1);
                x8 = this.KeyBindingsScrollList;
                goto L_21ED1B4;
            }
            x0 = t1;
            x1 = MEM64(x22);
            L_21ED220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21ED224:
            x0 = 0;
            goto L_21ED230;
            L_21ED22C:
            x0 = 1;
            L_21ED230:
            return x0;
            L_21ED240:
            il2cpp_helper_0xB0EE7C(x0);
        }

        // RVA: 0x21ED244 Offset: 0x21ED244
        public override bool AllowNavigateBack()
        {
            if (this.InteractiveRebinder == 0) {
                x0 = this;
                goto L_21ED284;
            }
            if (MEM64(this.InteractiveRebinder + 0x18) == 0) {
                x0 = MEM64(this.InteractiveRebinder + 0x18);
                goto L_21ED284;
            }
            t1 = UnityEngine.GameObject.get_activeInHierarchy(MEM64(this.InteractiveRebinder + 0x18));
            if ((t1 & 1) == 0) {
                x19 = this;
                goto L_21ED274;
            }
            return 0;
            L_21ED274:
            return Pixelfactor.IP.UI.Screens.ScreenBase.AllowNavigateBack(this); // tail call
            L_21ED284:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21ED288 Offset: 0x21ED288
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }

        // RVA: 0x21ED290 Offset: 0x21ED290
        private void <awake>b__9_0()
        {
            if ((*(0x3B0C5B1) & 1) != 0) {
                x19 = this;
                goto L_21ED2D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.OnConfirmBindingsReset()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT("Are you sure you want to reset all input bindings?" /* string literal */);
            *(0x3B0C5B1) = 1;
            L_21ED2D4:
            if (*(0x3B067FC) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
                goto L_21ED2FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            L_21ED2FC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21ED370;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.OnConfirmBindingsReset()));
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21ED370;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Are you sure you want to reset all input bindings?" /* string literal */, 2, x0, 4, 0, 0x202); // tail call
            return;
            L_21ED370:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21ED374 Offset: 0x21ED374
        private void <awake>b__9_1(InteractiveRebinder binder, InputActionRebindingExtensions.RebindingOperation bindingOperation)
        {
            Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingsScreen.RefreshScrollListVisible(this); // tail call
            return;
        }
    }
}
