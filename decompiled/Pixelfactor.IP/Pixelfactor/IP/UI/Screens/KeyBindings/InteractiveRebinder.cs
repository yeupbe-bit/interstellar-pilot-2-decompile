// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.KeyBindings
// TypeDefIndex: 677
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.KeyBindings
{
    public class InteractiveRebinder : MonoBehaviour
    {
        // ---- Fields ----
        private GameObject overlayTarget; // 0x18
        private TextMeshProUGUI textPrompt; // 0x20
        private InputActionRebindingExtensions.RebindingOperation rebindOperation; // 0x28
        public InteractiveRebinder.InteractiveRebindEvent RebindStartEvent; // 0x30
        public InteractiveRebinder.InteractiveRebindEvent RebindStopEvent; // 0x38
        public InteractiveRebinder.InteractiveRebindEvent RebindCompleteEvent; // 0x40
        private int rebindCount; // 0x48

        // ---- Methods ----

        // RVA: 0x21E9948 Offset: 0x21E9948
        public bool get_IsBinding()
        {
            if (this.overlayTarget == 0) {
                x0 = this.overlayTarget;
                goto L_21E9960;
            }
            return UnityEngine.GameObject.get_activeInHierarchy(this.overlayTarget); // tail call
            L_21E9960:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E9964 Offset: 0x21E9964
        public void StartInteractiveRebind(InputAction action)
        {
            if ((*(0x3B0C58A) & 1) != 0) {
                x1 = action;
                x19 = action;
                x20 = this;
                x21 = (sp + 0x70);
                goto L_21E99AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            *(0x3B0C58A) = 1;
            x21 = (sp + 0x70);
            L_21E99AC:
            local_c0 = 0;
            local_60 = 0;
            local_68 = 0;
            MEM64(x21 + 0x30) = f0;
            MEM64(x21 + 0x38) = f0;
            MEM64(x21 + 0x20) = f0;
            local_70 = f0;
            local_78 = f0;
            this.rebindCount = 0;
            t1 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.DoesActionHaveCompositeKeyboardInput(action);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21E99E4;
            }
            x0 = this;
            x1 = action;
            x2 = 0;
            goto L_21E9A84;
            L_21E99E4:
            if (action == 0) goto L_21E9AA0;
            t2 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_60 = t2;
            local_68 = x1;
            if ((x1 >> 32) < 1) goto L_21E9A8C;
            x21 = 0;
            x22 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            L_21E9A10:
            t3 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_60 = t3;
            local_68 = x1;
            t4 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0x60), x21);
            memcpy((sp + 0x70), (sp + 8), 0x58);
            t5 = UnityEngine.InputSystem.InputBinding.get_isComposite((sp + 0x70));
            if ((t5 & 1) == 0) goto L_21E9A78;
            t6 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_60 = t6;
            local_68 = x1;
            if ((x21 + 1) < (x1 >> 32)) {
                x21 = (x21 + 1);
                goto L_21E9A10;
            }
            goto L_21E9A8C;
            L_21E9A78:
            x0 = this;
            x1 = action;
            x2 = x21;
            L_21E9A84:
            Pixelfactor.IP.UI.Screens.KeyBindings.InteractiveRebinder.PerformInteractiveRebind(this, action, x2, 0);
            L_21E9A8C:
            return;
            L_21E9AA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E9EA4 Offset: 0x21E9EA4
        public void StartCompositeInteractiveRebind(InputAction action)
        {
            this.rebindCount = 0;
            t1 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.DoesActionHaveCompositeKeyboardInput(action);
            if ((t1 & 1) == 0) goto L_21E9EE0;
            Pixelfactor.IP.UI.Screens.KeyBindings.InteractiveRebinder.PerformInteractiveRebind(this, action, 2, 1); // tail call
            return;
            L_21E9EE0:
            return;
        }

        // RVA: 0x21E9C7C Offset: 0x21E9C7C
        private void PerformInteractiveRebind(InputAction action, int bindingIndex, bool allCompositeParts = False)
        {
            if ((*(0x3B0C58B) & 1) != 0) {
                x1 = action;
                x19 = this;
                x2 = bindingIndex;
                x20 = bindingIndex;
                x22 = action;
                x23 = allCompositeParts;
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.KeyBindings.InteractiveRebinder.<>c__DisplayClass13_0));
                x3 = allCompositeParts;
                goto L_21E9CF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<InputActionRebindingExtensions.RebindingOperation>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.KeyBindings.InteractiveRebinder.<>c__DisplayClass13_0.<PerformInteractiveRebind>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.KeyBindings.InteractiveRebinder.<>c__DisplayClass13_0.<PerformInteractiveRebind>b__2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.KeyBindings.InteractiveRebinder.<>c__DisplayClass13_0));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<InteractiveRebinder, InputActionRebindingExtensions.RebindingOperation>.Invoke()));
            *(0x3B0C58B) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.KeyBindings.InteractiveRebinder.<>c__DisplayClass13_0));
            L_21E9CF4:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_21E9EA0;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this);
            MEM64(x0 + 0x18) = action;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), action);
            MEM8((x0 + 0x18) + 0x8) = (allCompositeParts & 1);
            MEM32((x0 + 0x18) + 0xC) = bindingIndex;
            if (this.rebindOperation == 0) {
                x20 = (this + 0x28);
                x21 = x0;
                x23 = (x0 + 0x18);
                goto L_21E9D50;
            }
            UnityEngine.InputSystem.InputActionRebindingExtensions.RebindingOperation.Cancel(this.rebindOperation);
            x20 = (this + 0x28);
            x21 = x0;
            x23 = (x0 + 0x18);
            L_21E9D50:
            if (MEM64(x23) == 0) {
                x0 = MEM64(x23);
                goto L_21E9EA0;
            }
            UnityEngine.InputSystem.InputAction.Disable(MEM64(x23));
            t1 = UnityEngine.InputSystem.InputActionRebindingExtensions.PerformInteractiveRebinding(MEM64(x21 + 0x18), MEM32(x21 + 0x24));
            if (t1 == 0) {
                x0 = t1;
                goto L_21E9EA0;
            }
            t2 = UnityEngine.InputSystem.InputActionRebindingExtensions.RebindingOperation.WithTimeout(t1, 0);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<InputActionRebindingExtensions.RebindingOperation>));
            if (x0 == 0) goto L_21E9EA0;
            System.Action<object>.ctor(x0, x21, methodof(Pixelfactor.IP.UI.Screens.KeyBindings.InteractiveRebinder.<>c__DisplayClass13_0.<PerformInteractiveRebind>b__1()));
            if (t2 == 0) goto L_21E9EA0;
            t3 = UnityEngine.InputSystem.InputActionRebindingExtensions.RebindingOperation.OnCancel(t2, x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<InputActionRebindingExtensions.RebindingOperation>));
            if (x0 == 0) goto L_21E9EA0;
            System.Action<object>.ctor(x0, x21, methodof(Pixelfactor.IP.UI.Screens.KeyBindings.InteractiveRebinder.<>c__DisplayClass13_0.<PerformInteractiveRebind>b__2()));
            if (t3 == 0) goto L_21E9EA0;
            t4 = UnityEngine.InputSystem.InputActionRebindingExtensions.RebindingOperation.OnComplete(t3, x0);
            this.rebindOperation = t4;
            IL2CPP_WRITE_BARRIER(x20, t4);
            if (this.overlayTarget == 0) {
                x0 = this.overlayTarget;
                goto L_21E9EA0;
            }
            UnityEngine.GameObject.SetActive(this.overlayTarget, 1);
            t5 = Pixelfactor.IP.UI.Screens.KeyBindings.InteractiveRebinder.GetTextPrompt(this, MEM8(x21 + 0x20));
            if (this.textPrompt == 0) {
                x0 = t5;
                goto L_21E9EA0;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.textPrompt) + 0x558))(this.textPrompt, t5, MEM64(MEM64(this.textPrompt) + 0x560), x3, x4, x5, x6, x7);
            if (this.RebindStartEvent == 0) goto L_21E9E80;
            UnityEngine.Events.UnityEvent<object, object>.Invoke(this.RebindStartEvent, this, this.rebindOperation);
            L_21E9E80:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_21E9EA0;
            }
            return UnityEngine.InputSystem.InputActionRebindingExtensions.RebindingOperation.Start(MEM64(x20)); // tail call
            L_21E9EA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EA144 Offset: 0x21EA144
        private bool IsNewCompositeBindingDuplicate(InputAction action, int bindingIndex, bool allCompositeParts)
        {
            if ((*(0x3B0C58C) & 1) != 0) {
                x0 = this;
                x1 = action;
                x19 = action;
                x2 = bindingIndex;
                x20 = bindingIndex;
                x21 = (sp + 0x60);
                x3 = allCompositeParts;
                goto L_21EA180;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            *(0x3B0C58C) = 1;
            x21 = (sp + 0x60);
            L_21EA180:
            local_120 = 0;
            local_128 = 0;
            local_110 = 0;
            local_b0 = 0;
            MEM64(x21 + 0x90) = f0;
            MEM64(x21 + 0x98) = f0;
            MEM64(x21 + 0x70) = f0;
            MEM64(x21 + 0x78) = f0;
            MEM64(x21 + 0x60) = f0;
            MEM64(x21 + 0x30) = f0;
            MEM64(x21 + 0x38) = f0;
            local_70 = f0;
            local_78 = f0;
            local_60 = f0;
            if (action == 0) goto L_21EA2B4;
            t1 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_120 = t1;
            local_128 = x1;
            t2 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0x120), bindingIndex);
            memcpy((sp + 0xc0), (sp + 8), 0x58);
            t3 = UnityEngine.InputSystem.InputBinding.get_effectivePath((sp + 0xc0));
            if (cond_MI) goto L_21EA294;
            x20 = (bindingIndex - 1);
            x21 = t3;
            x22 = &slot(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            L_21EA200:
            t4 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_120 = t4;
            local_128 = x1;
            t5 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0x120), x20);
            memcpy((sp + 0x60), (sp + 8), 0x58);
            t6 = UnityEngine.InputSystem.InputBinding.get_isPartOfComposite((sp + 0x60));
            if ((t6 & 1) == 0) goto L_21EA294;
            t7 = UnityEngine.InputSystem.InputBinding.get_effectivePath((sp + 0x60));
            t8 = System.String.IsNullOrWhiteSpace(t7);
            if ((t8 & 1) != 0) goto L_21EA28C;
            t9 = System.String.IsNullOrWhiteSpace(x21);
            if ((t9 & 1) != 0) goto L_21EA28C;
            t10 = UnityEngine.InputSystem.InputBinding.get_effectivePath((sp + 0x60));
            t11 = System.String.op_Equality(x21, t10);
            if ((t11 & 1) != 0) goto L_21EA2AC;
            L_21EA28C:
            if (cond_PL) {
                x20 = (x20 - 1);
                goto L_21EA200;
            }
            L_21EA294:
            x0 = 0;
            L_21EA298:
            return x0;
            L_21EA2AC:
            x0 = 1;
            goto L_21EA298;
            L_21EA2B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EA2B8 Offset: 0x21EA2B8
        private void OnInteractiveRebindCompleted(InputAction action, int bindingIndex, InputActionRebindingExtensions.RebindingOperation operation)
        {
            if ((*(0x3B0C58D) & 1) != 0) {
                x1 = action;
                x19 = action;
                x2 = bindingIndex;
                x20 = bindingIndex;
                x21 = operation;
                x22 = this;
                x23 = (sp + 0x60);
                x3 = operation;
                goto L_21EA30C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<InteractiveRebinder, InputActionRebindingExtensions.RebindingOperation>.Invoke()));
            *(0x3B0C58D) = 1;
            x23 = (sp + 0x60);
            L_21EA30C:
            local_c0 = 0;
            local_c8 = 0;
            local_b0 = 0;
            MEM64(x23 + 0x30) = f0;
            MEM64(x23 + 0x38) = f0;
            local_70 = f0;
            local_78 = f0;
            local_60 = f0;
            if (this.RebindCompleteEvent == 0) goto L_21EA344;
            UnityEngine.Events.UnityEvent<object, object>.Invoke(this.RebindCompleteEvent, this, operation);
            L_21EA344:
            t1 = Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.DoesActionHaveCompositeKeyboardInput(action);
            if ((t1 & 1) == 0) goto L_21EA3AC;
            if (action == 0) {
                x0 = t1;
                goto L_21EA3C4;
            }
            t2 = UnityEngine.InputSystem.InputAction.get_bindings(action);
            local_c0 = t2;
            local_c8 = x1;
            t3 = UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding>.get_Item((sp + 0xc0), bindingIndex);
            memcpy((sp + 0x60), (sp + 8), 0x58);
            t4 = UnityEngine.InputSystem.InputBinding.get_isPartOfComposite((sp + 0x60));
            Pixelfactor.IP.UI.Screens.KeyBindings.KeyBindingHelper.EraseBinding(action, ((-t4) & 1));
            L_21EA3AC:
            return;
            L_21EA3C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E9EF4 Offset: 0x21E9EF4
        private string GetTextPrompt(bool allCompositeParts)
        {
            if ((*(0x3B0C58E) & 1) != 0) {
                x19 = this;
                x20 = allCompositeParts;
                goto L_21E9F78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT("second" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Waiting for input..." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Waiting for <b>" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("fourth" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("third" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("first" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("</b> input..." /* string literal */);
            *(0x3B0C58E) = 1;
            L_21E9F78:
            if ((allCompositeParts & 1) == 0) goto L_21E9FCC;
            il2cpp_helper_0xB0E9F0(typeof(string[]));
            if (x0 == 0) goto L_21EA140;
            if ("first" /* string literal */ == 0) {
                x1 = "first" /* string literal */;
                x20 = x0;
                goto L_21E9FE4;
            }
            il2cpp_helper_0xB0EA84("first" /* string literal */);
            if (x0 == 0) goto L_21EA134;
            x1 = "first" /* string literal */;
            x20 = x0;
            x8 = "first" /* string literal */;
            goto L_21E9FE8;
            L_21E9FCC:
            return "Waiting for input..." /* string literal */;
            L_21E9FE4:
            x8 = 0;
            L_21E9FE8:
            if (MEM32(x20 + 0x18) == 0) goto L_21EA130;
            MEM64(x20 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x1);
            if ("second" /* string literal */ == 0) {
                x1 = "second" /* string literal */;
                goto L_21EA030;
            }
            il2cpp_helper_0xB0EA84("second" /* string literal */);
            if (x0 == 0) goto L_21EA134;
            x1 = "second" /* string literal */;
            x8 = "second" /* string literal */;
            goto L_21EA034;
            L_21EA030:
            x8 = 0;
            L_21EA034:
            if (MEM32(x20 + 0x18) <= 1) goto L_21EA130;
            MEM64(x20 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x1);
            if ("third" /* string literal */ == 0) {
                x1 = "third" /* string literal */;
                goto L_21EA080;
            }
            il2cpp_helper_0xB0EA84("third" /* string literal */);
            if (x0 == 0) goto L_21EA134;
            x1 = "third" /* string literal */;
            x8 = "third" /* string literal */;
            goto L_21EA084;
            L_21EA080:
            x8 = 0;
            L_21EA084:
            if (MEM32(x20 + 0x18) <= 2) goto L_21EA130;
            MEM64(x20 + 0x30) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x30), x1);
            if ("fourth" /* string literal */ == 0) {
                x1 = "fourth" /* string literal */;
                goto L_21EA0D0;
            }
            il2cpp_helper_0xB0EA84("fourth" /* string literal */);
            if (x0 == 0) goto L_21EA134;
            x1 = "fourth" /* string literal */;
            x8 = "fourth" /* string literal */;
            goto L_21EA0D4;
            L_21EA0D0:
            x8 = 0;
            L_21EA0D4:
            if (MEM32(x20 + 0x18) <= 3) goto L_21EA130;
            MEM64(x20 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x38), x1);
            if (this.rebindCount >= MEM32((x20 + 0x38) - 0x20)) goto L_21EA130;
            return System.String.Concat("Waiting for <b>" /* string literal */, MEM64((x20 + this.rebindCount) + 0x20), "</b> input..." /* string literal */); // tail call
            L_21EA130:
            il2cpp_helper_0xB0EBC8(x0);
            L_21EA134:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_21EA140:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EA64C Offset: 0x21EA64C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
