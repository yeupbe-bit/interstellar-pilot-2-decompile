// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.KeyBindings
// TypeDefIndex: 680
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.KeyBindings
{
    public static class KeyBindingHelper
    {
        // ---- Fields ----
        public const string KeyboardAndMouseGroup = "";
        public const string UnboundText = "[Unset]";
        public const string ClearedKeyboardPath = "";
        public const int KeyboardSingularBindingIndex = 0;
        public const int KeyboardCompositeBindingIndex = 1;
        public const InputBinding.DisplayStringOptions displayStringOptions = 0;

        // ---- Methods ----

        // RVA: 0x21E9AA4 Offset: 0x21E9AA4
        public static bool DoesActionHaveCompositeKeyboardInput(InputAction action)
        {
            if ((*(0x3B0C59C) & 1) != 0) {
                x0 = action;
                x19 = action;
                x20 = (sp + 0x60);
                goto L_21E9AF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B0C59C) = 1;
            x20 = (sp + 0x60);
            L_21E9AF0:
            local_c0 = 0;
            local_c8 = 0;
            local_b0 = 0;
            MEM64(x20 + 0x30) = f0;
            MEM64(x20 + 0x38) = f0;
            local_70 = f0;
            local_78 = f0;
            local_60 = f0;
            if (action == 0) goto L_21E9C78;
            t1 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_c0 = t1;
            local_c8 = x1;
            if ((x1 >> 32) < 4) goto L_21E9C60;
            t2 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_c0 = t2;
            local_c8 = x1;
            t3 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0xc0), 0);
            memcpy((sp + 0x60), (sp + 8), 0x58);
            t4 = UnityEngine.InputSystem.InputBinding.get_isComposite((sp + 0x60));
            if ((t4 & 1) != 0) {
                x0 = 0;
                goto L_21E9C64;
            }
            t5 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_c0 = t5;
            local_c8 = x1;
            t6 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0xc0), 0);
            memcpy((sp + 0x60), (sp + 8), 0x58);
            t7 = System.String.op_Equality(local_88, "" /* string literal */);
            if ((t7 & 1) == 0) {
                x0 = 0;
                goto L_21E9C64;
            }
            t8 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_c0 = t8;
            local_c8 = x1;
            t9 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0xc0), 1);
            memcpy((sp + 0x60), (sp + 8), 0x58);
            t10 = UnityEngine.InputSystem.InputBinding.get_isComposite((sp + 0x60));
            if ((t10 & 1) == 0) goto L_21E9C60;
            t11 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_c0 = t11;
            local_c8 = x1;
            t12 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0xc0), 2);
            memcpy((sp + 0x60), (sp + 8), 0x58);
            t13 = System.String.op_Equality(local_88, "" /* string literal */);
            x0 = t13;
            goto L_21E9C64;
            L_21E9C60:
            x0 = 0;
            L_21E9C64:
            return (x0 & 1);
            L_21E9C78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EBE84 Offset: 0x21EBE84
        public static void EraseAllBindings(InputAction action)
        {
            if ((*(0x3B0C59D) & 1) != 0) {
                x0 = action;
                x19 = action;
                goto L_21EBEB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Count()));
            *(0x3B0C59D) = 1;
            L_21EBEB0:
            if (action == 0) goto L_21EBF04;
            UnityEngine.InputSystem.InputAction.get_bindings(action);
            if ((x1 >> 32) < 1) goto L_21EBEF8;
            x20 = 0;
            L_21EBED0:
            Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.EraseBinding(action, x20);
            UnityEngine.InputSystem.InputAction.get_bindings(action);
            if ((x20 + 1) < (x1 >> 32)) {
                x20 = (x20 + 1);
                goto L_21EBED0;
            }
            L_21EBEF8:
            return;
            L_21EBF04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EC080 Offset: 0x21EC080
        public static void RemoveAllBindingOverrides(InputActionAsset inputActionAsset, string actionMapName)
        {
            if ((*(0x3B0C59E) & 1) != 0) {
                x0 = inputActionAsset;
                x1 = actionMapName;
                x19 = actionMapName;
                x20 = inputActionAsset;
                goto L_21EC0DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputAction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputAction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputAction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputAction>.GetEnumerator()));
            *(0x3B0C59E) = 1;
            L_21EC0DC:
            local_20 = 0;
            local_28 = 0;
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (inputActionAsset == 0) goto L_21EC18C;
            t1 = UnityEngine.InputSystem.InputActionAsset.FindActionMap(inputActionAsset, actionMapName, 0);
            if (t1 == 0) goto L_21EC178;
            t2 = UnityEngine.InputSystem.InputActionMap.get_actions(t1);
            local_8 = t2;
            local_10 = x1;
            t3 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<object>.GetEnumerator((sp + 8));
            x0 = t3;
            x19 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputAction>.Dispose()));
            x20 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputAction>.MoveNext()));
            x21 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputAction>.get_Current()));
            L_21EC144:
            t4 = UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<object>.MoveNext((sp + 0x18));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21EC16C;
            }
            t5 = UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<object>.get_Current((sp + 0x18));
            Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.RemoveBindingOverride(t5, 0);
            goto L_21EC144;
            L_21EC16C:
            UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<object>.Dispose((sp + 0x18));
            L_21EC178:
            return;
            L_21EC18C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21EC194:
            if (x1 != 1) {
                x20 = x0;
                x21 = x19;
                goto L_21EC1CC;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<object>.Dispose((sp + 0x18));
            if (MEM64(t6) == 0) goto L_21EC178;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            x21 = x19;
            L_21EC1CC:
            x19 = 0;
            goto L_21EC1D8;
            L_21EC1D8:
            UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<object>.Dispose((sp + 0x18));
            if (x19 != 0) goto L_21EC1F0;
            _Unwind_Resume(x20);
            L_21EC1F0:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21EA3C8 Offset: 0x21EA3C8
        public static void EraseBinding(InputAction action, int bindingIndex)
        {
            if ((*(0x3B0C59F) & 1) != 0) {
                x0 = action;
                x1 = bindingIndex;
                x19 = action;
                x20 = bindingIndex;
                x21 = (sp + 0x110);
                goto L_21EA420;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B0C59F) = 1;
            x21 = (sp + 0x110);
            L_21EA420:
            local_238 = 0;
            local_230 = 0;
            local_220 = 0;
            local_1c0 = 0;
            local_160 = 0;
            MEM64(x21 + 0xF0) = f0;
            MEM64(x21 + 0xF8) = f0;
            MEM64(x21 + 0xD0) = f0;
            MEM64(x21 + 0xD8) = f0;
            MEM64(x21 + 0xC0) = f0;
            MEM64(x21 + 0x90) = f0;
            MEM64(x21 + 0x98) = f0;
            MEM64(x21 + 0x70) = f0;
            MEM64(x21 + 0x78) = f0;
            MEM64(x21 + 0x60) = f0;
            MEM64(x21 + 0x30) = f0;
            MEM64(x21 + 0x38) = f0;
            MEM64(x21 + 0x10) = f0;
            MEM64(x21 + 0x18) = f0;
            MEM64(x21) = f0;
            if (action == 0) goto L_21EA648;
            t1 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_238 = x1;
            local_230 = t1;
            t2 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0x230), bindingIndex);
            memcpy((sp + 0x1d0), (sp + 0xb8), 0x58);
            t3 = UnityEngine.InputSystem.InputBinding.get_isComposite((sp + 0x1d0));
            if ((t3 & 1) == 0) {
                x22 = &slot("" /* string literal */);
                x23 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
                goto L_21EA5C0;
            }
            t4 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_238 = x1;
            local_230 = t4;
            if ((bindingIndex + 1) >= (x1 >> 32)) goto L_21EA630;
            x20 = (bindingIndex + 1);
            x21 = ((sp + 0x170) + 0x40);
            x22 = &slot("" /* string literal */);
            x23 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            L_21EA4E4:
            t5 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_238 = x1;
            local_230 = t5;
            t6 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0x230), x20);
            memcpy((sp + 0x1d0), (sp + 0xb8), 0x58);
            t7 = UnityEngine.InputSystem.InputBinding.get_isPartOfComposite((sp + 0x1d0));
            if ((t7 & 1) == 0) goto L_21EA630;
            t8 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_238 = x1;
            local_230 = t8;
            t9 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0x230), x20);
            memcpy((sp + 0x170), (sp + 0xb8), 0x58);
            local_1b0 = MEM64(x22);
            IL2CPP_WRITE_BARRIER(x21, MEM64(x22));
            memcpy((sp + 0x60), (sp + 0x170), 0x58);
            UnityEngine.InputSystem.InputActionRebindingExtensions.ApplyBindingOverride(action, x20, (sp + 0x60));
            t10 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_238 = x1;
            local_230 = t10;
            if ((x20 + 1) < (x1 >> 32)) {
                x20 = (x20 + 1);
                goto L_21EA4E4;
            }
            goto L_21EA630;
            L_21EA5C0:
            t11 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_238 = x1;
            local_230 = t11;
            t12 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0x230), x20);
            memcpy((sp + 0x110), (sp + 0xb8), 0x58);
            local_150 = MEM64(x22);
            IL2CPP_WRITE_BARRIER(((sp + 0x110) + 0x40), MEM64(x22));
            memcpy((sp + 8), (sp + 0x110), 0x58);
            UnityEngine.InputSystem.InputActionRebindingExtensions.ApplyBindingOverride(action, x20, (sp + 8));
            L_21EA630:
            return;
            L_21EA648:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EBCFC Offset: 0x21EBCFC
        public static void RemoveBindingOverride(InputAction action, string group)
        {
            if ((*(0x3B0C5A0) & 1) != 0) {
                x0 = action;
                x1 = group;
                x19 = group;
                x20 = action;
                goto L_21EBD4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B0C5A0) = 1;
            L_21EBD4C:
            local_60 = 0;
            local_68 = 0;
            if (action == 0) goto L_21EBE48;
            t1 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_60 = t1;
            local_68 = x1;
            if ((x1 >> 32) < 1) goto L_21EBE34;
            x21 = 0;
            x22 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            x23 = &slot("" /* string literal */);
            L_21EBD84:
            t2 = System.String.IsNullOrWhiteSpace(group);
            if ((t2 & 1) != 0) goto L_21EBE04;
            t3 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_60 = t3;
            local_68 = x1;
            UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0x60), x21);
            t4 = System.String.op_Equality(local_30, MEM64(x23));
            if ((t4 & 1) != 0) goto L_21EBE04;
            t5 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_60 = t5;
            local_68 = x1;
            UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0x60), x21);
            t6 = System.String.op_Equality(local_30, MEM64(x23));
            if ((t6 & 1) == 0) goto L_21EBE14;
            L_21EBE04:
            UnityEngine.InputSystem.InputActionRebindingExtensions.RemoveBindingOverride(action, x21);
            L_21EBE14:
            t7 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_60 = t7;
            local_68 = x1;
            if ((x21 + 1) < (x1 >> 32)) {
                x21 = (x21 + 1);
                goto L_21EBD84;
            }
            L_21EBE34:
            return;
            L_21EBE48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EAB00 Offset: 0x21EAB00
        public static string GetDisplayString(InputAction action, out string deviceLayoutName, out string controlPath)
        {
            if ((*(0x3B0C5A1) & 1) != 0) {
                x19 = controlPath;
                x2 = controlPath;
                x20 = deviceLayoutName;
                x21 = action;
                x22 = (sp + 0x70);
                goto L_21EAB6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT("[Unset]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B0C5A1) = 1;
            x22 = (sp + 0x70);
            L_21EAB6C:
            local_c0 = 0;
            local_60 = 0;
            local_68 = 0;
            MEM64(x22 + 0x30) = f0;
            MEM64(x22 + 0x38) = f0;
            MEM64(x22 + 0x20) = f0;
            local_70 = f0;
            local_78 = f0;
            MEM64(deviceLayoutName) = 0;
            IL2CPP_WRITE_BARRIER(deviceLayoutName, 0);
            MEM64(controlPath) = 0;
            IL2CPP_WRITE_BARRIER(controlPath, 0);
            if (action == 0) {
                x23 = &slot("[Unset]" /* string literal */);
                goto L_21EACD0;
            }
            t1 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.DoesActionHaveCompositeKeyboardInput(action);
            if ((t1 & 1) == 0) {
                x23 = &slot("[Unset]" /* string literal */);
                goto L_21EACAC;
            }
            t2 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_60 = t2;
            local_68 = x1;
            if ((x1 >> 32) < 1) {
                x23 = &slot("[Unset]" /* string literal */);
                goto L_21EACD0;
            }
            x22 = 0;
            x23 = &slot("[Unset]" /* string literal */);
            x24 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            x25 = &slot("" /* string literal */);
            L_21EABEC:
            t3 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_60 = t3;
            local_68 = x1;
            t4 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0x60), x22);
            memcpy((sp + 0x70), (sp + 8), 0x58);
            t5 = System.String.op_Inequality(local_98, MEM64(x25));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_21EAC48;
            }
            t6 = System.String.op_Inequality(local_98, MEM64(x25));
            if ((t6 & 1) != 0) goto L_21EAC88;
            x0 = t6;
            L_21EAC48:
            t7 = UnityEngine.InputSystem.InputBinding.get_isComposite((sp + 0x70));
            if ((t7 & 1) != 0) {
                x0 = t7;
                goto L_21EAC68;
            }
            t8 = UnityEngine.InputSystem.InputBinding.get_isPartOfComposite((sp + 0x70));
            if ((t8 & 1) == 0) goto L_21EAC78;
            x0 = t8;
            L_21EAC68:
            t9 = UnityEngine.InputSystem.InputBinding.get_isComposite((sp + 0x70));
            if ((t9 & 1) == 0) goto L_21EAC88;
            L_21EAC78:
            t10 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.IsEmptyBinding(action, x22);
            if ((t10 & 1) == 0) goto L_21EACF0;
            L_21EAC88:
            t11 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_60 = t11;
            local_68 = x1;
            if ((x22 + 1) < (x1 >> 32)) {
                x22 = (x22 + 1);
                goto L_21EABEC;
            }
            goto L_21EACD0;
            L_21EACAC:
            t12 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.GetBindingIndex(action);
            if (t12 == 1) goto L_21EACD0;
            t13 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.IsEmptyBinding(action, t12);
            if ((t13 & 1) == 0) {
                x22 = t12;
                goto L_21EACF0;
            }
            L_21EACD0:
            x0 = MEM64(x23);
            L_21EACD4:
            return x0;
            L_21EACF0:
            t14 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.GetBindingDisplayStringWrapper(action, x22, deviceLayoutName, controlPath, 0);
            x0 = t14;
            goto L_21EACD4;
        }

        // RVA: 0x21EC3B0 Offset: 0x21EC3B0
        public static string GetBindingDisplayStringWrapper(InputAction action, int bindingIndex, out string deviceLayoutName, out string controlPath, InputBinding.DisplayStringOptions displayStringOptions)
        {
            if ((*(0x3B0C5A2) & 1) != 0) {
                x19 = displayStringOptions;
                x20 = controlPath;
                x21 = deviceLayoutName;
                x22 = bindingIndex;
                x23 = action;
                x24 = &slot("Space" /* string literal */);
                x25 = &slot(" " /* string literal */);
                goto L_21EC414;
            }
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Space" /* string literal */);
            *(0x3B0C5A2) = 1;
            x24 = &slot("Space" /* string literal */);
            x25 = &slot(" " /* string literal */);
            L_21EC414:
            t1 = UnityEngine.InputSystem.InputActionRebindingExtensions.GetBindingDisplayString(action, bindingIndex, deviceLayoutName, controlPath, displayStringOptions);
            t2 = System.String.op_Equality(t1, MEM64(x25));
            return ((t2 & 1) != 0 ? MEM64(x24) : t1);
        }

        // RVA: 0x21EC1FC Offset: 0x21EC1FC
        public static bool IsEmptyBinding(InputAction action, int bindingIndex)
        {
            L_21EC1FC:
            if ((*(0x3B0C5A3) & 1) != 0) {
                x19 = x1;
                x20 = x0;
                x21 = (sp + 0x60);
                goto L_21EC250;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            *(0x3B0C5A3) = 1;
            x19 = x1;
            x20 = x0;
            x21 = (sp + 0x60);
            L_21EC250:
            local_c0 = 0;
            local_c8 = 0;
            local_b0 = 0;
            MEM64(x21 + 0x30) = f0;
            MEM64(x21 + 0x38) = f0;
            local_70 = f0;
            local_78 = f0;
            local_60 = f0;
            if (x20 == 0) goto L_21EC3AC;
            t1 = UnityEngine.InputSystem.InputAction.get_bindings(x20);
            local_c0 = t1;
            local_c8 = x1;
            t2 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0xc0), x19);
            memcpy((sp + 0x60), (sp + 8), 0x58);
            t3 = UnityEngine.InputSystem.InputBinding.get_isComposite((sp + 0x60));
            if ((t3 & 1) == 0) {
                x22 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
                goto L_21EC338;
            }
            x21 = (x19 + 1);
            x22 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            L_21EC2BC:
            t4 = UnityEngine.InputSystem.InputAction.get_bindings(x20);
            local_c0 = t4;
            local_c8 = x1;
            if (x21 >= (x1 >> 32)) goto L_21EC338;
            t5 = UnityEngine.InputSystem.InputAction.get_bindings(x20);
            local_c0 = t5;
            local_c8 = x1;
            t6 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0xc0), x21);
            memcpy((sp + 0x60), (sp + 8), 0x58);
            t7 = UnityEngine.InputSystem.InputBinding.get_isPartOfComposite((sp + 0x60));
            if ((t7 & 1) == 0) goto L_21EC338;
            t8 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.IsEmptyBinding(x20, x21);
            if ((t8 & 1) == 0) {
                x21 = (x21 + 1);
                goto L_21EC2BC;
            }
            x0 = 1;
            goto L_21EC394;
            L_21EC338:
            t9 = UnityEngine.InputSystem.InputAction.get_bindings(x20);
            local_c0 = t9;
            local_c8 = x1;
            t10 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0xc0), x19);
            memcpy((sp + 0x60), (sp + 8), 0x58);
            t11 = UnityEngine.InputSystem.InputBinding.get_effectivePath((sp + 0x60));
            t12 = System.String.op_Equality(t11, MEM64(MEM64(typeof(string) + 0xB8)));
            x0 = t12;
            L_21EC394:
            return (x0 & 1);
            L_21EC3AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EC464 Offset: 0x21EC464
        public static int GetBindingIndex(InputAction inputAction)
        {
            if ((*(0x3B0C5A4) & 1) != 0) {
                x19 = inputAction;
                x20 = 0x3b0c000;
                goto L_21EC4B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B0C5A4) = 1;
            x20 = 0x3b0c000;
            L_21EC4B0:
            local_60 = 0;
            local_68 = 0;
            if (inputAction == 0) goto L_21EC4D0;
            t1 = UnityEngine.InputSystem.InputAction.get_bindings(inputAction);
            local_60 = t1;
            local_68 = x1;
            if ((x1 >> 32) != 0) goto L_21EC4EC;
            L_21EC4D0:
            x20 = -1;
            L_21EC4D4:
            return x20;
            L_21EC4EC:
            t2 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.DoesActionHaveCompositeKeyboardInput(inputAction);
            if ((t2 & 1) == 0) goto L_21EC50C;
            t3 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.IsEmptyBinding(inputAction, 0);
            x20 = (t3 & 1);
            goto L_21EC4D4;
            L_21EC50C:
            t4 = UnityEngine.InputSystem.InputAction.get_bindings(inputAction);
            local_60 = t4;
            local_68 = x1;
            if ((x1 >> 32) < 1) goto L_21EC4D0;
            x20 = 0;
            x21 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            x22 = &slot("" /* string literal */);
            L_21EC53C:
            t5 = UnityEngine.InputSystem.InputAction.get_bindings(inputAction);
            local_60 = t5;
            local_68 = x1;
            UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0x60), x20);
            t6 = System.String.op_Equality(local_30, MEM64(x22));
            if ((t6 & 1) != 0) goto L_21EC4D4;
            t7 = UnityEngine.InputSystem.InputAction.get_bindings(inputAction);
            local_60 = t7;
            local_68 = x1;
            UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0x60), x20);
            t8 = System.String.op_Equality(local_30, MEM64(x22));
            if ((t8 & 1) != 0) goto L_21EC4D4;
            t9 = UnityEngine.InputSystem.InputAction.get_bindings(inputAction);
            local_60 = t9;
            local_68 = x1;
            if ((x20 + 1) < (x1 >> 32)) {
                x20 = (x20 + 1);
                goto L_21EC53C;
            }
            goto L_21EC4D0;
        }

        // RVA: 0x21EB68C Offset: 0x21EB68C
        public static bool HasDuplicateBinding(InputAction action, InputActionAsset inputActionAsset, string actionMapName)
        {
            if ((*(0x3B0C5A5) & 1) != 0) {
                x0 = action;
                x1 = inputActionAsset;
                x19 = action;
                x2 = actionMapName;
                x20 = actionMapName;
                x21 = inputActionAsset;
                x22 = 0x3b0c000;
                x26 = (sp + 0x120);
                goto L_21EB72C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputAction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputAction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputAction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputAction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.GetEnumerator()));
            *(0x3B0C5A5) = 1;
            x22 = 0x3b0c000;
            x26 = (sp + 0x120);
            L_21EB72C:
            local_250 = 0;
            local_248 = 0;
            local_240 = 0;
            local_238 = 0;
            local_230 = 0;
            local_220 = 0;
            local_1b8 = 0;
            local_1c0 = 0;
            local_1a8 = 0;
            local_1b0 = 0;
            local_1a0 = 0;
            local_188 = 0;
            local_190 = 0;
            local_180 = 0;
            local_170 = 0;
            MEM64(x26 + 0xE0) = f0;
            MEM64(x26 + 0xE8) = f0;
            MEM64(x26 + 0xC0) = f0;
            MEM64(x26 + 0xC8) = f0;
            MEM64(x26 + 0xB0) = f0;
            MEM64(x26 + 0x30) = f0;
            MEM64(x26 + 0x38) = f0;
            MEM64(x26 + 0x10) = f0;
            MEM64(x26 + 0x18) = f0;
            MEM64(x26) = f0;
            if (inputActionAsset == 0) goto L_21EBB98;
            t1 = UnityEngine.InputSystem.InputActionAsset.FindActionMap(inputActionAsset, actionMapName, 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_21EBB50;
            }
            if (action == 0) {
                x0 = t1;
                goto L_21EBB98;
            }
            t2 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_238 = x1;
            local_230 = t2;
            t3 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.GetEnumerator((sp + 0x230));
            MEM64(x26 + 0x120) = local_c8;
            local_250 = local_d8;
            x0 = t3;
            x20 = t1;
            x24 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputAction>.MoveNext()));
            x25 = 0;
            x27 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.get_Current()));
            x28 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputAction>.get_Current()));
            L_21EB800:
            t4 = UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.MoveNext((sp + 0x240));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21EBB2C;
            }
            t5 = UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.get_Current((sp + 0x240));
            memcpy((sp + 0x1d0), (sp + 0xc8), 0x58);
            t6 = UnityEngine.InputSystem.InputBinding.get_isPartOfComposite((sp + 0x1d0));
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_21EB800;
            }
            t7 = UnityEngine.InputSystem.InputBinding.get_isComposite((sp + 0x1d0));
            if ((t7 & 1) != 0) {
                x0 = t7;
                goto L_21EB868;
            }
            t8 = UnityEngine.InputSystem.InputBinding.get_effectivePath((sp + 0x1d0));
            t9 = System.String.IsNullOrWhiteSpace(t8);
            if ((t9 & 1) != 0) {
                x0 = t9;
                goto L_21EB800;
            }
            x0 = t9;
            L_21EB868:
            memcpy((sp + 0x70), (sp + 0x1d0), 0x58);
            t10 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.GetBindingEffectivePath(action, (sp + 0x70));
            t11 = System.String.IsNullOrEmpty(t10);
            if ((t11 & 1) != 0) {
                x0 = t11;
                goto L_21EB800;
            }
            t12 = UnityEngine.InputSystem.InputActionMap.get_actions(x20);
            local_1a0 = t12;
            local_1a8 = x1;
            t13 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<object>.GetEnumerator((sp + 0x1a0));
            MEM64(x26 + 0x90) = local_c8;
            local_1c0 = local_d8;
            x0 = t13;
            x21 = t10;
            L_21EB8D0:
            t14 = UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<object>.MoveNext((sp + 0x1b0));
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_21EBA70;
            }
            t15 = UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<object>.get_Current((sp + 0x1b0));
            if (t15 == action) {
                x0 = t15;
                goto L_21EB8D0;
            }
            if (t15 == 0) {
                x0 = t15;
                goto L_21EBAD4;
            }
            t16 = UnityEngine.InputSystem.InputAction.get_bindings(t15);
            local_238 = x1;
            local_230 = t16;
            t17 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.GetEnumerator((sp + 0x230));
            MEM64(x26 + 0x60) = local_c8;
            local_190 = local_d8;
            x0 = t17;
            x22 = t15;
            L_21EB93C:
            t18 = UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.MoveNext((sp + 0x180));
            if ((t18 & 1) == 0) {
                x0 = t18;
                goto L_21EB9F4;
            }
            t19 = UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.get_Current((sp + 0x180));
            memcpy((sp + 0x120), (sp + 0xc8), 0x58);
            t20 = UnityEngine.InputSystem.InputBinding.get_isPartOfComposite((sp + 0x120));
            if ((t20 & 1) != 0) {
                x0 = t20;
                goto L_21EB93C;
            }
            t21 = UnityEngine.InputSystem.InputBinding.get_isComposite((sp + 0x120));
            if ((t21 & 1) != 0) {
                x0 = t21;
                goto L_21EB9A4;
            }
            t22 = UnityEngine.InputSystem.InputBinding.get_effectivePath((sp + 0x120));
            t23 = System.String.IsNullOrWhiteSpace(t22);
            if ((t23 & 1) != 0) {
                x0 = t23;
                goto L_21EB93C;
            }
            x0 = t23;
            L_21EB9A4:
            memcpy((sp + 0x18), (sp + 0x120), 0x58);
            t24 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.GetBindingEffectivePath(x22, (sp + 0x18));
            t25 = System.String.IsNullOrEmpty(t24);
            if ((t25 & 1) != 0) {
                x0 = t25;
                goto L_21EB93C;
            }
            t26 = System.String.op_Equality(t24, x21);
            if ((t26 & 1) == 0) {
                x0 = t26;
                goto L_21EB93C;
            }
            x0 = t26;
            x22 = 0;
            x23 = 11;
            x25 = 1;
            goto L_21EB9FC;
            L_21EB9F4:
            x22 = 0;
            x23 = 6;
            L_21EB9FC:
            UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.Dispose((sp + 0x180));
            if (x22 != 0) goto L_21EBAC8;
            if (x23 == 6) goto L_21EB8D0;
            if (x23 == 0) goto L_21EB8D0;
            goto L_21EBAA0;
            L_21EBA70:
            x21 = 0;
            x23 = 3;
            L_21EBA78:
            UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<object>.Dispose((sp + 0x1b0));
            if (x21 != 0) goto L_21EBBA4;
            if (x23 == 3) goto L_21EB800;
            if (x23 == 0) goto L_21EB800;
            goto L_21EBB30;
            L_21EBAA0:
            x21 = 0;
            goto L_21EBA78;
            L_21EBAC8:
            il2cpp_helper_0xAF5570(x22);
            goto L_21EBBA4;
            L_21EBAD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21EBBAC;
            L_21EBB2C:
            x23 = 12;
            L_21EBB30:
            UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.Dispose((sp + 0x240));
            L_21EBB44:
            x0 = (x25 & (x23 == 11 ? 1 : 0));
            L_21EBB50:
            return x0;
            L_21EBB98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            il2cpp_helper_0xAF5570(x22);
            L_21EBBA4:
            il2cpp_helper_0xAF5570(x21);
            L_21EBBAC:
            goto L_21EBBE8;
            L_21EBBE8:
            if (x1 != 1) {
                x23 = x0;
                goto L_21EBC24;
            }
            t27 = __cxa_begin_catch(x0);
            t28 = __cxa_end_catch(t27);
            UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.Dispose((sp + 0x240));
            if (MEM64(t27) != 0) {
                x19 = MEM64(t27);
                goto L_21EBC2C;
            }
            x23 = 0;
            goto L_21EBB44;
            L_21EBC24:
            x19 = 0;
            goto L_21EBC38;
            L_21EBC2C:
            il2cpp_helper_0xAF5570(x19);
            x23 = x0;
            L_21EBC38:
            UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<InputBinding>.Dispose((sp + 0x240));
            if (x19 != 0) goto L_21EBC58;
            _Unwind_Resume(x23);
            L_21EBC58:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21EC5D0 Offset: 0x21EC5D0
        private static string GetBindingEffectivePath(InputAction action, InputBinding binding)
        {
            if ((*(0x3B0C5A6) & 1) != 0) {
                x1 = binding;
                x19 = action;
                x20 = binding;
                x21 = (sp + 0x60);
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.<>c__DisplayClass16_0));
                goto L_21EC660;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Predicate<InputBinding>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.<>c__DisplayClass16_0.<GetBindingEffectivePath>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.<>c__DisplayClass16_0));
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B0C5A6) = 1;
            x21 = (sp + 0x60);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.<>c__DisplayClass16_0));
            L_21EC660:
            local_c0 = 0;
            local_c8 = 0;
            local_b0 = 0;
            MEM64(x21 + 0x30) = f0;
            MEM64(x21 + 0x38) = f0;
            local_70 = f0;
            local_78 = f0;
            local_60 = f0;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21EC838;
            System.Object.ctor(x0);
            memmove((x0 + 0x10), binding, 0x58);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), 0);
            t1 = UnityEngine.InputSystem.InputBinding.get_isPartOfComposite((x0 + 0x10));
            if ((t1 & 1) != 0) {
                x22 = (x0 + 0x10);
                goto L_21EC804;
            }
            t2 = UnityEngine.InputSystem.InputBinding.get_isComposite((x0 + 0x10));
            if ((t2 & 1) == 0) {
                x22 = (x0 + 0x10);
                goto L_21EC804;
            }
            if (action == 0) {
                x0 = t2;
                goto L_21EC838;
            }
            t3 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_c0 = t3;
            local_c8 = x1;
            il2cpp_helper_0xB0EBB0(typeof(System.Predicate<InputBinding>));
            if (x0 == 0) goto L_21EC838;
            System.Predicate<InputBinding>.ctor(x0, x0, methodof(Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.<>c__DisplayClass16_0.<GetBindingEffectivePath>b__0()));
            t4 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.IndexOf((sp + 0xc0), x0);
            t5 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_c0 = t5;
            local_c8 = x1;
            if ((t4 + 1) >= (x1 >> 32)) {
                x20 = "" /* string literal */;
                goto L_21EC814;
            }
            x20 = "" /* string literal */;
            x21 = (t4 + 1);
            x22 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            L_21EC764:
            t6 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_c0 = t6;
            local_c8 = x1;
            t7 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0xc0), x21);
            memcpy((sp + 0x60), (sp + 8), 0x58);
            t8 = UnityEngine.InputSystem.InputBinding.get_isPartOfComposite((sp + 0x60));
            if ((t8 & 1) == 0) goto L_21EC814;
            t9 = UnityEngine.InputSystem.InputBinding.get_effectivePath((sp + 0x60));
            t10 = System.String.IsNullOrWhiteSpace(t9);
            if ((t10 & 1) != 0) goto L_21EC830;
            t11 = UnityEngine.InputSystem.InputBinding.get_effectivePath((sp + 0x60));
            t12 = System.String.Concat(x20, t11);
            t13 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_c0 = t13;
            local_c8 = x1;
            if ((x21 + 1) < (x1 >> 32)) {
                x20 = t12;
                x21 = (x21 + 1);
                goto L_21EC764;
            }
            x20 = t12;
            goto L_21EC814;
            L_21EC804:
            t14 = UnityEngine.InputSystem.InputBinding.get_effectivePath(x22);
            x20 = t14;
            L_21EC814:
            return x20;
            L_21EC830:
            x20 = 0;
            goto L_21EC814;
            L_21EC838:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
