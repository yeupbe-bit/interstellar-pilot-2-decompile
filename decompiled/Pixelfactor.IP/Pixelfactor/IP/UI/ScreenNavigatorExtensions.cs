// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 229
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public static class ScreenNavigatorExtensions
    {
        // ---- Methods ----

        // RVA: 0x1F91804 Offset: 0x1F91804
        public static void ShowKeyBindingsScreen(ScreenNavigator uiController)
        {
            if ((*(0x3B0B0C6) & 1) != 0) {
                x19 = uiController;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<KeyBindingsScreen>));
                goto L_1F91850;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<KeyBindingsScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<KeyBindingsScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<KeyBindingsScreen>));
            *(0x3B0B0C6) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<KeyBindingsScreen>));
            L_1F91850:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F918AC;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F918AC;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F918AC;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1F918AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static void ShowScreen<T>(ScreenNavigator screenNavigator, Action<T> setup) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScreenNavigatorExtensions.ShowScreen<object>
        // RVA: 0xDC7B44 Offset: 0xDC7B44
        public static void ShowScreen<T>(ScreenNavigator screenNavigator, Action<T> setup)
        {
            if (MEM64(x2 + 0x38) != 0) {
                x1 = setup;
                x19 = setup;
                x20 = x2;
                x21 = screenNavigator;
                x8 = MEM64(x2 + 0x38);
                goto L_DC7B70;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x20 = x2;
            x8 = MEM64(x2 + 0x38);
            L_DC7B70:
            if ((MEM8(MEM64(x8) + 0x132) & 1) != 0) {
                x0 = MEM64(x8);
                goto L_DC7B80;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8));
            L_DC7B80:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_DC7BF4;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (screenNavigator == 0) goto L_DC7BF4;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(screenNavigator, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (setup == 0) {
                x0 = t1;
                x20 = t1;
                goto L_DC7BD8;
            }
            t2 = INDIRECT_CALL(MEM64(setup + 0x18))(MEM64(setup + 0x40), t1, MEM64(setup + 0x28), x3, x4, x5, x6, x7);
            x0 = t2;
            x20 = t1;
            L_DC7BD8:
            if (x20 == 0) goto L_DC7BF4;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x20); // tail call
            return;
            L_DC7BF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9F210 Offset: 0x1F9F210
        public static void ShowChangeUnitCargoScreen(ScreenNavigator screenNavigator, Unit unit, Action<ChangeUnitCargoScreen> setupAction)
        {
            if ((*(0x3B0B0C7) & 1) != 0) {
                x0 = screenNavigator;
                x1 = unit;
                x19 = unit;
                x2 = setupAction;
                x20 = setupAction;
                x21 = screenNavigator;
                goto L_1F9F284;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ChangeUnitCargoScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ChangeUnitCargoScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ChangeUnitCargoScreen>));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot modify cargo for this unit as it doesn't have a cargo bay" /* string literal */);
            *(0x3B0B0C7) = 1;
            L_1F9F284:
            if (unit == 0) goto L_1F9F398;
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t1;
                goto L_1F9F2B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t1;
            L_1F9F2B4:
            t2 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t2 & 1) == 0) goto L_1F9F304;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Cannot modify cargo for this unit as it doesn't have a cargo bay" /* string literal */);
                goto L_1F9F2E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Cannot modify cargo for this unit as it doesn't have a cargo bay" /* string literal */);
            L_1F9F2E8:
            UnityEngine.Debug.LogError(MEM64(x20), unit); // tail call
            return;
            L_1F9F304:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ChangeUnitCargoScreen>));
            if (x0 == 0) goto L_1F9F398;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (screenNavigator == 0) goto L_1F9F398;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(screenNavigator, x0);
            t3 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F9F398;
            }
            MEM64(t3 + 0xF8) = unit;
            IL2CPP_WRITE_BARRIER((t3 + 0xF8), unit);
            if (x20 == 0) {
                x21 = t3;
                goto L_1F9F380;
            }
            t4 = INDIRECT_CALL(MEM64(x20 + 0x18))(MEM64(x20 + 0x40), t3, MEM64(x20 + 0x28), x3, x4, x5, x6, x7);
            x21 = t3;
            L_1F9F380:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x21); // tail call
            return;
            L_1F9F398:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9F39C Offset: 0x1F9F39C
        public static void ShowSkirmishTeamSetupScreen(ScreenNavigator screenNavigator, SkirmishTeam team, Action<SkirmishTeamSetupScreen> setupAction)
        {
            if ((*(0x3B0B0C8) & 1) != 0) {
                x1 = team;
                x19 = setupAction;
                x2 = setupAction;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SkirmishTeamSetupScreen>));
                goto L_1F9F3E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SkirmishTeamSetupScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SkirmishTeamSetupScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SkirmishTeamSetupScreen>));
            *(0x3B0B0C8) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SkirmishTeamSetupScreen>));
            L_1F9F3E8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F9F49C;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (*(0x3B067FC) != 0) {
                x20 = x0;
                goto L_1F9F428;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = x0;
            L_1F9F428:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F9F49C;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1F9F49C;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x20);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x20);
            if (setupAction == 0) {
                x0 = t1;
                x20 = t1;
                goto L_1F9F484;
            }
            t2 = INDIRECT_CALL(MEM64(setupAction + 0x18))(MEM64(setupAction + 0x40), t1, MEM64(setupAction + 0x28), x3, x4, x5, x6, x7);
            x0 = t2;
            x20 = t1;
            L_1F9F484:
            if (x20 == 0) goto L_1F9F49C;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x20); // tail call
            return;
            L_1F9F49C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9F4A0 Offset: 0x1F9F4A0
        public static void ShowManageCustomUnitVariantsScreen(ScreenNavigator screenNavigator, CustomVariantType variantType)
        {
            if ((*(0x3B0B0C9) & 1) != 0) {
                x1 = variantType;
                x19 = variantType;
                x20 = screenNavigator;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ManageUnitVariantsScreen>));
                goto L_1F9F4F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ManageUnitVariantsScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ManageUnitVariantsScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ManageUnitVariantsScreen>));
            *(0x3B0B0C9) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ManageUnitVariantsScreen>));
            L_1F9F4F4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F9F558;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (screenNavigator == 0) goto L_1F9F558;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(screenNavigator, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F9F558;
            }
            MEM32(t1 + 0xA8) = variantType;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1F9F558:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9F55C Offset: 0x1F9F55C
        public static void ShowCreateCustomUnitVariantWizard(ScreenNavigator screenNavigator, List<UnitClass> unitClassesFilter, CustomVariantType variantType)
        {
            if ((*(0x3B0B0CA) & 1) != 0) {
                x1 = unitClassesFilter;
                x19 = unitClassesFilter;
                x2 = variantType;
                x21 = variantType;
                x22 = screenNavigator;
                x23 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass5_0));
                goto L_1F9F5E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitClassPickerScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitClassPickerScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitClassPickerScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass5_0.<ShowCreateCustomUnitVariantWizard>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass5_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.UnitClassPickedHandler));
            IL2CPP_RUNTIME_CLASS_INIT("Select class to customize..." /* string literal */);
            *(0x3B0B0CA) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass5_0));
            L_1F9F5E8:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F9F708;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass5_0.ctor(x0);
            MEM64(x0 + 0x10) = screenNavigator;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), screenNavigator);
            MEM32((x0 + 0x10) + 0x8) = variantType;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitClassPickerScreen>));
            if (x0 == 0) goto L_1F9F708;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (MEM64((x0 + 0x10)) == 0) {
                x0 = MEM64((x0 + 0x10));
                goto L_1F9F708;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(MEM64((x0 + 0x10)), x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F9F708;
            }
            MEM8(t1 + 0x3D) = 0;
            MEM64(t1 + 0xC0) = unitClassesFilter;
            IL2CPP_WRITE_BARRIER((t1 + 0xC0), unitClassesFilter);
            MEM32(t1 + 0xD0) = (MEM32(x0 + 0x18) != 0 ? (1 + 1) : 1);
            Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.set_Title(t1, "Select class to customize..." /* string literal */);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.UnitClassPickedHandler));
            if (x0 == 0) goto L_1F9F708;
            Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.UnitClassPickedHandler.ctor(x0, x0, methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass5_0.<ShowCreateCustomUnitVariantWizard>b__0()));
            Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.add_UnitClassPicked(t1, x0);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1F9F708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9F70C Offset: 0x1F9F70C
        public static void ShowCreateCustomVariantScreen(ScreenNavigator screenNavigator, CustomUnitVariant customUnitVariant, bool isNewItem, string originalItemFileName, CustomVariantType variantType, Action<CreateUnitVariantScreen> setupAction)
        {
            if ((*(0x3B0B0CB) & 1) != 0) {
                x1 = customUnitVariant;
                x19 = setupAction;
                x2 = isNewItem;
                x20 = isNewItem;
                x21 = originalItemFileName;
                x22 = customUnitVariant;
                x23 = variantType;
                x24 = screenNavigator;
                x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CreateUnitVariantScreen>));
                x3 = originalItemFileName;
                x4 = variantType;
                x5 = setupAction;
                goto L_1F9F778;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CreateUnitVariantScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CreateUnitVariantScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CreateUnitVariantScreen>));
            *(0x3B0B0CB) = 1;
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CreateUnitVariantScreen>));
            L_1F9F778:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_1F9F838;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (screenNavigator == 0) goto L_1F9F838;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(screenNavigator, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F9F838;
            }
            MEM32(t1 + 0xA8) = variantType;
            MEM8(t1 + 0xAD) = (isNewItem & 1);
            MEM64(t1 + 0xB0) = customUnitVariant;
            IL2CPP_WRITE_BARRIER((t1 + 0xB0), customUnitVariant);
            MEM64(t1 + 0xC0) = originalItemFileName;
            IL2CPP_WRITE_BARRIER((t1 + 0xC0), originalItemFileName);
            if ((isNewItem & 1) != 0) {
                x24 = t1;
                goto L_1F9F800;
            }
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.CacheOriginalVariant(t1);
            x24 = t1;
            L_1F9F800:
            if (setupAction == 0) goto L_1F9F818;
            t2 = INDIRECT_CALL(MEM64(setupAction + 0x18))(MEM64(setupAction + 0x40), x24, MEM64(setupAction + 0x28), x3, x4, x5, x6, x7);
            L_1F9F818:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x24); // tail call
            return;
            L_1F9F838:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9F83C Offset: 0x1F9F83C
        public static void ShowCreateUnitVariantCargoScreen(ScreenNavigator screenNavigator, CustomUnitVariant customUnitVariant)
        {
            if ((*(0x3B0B0CC) & 1) != 0) {
                x1 = customUnitVariant;
                x19 = customUnitVariant;
                x20 = screenNavigator;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CreateUnitVariantCargoScreen>));
                goto L_1F9F890;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CreateUnitVariantCargoScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CreateUnitVariantCargoScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CreateUnitVariantCargoScreen>));
            *(0x3B0B0CC) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CreateUnitVariantCargoScreen>));
            L_1F9F890:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F9F904;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (screenNavigator == 0) goto L_1F9F904;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(screenNavigator, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F9F904;
            }
            MEM64(t1 + 0xF8) = customUnitVariant;
            IL2CPP_WRITE_BARRIER((t1 + 0xF8), customUnitVariant);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1F9F904:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9F908 Offset: 0x1F9F908
        public static void ShowCreateUnitVariantComponentsScreen(ScreenNavigator screenNavigator, CustomUnitVariant customUnitVariant)
        {
            if ((*(0x3B0B0CD) & 1) != 0) {
                x1 = customUnitVariant;
                x19 = customUnitVariant;
                x20 = screenNavigator;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CreateUnitVariantComponentsScreen>));
                goto L_1F9F95C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CreateUnitVariantComponentsScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CreateUnitVariantComponentsScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CreateUnitVariantComponentsScreen>));
            *(0x3B0B0CD) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CreateUnitVariantComponentsScreen>));
            L_1F9F95C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F9F9D0;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (screenNavigator == 0) goto L_1F9F9D0;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(screenNavigator, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F9F9D0;
            }
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.set_UnitVariant(t1, customUnitVariant);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1F9F9D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9F9D4 Offset: 0x1F9F9D4
        public static void ShowPauseMenu(ScreenNavigator uiController, bool wasPaused)
        {
            if ((*(0x3B0B0CE) & 1) != 0) {
                x1 = wasPaused;
                x19 = wasPaused;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PauseMenuUI>));
                goto L_1F9FA38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PauseMenuUI>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PauseMenuUI>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PauseMenuUI>));
            *(0x3B0B0CE) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PauseMenuUI>));
            L_1F9FA38:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F9FAE8;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F9FAE8;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            local_c = 0;
            System.Nullable<bool>.ctor((sp + 12), (wasPaused & 1));
            if (t1 == 0) goto L_1F9FAE8;
            MEM16(t1 + 0xE8) = 0;
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F9FAE8;
            }
            Pixelfactor.IP.Engine.EngineASX.set_IsPaused(t2, 1);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1);
            return;
            L_1F9FAE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F92038 Offset: 0x1F92038
        public static void ShowAdjustSafeAreaScreen(ScreenNavigator uiController, Action callback)
        {
            if ((*(0x3B0B0CF) & 1) != 0) {
                x1 = callback;
                x19 = callback;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<AdjustSafeAreaScreen>));
                goto L_1F9208C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<AdjustSafeAreaScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<AdjustSafeAreaScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<AdjustSafeAreaScreen>));
            *(0x3B0B0CF) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<AdjustSafeAreaScreen>));
            L_1F9208C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F92100;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F92100;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F92100;
            }
            MEM64(t1 + 0xA8) = callback;
            IL2CPP_WRITE_BARRIER((t1 + 0xA8), callback);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1F92100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9FAEC Offset: 0x1F9FAEC
        public static void ShowBuySectorIntelConfirmScreen(ScreenNavigator uiController, IEnumerable<Unit> units)
        {
            if ((*(0x3B0B0D0) & 1) != 0) {
                x1 = units;
                x19 = units;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuySectorIntelConfirmScreen>));
                goto L_1F9FB4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuySectorIntelConfirmScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuySectorIntelConfirmScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuySectorIntelConfirmScreen>));
            *(0x3B0B0D0) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuySectorIntelConfirmScreen>));
            L_1F9FB4C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F9FBDC;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F9FBDC;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (units == 0) {
                x0 = t1;
                x20 = t1;
                goto L_1F9FBC0;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_1F9FBDC;
            }
            if (MEM64(t1 + 0xC0) == 0) {
                x0 = MEM64(t1 + 0xC0);
                goto L_1F9FBDC;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(t1 + 0xC0), units);
            x20 = t1;
            goto L_1F9FBC4;
            L_1F9FBC0:
            if (x20 == 0) goto L_1F9FBDC;
            L_1F9FBC4:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x20); // tail call
            return;
            L_1F9FBDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F88180 Offset: 0x1F88180
        public static void ShowFactionSettingsScreen(ScreenNavigator uiController, Faction faction)
        {
            if ((*(0x3B0B0D1) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionSettingsScreen>));
                goto L_1F881D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionSettingsScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionSettingsScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionSettingsScreen>));
            *(0x3B0B0D1) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionSettingsScreen>));
            L_1F881D4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F88248;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F88248;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F88248;
            }
            MEM64(t1 + 0xF8) = faction;
            IL2CPP_WRITE_BARRIER((t1 + 0xF8), faction);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1F88248:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F904AC Offset: 0x1F904AC
        public static void ShowScreenType(ScreenNavigator uiController, UIScreenType screenType, GameObject screenContext)
        {
            if ((*(0x3B0B0D2) & 1) != 0) {
                x0 = uiController;
                x1 = screenType;
                x19 = uiController;
                x2 = screenContext;
                x20 = screenContext;
                x21 = screenType;
                goto L_1F90524;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIScreenType));
            IL2CPP_RUNTIME_CLASS_INIT("Unable to show screen type: {0}. Not implemented" /* string literal */);
            *(0x3B0B0D2) = 1;
            L_1F90524:
            if (screenType != 1) goto L_1F90594;
            if (screenContext == 0) goto L_1F90644;
            t1 = UnityEngine.GameObject.GetComponent<object>(screenContext);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F90564;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_1F90564:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F90630;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowOrdersScreen(uiController, x20); // tail call
            return;
            L_1F90594:
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            local_c = x21;
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.UI.UIScreenType));
            if (x0 == 0) goto L_1F90644;
            if (x0 == 0) {
                x20 = x0;
                x21 = x0;
                goto L_1F905E4;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1F9064C;
            x20 = x0;
            x21 = x0;
            L_1F905E4:
            if (MEM32(x20 + 0x18) == 0) goto L_1F90648;
            MEM64(x20 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x21);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x22 = &slot("Unable to show screen type: {0}. Not implemented" /* string literal */);
                goto L_1F9061C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x22 = &slot("Unable to show screen type: {0}. Not implemented" /* string literal */);
            L_1F9061C:
            UnityEngine.Debug.LogFormat(uiController, MEM64(x22), x20);
            L_1F90630:
            return;
            L_1F90644:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F90648:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F9064C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1F9FCC4 Offset: 0x1F9FCC4
        public static void ShowProjectilesScreen(ScreenNavigator uiController, ProjectileTurretClass turretClass)
        {
            if ((*(0x3B0B0D3) & 1) != 0) {
                x1 = turretClass;
                x19 = turretClass;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CompatibleProjectilesScreen>));
                goto L_1F9FD18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CompatibleProjectilesScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CompatibleProjectilesScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CompatibleProjectilesScreen>));
            *(0x3B0B0D3) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CompatibleProjectilesScreen>));
            L_1F9FD18:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F9FD8C;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F9FD8C;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F9FD8C;
            }
            Pixelfactor.IP.UI.Screens.CompatibleProjectilesScreen.set_TurretClass(t1, turretClass);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1F9FD8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9FD90 Offset: 0x1F9FD90
        public static void ShowRequestTaxiScreen(ScreenNavigator uiController)
        {
            if ((*(0x3B0B0D4) & 1) != 0) {
                x19 = uiController;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RequestTaxiScreen>));
                goto L_1F9FDDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RequestTaxiScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RequestTaxiScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RequestTaxiScreen>));
            *(0x3B0B0D4) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RequestTaxiScreen>));
            L_1F9FDDC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F9FE38;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F9FE38;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F9FE38;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1F9FE38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9FE3C Offset: 0x1F9FE3C
        public static void ShowActiveMissionScreen(ScreenNavigator uiController, Mission mission)
        {
            if ((*(0x3B0B0D5) & 1) != 0) {
                x1 = mission;
                x19 = mission;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MissionScreen>));
                goto L_1F9FE90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MissionScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MissionScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MissionScreen>));
            *(0x3B0B0D5) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MissionScreen>));
            L_1F9FE90:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F9FF10;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F9FF10;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F9FF10;
            }
            MEM64(t1 + 0xE8) = mission;
            IL2CPP_WRITE_BARRIER((t1 + 0xE8), mission);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1);
            Pixelfactor.IP.UI.Screens.ActiveMission.MissionScreen.RefreshMissionStateChangeTime(t1); // tail call
            return;
            L_1F9FF10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9FF14 Offset: 0x1F9FF14
        public static void ShowUniverseSectorPicker(ScreenNavigator uiController, bool allowNone, bool allowMultiple, List<Sector> sectors, List<Sector> selectedSectors, string title = "Select Sectors...", SectorPickerScreen.ScenePickedHandler callback)
        {
            if ((*(0x3B0B0D6) & 1) != 0) {
                x1 = allowNone;
                x19 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SectorPickerScreen>));
                x2 = allowMultiple;
                x20 = title;
                x21 = uiController;
                x22 = selectedSectors;
                x23 = sectors;
                x24 = allowNone;
                x25 = allowMultiple;
                x3 = sectors;
                x4 = selectedSectors;
                x5 = title;
                x6 = callback;
                goto L_1F9FFEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SectorPickerScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SectorPickerScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SectorPickerScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SectorPickerItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SectorPickerItem>.SetItemSelected()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerItem));
            *(0x3B0B0D6) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SectorPickerScreen>));
            L_1F9FFEC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1FA020C;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA020C;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA020C;
            }
            MEM8(t1 + 0xB0) = (allowNone & 1);
            if (MEM64(t1 + 0xB8) == 0) {
                x0 = t1;
                x21 = t1;
                goto L_1FA020C;
            }
            MEM8(MEM64(t1 + 0xB8) + 0x29) = (allowMultiple & 1);
            if ((allowNone & 1) == 0) {
                x0 = t1;
                x21 = t1;
                x27 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerItem));
                x28 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SectorPickerItem>.Add()));
                goto L_1FA00AC;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerItem));
            if (x0 == 0) {
                x21 = t1;
                goto L_1FA020C;
            }
            Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerItem.ctor(x0);
            MEM64(x0 + 0x18) = 0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), 0);
            if (MEM64(t1 + 0xB8) == 0) {
                x0 = MEM64(t1 + 0xB8);
                x21 = t1;
                goto L_1FA020C;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Add(MEM64(t1 + 0xB8), x0);
            x21 = t1;
            x27 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerItem));
            x28 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SectorPickerItem>.Add()));
            L_1FA00AC:
            local_0 = title;
            if (sectors == 0) goto L_1FA020C;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(sectors);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x19 = &slot(methodof(System.Collections.Generic.List<Sector>.Contains()));
            x20 = x29;
            x26 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SectorPickerItem>.SetItemSelected()));
            L_1FA00F8:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FA018C;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1FA0200;
            Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerItem.ctor(x0);
            MEM64(x0 + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), x0);
            if (MEM64(x21 + 0xB8) == 0) {
                x0 = MEM64(x21 + 0xB8);
                goto L_1FA0204;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Add(MEM64(x21 + 0xB8), x0);
            if (selectedSectors == 0) {
                x23 = x0;
                x25 = MEM64(x21 + 0xB8);
                goto L_1FA0170;
            }
            t4 = System.Collections.Generic.List<object>.Contains(selectedSectors, x0);
            if (MEM64(x21 + 0xB8) != 0) {
                x2 = (t4 & 1);
                x23 = x0;
                x25 = MEM64(x21 + 0xB8);
                goto L_1FA0178;
            }
            x0 = t4;
            x2 = (t4 & 1);
            goto L_1FA0208;
            L_1FA0170:
            if (x25 == 0) {
                x2 = 0;
                goto L_1FA0208;
            }
            x2 = 0;
            L_1FA0178:
            Pixelfactor.IP.UI.ScrollList<object>.SetItemSelected(x25, x23, x2);
            goto L_1FA00F8;
            L_1FA018C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            x19 = x20;
            L_1FA01A8:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x21);
            if (MEM64(x21 + 0xD0) == 0) {
                x0 = MEM64(x21 + 0xD0);
                goto L_1FA020C;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(MEM64(x21 + 0xD0)) + 0x5E8))(MEM64(x21 + 0xD0), x20, MEM64(MEM64(MEM64(x21 + 0xD0)) + 0x5F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.UniverseScenePicker.SectorPickerScreen.add_ScenePicked(x21, x19);
            return;
            L_1FA0200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FA0204:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FA0208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FA020C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FA0230;
            L_1FA0230:
            if (x1 != 1) {
                x22 = x0;
                goto L_1FA0274;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) {
                x19 = x20;
                goto L_1FA01A8;
            }
            il2cpp_helper_0xAF5570(MEM64(t6));
            x22 = x0;
            L_1FA0274:
            x23 = 0;
            goto L_1FA0280;
            L_1FA0280:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x23 != 0) goto L_1FA02A0;
            _Unwind_Resume(x22);
            L_1FA02A0:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FA02AC Offset: 0x1FA02AC
        public static void ShowFleetFormationStylePickerScreen(ScreenNavigator uiController, FleetFormationStyle currentFormationStyle, Action<FleetFormationStylePickerScreen, FleetFormationStyle> callback)
        {
            if ((*(0x3B0B0D7) & 1) != 0) {
                x1 = currentFormationStyle;
                x19 = callback;
                x2 = callback;
                x20 = currentFormationStyle;
                x21 = uiController;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetFormationStylePickerScreen>));
                goto L_1FA0304;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetFormationStylePickerScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetFormationStylePickerScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetFormationStylePickerScreen>));
            *(0x3B0B0D7) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetFormationStylePickerScreen>));
            L_1FA0304:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1FA0388;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA0388;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA0388;
            }
            MEM64(t1 + 0xD0) = currentFormationStyle;
            IL2CPP_WRITE_BARRIER((t1 + 0xD0), currentFormationStyle);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1);
            MEM64(t1 + 0xB8) = callback;
            IL2CPP_WRITE_BARRIER((t1 + 0xB8), callback); // tail call
            return;
            L_1FA0388:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA038C Offset: 0x1FA038C
        public static void ShowUnitPickerScreen(ScreenNavigator uiController, List<Unit> units, Sector localSector, bool allowNone = True, UnitPickerScreen.UnitPickedHandler callback, string title = "Select Unit..", bool keepInNavigationStack = False)
        {
            if ((*(0x3B0B0D8) & 1) != 0) {
                x1 = units;
                x19 = callback;
                x2 = localSector;
                x20 = title;
                x21 = localSector;
                x22 = units;
                x23 = keepInNavigationStack;
                x24 = allowNone;
                x25 = uiController;
                x27 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitPickerScreen>));
                x3 = allowNone;
                x4 = callback;
                x5 = title;
                x6 = keepInNavigationStack;
                goto L_1FA03FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitPickerScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitPickerScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitPickerScreen>));
            *(0x3B0B0D8) = 1;
            x27 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitPickerScreen>));
            L_1FA03FC:
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1FA04C4;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA04C4;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA04C4;
            }
            MEM8(t1 + 0x3D) = (keepInNavigationStack & 1);
            MEM8(t1 + 0xC0) = (allowNone & 1);
            MEM64(t1 + 0xC8) = units;
            IL2CPP_WRITE_BARRIER((t1 + 0xC8), units);
            MEM64(t1 + 0xA8) = localSector;
            IL2CPP_WRITE_BARRIER((t1 + 0xA8), localSector);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1);
            if (MEM64(t1 + 0xB0) == 0) {
                x0 = MEM64(t1 + 0xB0);
                goto L_1FA04C4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(t1 + 0xB0)) + 0x5E8))(MEM64(t1 + 0xB0), title, MEM64(MEM64(MEM64(t1 + 0xB0)) + 0x5F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerScreen.add_UnitPickResult(t1, callback); // tail call
            return;
            L_1FA04C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA04C8 Offset: 0x1FA04C8
        public static void ShowFleetPicker(ScreenNavigator uiController, List<Fleet> fleets, FleetPickerScreen.FleetPickedHandler callback, bool allowNone, bool allowCreateNew, string title = "Select fleet..", bool keepInNavigationStack = False)
        {
            if ((*(0x3B0B0D9) & 1) != 0) {
                x1 = fleets;
                x19 = callback;
                x2 = callback;
                x20 = title;
                x21 = allowNone;
                x22 = allowCreateNew;
                x23 = uiController;
                x24 = fleets;
                x25 = keepInNavigationStack;
                x27 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetPickerScreen>));
                x3 = allowNone;
                x4 = allowCreateNew;
                x5 = title;
                x6 = keepInNavigationStack;
                goto L_1FA0590;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Fleet, FleetPickerItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<FleetPickerItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, FleetPickerItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetPickerItem>.Insert()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetPickerScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetPickerScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetPickerScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c.<ShowFleetPicker>b__20_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c));
            *(0x3B0B0D9) = 1;
            x27 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetPickerScreen>));
            L_1FA0590:
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1FA0784;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA0784;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA0784;
            }
            MEM8(t1 + 0x3D) = (keepInNavigationStack & 1);
            if (MEM32(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c);
                x23 = t1;
                x27 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c));
                goto L_1FA0604;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c));
            x0 = typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c);
            x23 = t1;
            x27 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c));
            L_1FA0604:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x25 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FA066C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x25 = &slot(typeof(System.Func<Fleet, FleetPickerItem>));
                goto L_1FA0628;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x27);
            x25 = &slot(typeof(System.Func<Fleet, FleetPickerItem>));
            L_1FA0628:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1FA0784;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c.<ShowFleetPicker>b__20_0()));
            MEM64(MEM64(MEM64(x27) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x27) + 0xB8) + 0x8), x0);
            x25 = x0;
            L_1FA066C:
            t2 = System.Linq.Enumerable.Select<object, object>(fleets, x25);
            t3 = System.Linq.Enumerable.ToList<object>(t2);
            MEM64(x23 + 0xB8) = t3;
            IL2CPP_WRITE_BARRIER((x23 + 0xB8), t3);
            if ((allowCreateNew & 1) == 0) {
                x24 = (x23 + 0xB8);
                x26 = &slot(methodof(System.Collections.Generic.List<FleetPickerItem>.Insert()));
                x27 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerItem));
                goto L_1FA06F8;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerItem));
            if (x0 == 0) goto L_1FA0784;
            Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerItem.ctor(x0);
            MEM32(x0 + 0x18) = 1;
            if (MEM64((x23 + 0xB8)) == 0) goto L_1FA0784;
            System.Collections.Generic.List<object>.Insert(MEM64((x23 + 0xB8)), 0, x0);
            x24 = (x23 + 0xB8);
            x26 = &slot(methodof(System.Collections.Generic.List<FleetPickerItem>.Insert()));
            x27 = &slot(typeof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerItem));
            L_1FA06F8:
            if ((allowNone & 1) == 0) goto L_1FA0734;
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1FA0784;
            Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerItem.ctor(x0);
            MEM32(x0 + 0x18) = 0;
            if (MEM64(x24) == 0) goto L_1FA0784;
            System.Collections.Generic.List<object>.Insert(MEM64(x24), 0, x0);
            L_1FA0734:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x23);
            if (MEM64(x23 + 0xA8) == 0) {
                x0 = MEM64(x23 + 0xA8);
                goto L_1FA0784;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(x23 + 0xA8)) + 0x5E8))(MEM64(x23 + 0xA8), title, MEM64(MEM64(MEM64(x23 + 0xA8)) + 0x5F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen.add_FleetPickedResult(x23, callback); // tail call
            return;
            L_1FA0784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA0788 Offset: 0x1FA0788
        public static void ShowSectorPositionContextMenuScreen(ScreenNavigator uiController, SectorTarget sectorTarget)
        {
            if ((*(0x3B0B0DA) & 1) != 0) {
                x1 = sectorTarget;
                x19 = sectorTarget;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SectorPositionContextScreen>));
                goto L_1FA07DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SectorPositionContextScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SectorPositionContextScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SectorPositionContextScreen>));
            *(0x3B0B0DA) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SectorPositionContextScreen>));
            L_1FA07DC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA0850;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA0850;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA0850;
            }
            MEM64(t1 + 0xB8) = sectorTarget;
            IL2CPP_WRITE_BARRIER((t1 + 0xB8), sectorTarget);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA0850:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA0854 Offset: 0x1FA0854
        public static void ShowUnitContextMenuScreen(ScreenNavigator uiController, Unit unit)
        {
            if ((*(0x3B0B0DB) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitContextMenuScreen>));
                goto L_1FA08A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitContextMenuScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitContextMenuScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitContextMenuScreen>));
            *(0x3B0B0DB) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitContextMenuScreen>));
            L_1FA08A8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA0920;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA0920;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA0920;
            }
            MEM64(t1 + 0x1C0) = unit;
            IL2CPP_WRITE_BARRIER((t1 + 0x1c0), unit);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA0920:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA0924 Offset: 0x1FA0924
        public static void ShowBuySectorIntelScreen(ScreenNavigator uiController, Unit currentLocation, GamePlayer player)
        {
            if ((*(0x3B0B0DC) & 1) != 0) {
                x1 = currentLocation;
                x19 = player;
                x2 = player;
                x20 = currentLocation;
                x21 = uiController;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuySectorIntelScreen>));
                goto L_1FA097C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuySectorIntelScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuySectorIntelScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuySectorIntelScreen>));
            *(0x3B0B0DC) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuySectorIntelScreen>));
            L_1FA097C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1FA0A00;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA0A00;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA0A00;
            }
            MEM64(t1 + 0xC8) = currentLocation;
            IL2CPP_WRITE_BARRIER((t1 + 0xC8), currentLocation);
            MEM64(t1 + 0xD0) = player;
            IL2CPP_WRITE_BARRIER((t1 + 0xD0), player);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA0A00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA0A04 Offset: 0x1FA0A04
        public static void ShowCargoPickerScreen(ScreenNavigator uiController, List<CargoPickerItem> items, CargoPickerScreen.CargoPickerFinishedHandler callback, string title = "Select Cargo...", bool keepInNavigationStack = False, Action<CargoPickerScreen> setupAction)
        {
            if ((*(0x3B0B0DD) & 1) != 0) {
                x1 = items;
                x19 = callback;
                x2 = callback;
                x20 = setupAction;
                x21 = title;
                x22 = items;
                x23 = keepInNavigationStack;
                x24 = uiController;
                x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoPickerScreen>));
                x3 = title;
                x4 = keepInNavigationStack;
                x5 = setupAction;
                goto L_1FA0A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoPickerScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoPickerScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoPickerScreen>));
            *(0x3B0B0DD) = 1;
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoPickerScreen>));
            L_1FA0A70:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_1FA0B5C;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA0B5C;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA0B5C;
            }
            MEM64(t1 + 0xC0) = items;
            MEM8((t1 + 0xC0) - 0x83) = (keepInNavigationStack & 1);
            IL2CPP_WRITE_BARRIER((t1 + 0xC0), items);
            if (MEM64((t1 + 0xC0) + 0x30) == 0) {
                x0 = MEM64((t1 + 0xC0) + 0x30);
                goto L_1FA0B5C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64((t1 + 0xC0) + 0x30)) + 0x5E8))(MEM64((t1 + 0xC0) + 0x30), title, MEM64(MEM64(MEM64((t1 + 0xC0) + 0x30)) + 0x5F0), x3, x4, x5, x6, x7);
            if (setupAction == 0) {
                x24 = t1;
                goto L_1FA0B10;
            }
            t3 = INDIRECT_CALL(MEM64(setupAction + 0x18))(MEM64(setupAction + 0x40), t1, MEM64(setupAction + 0x28), x3, x4, x5, x6, x7);
            x24 = t1;
            L_1FA0B10:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x24);
            if (callback == 0) goto L_1FA0B44;
            Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.add_Finished(x24, callback); // tail call
            return;
            L_1FA0B44:
            return;
            L_1FA0B5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA0B60 Offset: 0x1FA0B60
        public static void ShowFactionPickerScreen(ScreenNavigator screenNavigator, Action<FactionPickerScreen> setupAction)
        {
            if ((*(0x3B0B0DE) & 1) != 0) {
                x1 = setupAction;
                x19 = setupAction;
                x20 = screenNavigator;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionPickerScreen>));
                goto L_1FA0BB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionPickerScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionPickerScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionPickerScreen>));
            *(0x3B0B0DE) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionPickerScreen>));
            L_1FA0BB4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA0C34;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (screenNavigator == 0) goto L_1FA0C34;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(screenNavigator, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (setupAction == 0) {
                x0 = t1;
                x20 = t1;
                goto L_1FA0C18;
            }
            t2 = INDIRECT_CALL(MEM64(setupAction + 0x18))(MEM64(setupAction + 0x40), t1, MEM64(setupAction + 0x28), x3, x4, x5, x6, x7);
            x0 = t2;
            x20 = t1;
            L_1FA0C18:
            if (x20 == 0) goto L_1FA0C34;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x20); // tail call
            return;
            L_1FA0C34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA0C38 Offset: 0x1FA0C38
        public static void ShowMultiCargoPickerScreen(ScreenNavigator uiController, Action<MultiCargoPickerScreen> setupAction)
        {
            if ((*(0x3B0B0DF) & 1) != 0) {
                x1 = setupAction;
                x19 = setupAction;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MultiCargoPickerScreen>));
                goto L_1FA0C8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MultiCargoPickerScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MultiCargoPickerScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MultiCargoPickerScreen>));
            *(0x3B0B0DF) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MultiCargoPickerScreen>));
            L_1FA0C8C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA0D0C;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA0D0C;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (setupAction == 0) {
                x0 = t1;
                x20 = t1;
                goto L_1FA0CF0;
            }
            t2 = INDIRECT_CALL(MEM64(setupAction + 0x18))(MEM64(setupAction + 0x40), t1, MEM64(setupAction + 0x28), x3, x4, x5, x6, x7);
            x0 = t2;
            x20 = t1;
            L_1FA0CF0:
            if (x20 == 0) goto L_1FA0D0C;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x20); // tail call
            return;
            L_1FA0D0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA0D10 Offset: 0x1FA0D10
        public static void ShowShipTradeScreen(ScreenNavigator uiController, Unit dockUnit, ShipBuyScreen.OnShipBoughtHandler onShipBoughtHandler)
        {
            if ((*(0x3B0B0E0) & 1) != 0) {
                x1 = dockUnit;
                x19 = dockUnit;
                x2 = onShipBoughtHandler;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ShipTradeScreen>));
                goto L_1FA0D64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ShipTradeScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ShipTradeScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ShipTradeScreen>));
            *(0x3B0B0E0) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ShipTradeScreen>));
            L_1FA0D64:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA0DD8;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA0DD8;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA0DD8;
            }
            MEM64(t1 + 0xE8) = dockUnit;
            IL2CPP_WRITE_BARRIER((t1 + 0xE8), dockUnit);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA0DD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA0DDC Offset: 0x1FA0DDC
        public static void ShowBuyShipScreen(ScreenNavigator uiController, Unit shipTrader, ShipTraderItemWrapper unitShipTraderItem, ShipBuyScreen.OnShipBoughtHandler onShipBoughtHandler)
        {
            if ((*(0x3B0B0E1) & 1) != 0) {
                x1 = shipTrader;
                x19 = onShipBoughtHandler;
                x2 = unitShipTraderItem;
                x20 = unitShipTraderItem;
                x21 = shipTrader;
                x22 = uiController;
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ShipBuyScreen>));
                x3 = onShipBoughtHandler;
                goto L_1FA0E3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ShipBuyScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ShipBuyScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ShipBuyScreen>));
            *(0x3B0B0E1) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ShipBuyScreen>));
            L_1FA0E3C:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1FA0EDC;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA0EDC;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA0EDC;
            }
            MEM64(t1 + 0x118) = shipTrader;
            IL2CPP_WRITE_BARRIER((t1 + 0x118), shipTrader);
            MEM64(t1 + 0xF8) = unitShipTraderItem;
            IL2CPP_WRITE_BARRIER((t1 + 0xF8), unitShipTraderItem);
            if (onShipBoughtHandler == 0) {
                x22 = t1;
                goto L_1FA0EC0;
            }
            Pixelfactor.IP.UI.Screens.ShipBuyScreen.add_OnShipBought(t1, onShipBoughtHandler);
            x22 = t1;
            L_1FA0EC0:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x22); // tail call
            return;
            L_1FA0EDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA0EE0 Offset: 0x1FA0EE0
        public static void ShowDockedShipsScreen(ScreenNavigator uiController, UnitHangar hangar)
        {
            if ((*(0x3B0B0E2) & 1) != 0) {
                x1 = hangar;
                x19 = hangar;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<DockedShipsScreen>));
                goto L_1FA0F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<DockedShipsScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<DockedShipsScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<DockedShipsScreen>));
            *(0x3B0B0E2) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<DockedShipsScreen>));
            L_1FA0F34:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA0FB0;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA0FB0;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA0FB0;
            }
            Pixelfactor.IP.UI.Screens.DockedShips.DockedShipsScreen.set_Hangar(t1, hangar);
            MEM8(t1 + 0xC8) = 1;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA0FB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA0FB4 Offset: 0x1FA0FB4
        public static void ShowUnitCargoScreen(ScreenNavigator uiController, Unit unit)
        {
            if ((*(0x3B0B0E3) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitCargoScreen>));
                goto L_1FA1008;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitCargoScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitCargoScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitCargoScreen>));
            *(0x3B0B0E3) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitCargoScreen>));
            L_1FA1008:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA1088;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA1088;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA1088;
            }
            MEM64(t1 + 0x120) = unit;
            IL2CPP_WRITE_BARRIER((t1 + 0x120), unit);
            MEM8(t1 + 0x128) = 1;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA1088:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA108C Offset: 0x1FA108C
        public static void ShowFleetCargoScreen(ScreenNavigator uiController, Fleet fleet)
        {
            if ((*(0x3B0B0E4) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetCargoScreen>));
                goto L_1FA10E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetCargoScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetCargoScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetCargoScreen>));
            *(0x3B0B0E4) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetCargoScreen>));
            L_1FA10E0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA1160;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA1160;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA1160;
            }
            MEM64(t1 + 0x120) = fleet;
            IL2CPP_WRITE_BARRIER((t1 + 0x120), fleet);
            MEM8(t1 + 0x128) = 1;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA1160:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F88BF8 Offset: 0x1F88BF8
        public static void ShowStoreScreen(ScreenNavigator uiController, IPProduct requestedProduct)
        {
            if ((*(0x3B0B0E5) & 1) != 0) {
                x1 = requestedProduct;
                x19 = requestedProduct;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<StoreScreen>));
                goto L_1F88C4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<StoreScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<StoreScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<StoreScreen>));
            *(0x3B0B0E5) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<StoreScreen>));
            L_1F88C4C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F88CC0;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F88CC0;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F88CC0;
            }
            MEM64(t1 + 0xB0) = requestedProduct;
            IL2CPP_WRITE_BARRIER((t1 + 0xB0), requestedProduct);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1F88CC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F87FD8 Offset: 0x1F87FD8
        public static void ShowBountyScreen(ScreenNavigator uiController, FactionBountyBoard bountyBoard)
        {
            if ((*(0x3B0B0E6) & 1) != 0) {
                x1 = bountyBoard;
                x19 = bountyBoard;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BountyScreen>));
                goto L_1F8802C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BountyScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BountyScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BountyScreen>));
            *(0x3B0B0E6) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BountyScreen>));
            L_1F8802C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F880A0;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F880A0;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F880A0;
            }
            MEM64(t1 + 0xC0) = bountyBoard;
            IL2CPP_WRITE_BARRIER((t1 + 0xC0), bountyBoard);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1F880A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8AEC8 Offset: 0x1F8AEC8
        public static void ShowBattlesScreen(ScreenNavigator uiController)
        {
            if ((*(0x3B0B0E7) & 1) != 0) {
                x19 = uiController;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BattlesScreen>));
                goto L_1F8AF14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BattlesScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BattlesScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BattlesScreen>));
            *(0x3B0B0E7) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BattlesScreen>));
            L_1F8AF14:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F8AF70;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F8AF70;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F8AF70;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1F8AF70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA1164 Offset: 0x1FA1164
        public static void ShowCargoTransferScreen(ScreenNavigator uiController, Unit unit1, Unit unit2)
        {
            if ((*(0x3B0B0E8) & 1) != 0) {
                x1 = unit1;
                x19 = unit2;
                x2 = unit2;
                x20 = unit1;
                x21 = uiController;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoTransferScreen>));
                goto L_1FA11BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoTransferScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoTransferScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoTransferScreen>));
            *(0x3B0B0E8) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoTransferScreen>));
            L_1FA11BC:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1FA1254;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA1254;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA1254;
            }
            if (MEM64(t1 + 0xB8) == 0) {
                x0 = MEM64(t1 + 0xB8);
                goto L_1FA1254;
            }
            Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.set_Unit(MEM64(t1 + 0xB8), unit1);
            if (MEM64(t1 + 0xC0) == 0) {
                x0 = MEM64(t1 + 0xC0);
                goto L_1FA1254;
            }
            Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.set_Unit(MEM64(t1 + 0xC0), unit2);
            MEM8(t1 + 0xF8) = 1;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA1254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA1258 Offset: 0x1FA1258
        public static void ShowEquipmentTradeScreen(ScreenNavigator uiController, Unit upgradingUnit, Unit dockUnit, UnitComponentTrader componentTrader, Action<ComponentTradeScreen> setupAction)
        {
            if ((*(0x3B0B0E9) & 1) != 0) {
                x1 = upgradingUnit;
                x19 = setupAction;
                x2 = dockUnit;
                x20 = upgradingUnit;
                x21 = dockUnit;
                x22 = componentTrader;
                x23 = uiController;
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ComponentTradeScreen>));
                x3 = componentTrader;
                x4 = setupAction;
                goto L_1FA12BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ComponentTradeScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ComponentTradeScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ComponentTradeScreen>));
            *(0x3B0B0E9) = 1;
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ComponentTradeScreen>));
            L_1FA12BC:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1FA136C;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA136C;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA136C;
            }
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.set_ComponentTrader(t1, componentTrader);
            MEM64(t1 + 0xD8) = dockUnit;
            IL2CPP_WRITE_BARRIER((t1 + 0xD8), dockUnit);
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.set_UpgradingUnit(t1, upgradingUnit);
            if (setupAction == 0) {
                x23 = t1;
                goto L_1FA1350;
            }
            t2 = INDIRECT_CALL(MEM64(setupAction + 0x18))(MEM64(setupAction + 0x40), t1, MEM64(setupAction + 0x28), x3, x4, x5, x6, x7);
            x23 = t1;
            L_1FA1350:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x23); // tail call
            return;
            L_1FA136C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA1370 Offset: 0x1FA1370
        public static void ShowRepairScreen(ScreenNavigator uiController)
        {
            if ((*(0x3B0B0EA) & 1) != 0) {
                x19 = uiController;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RepairUI>));
                goto L_1FA13BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RepairUI>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RepairUI>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RepairUI>));
            *(0x3B0B0EA) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RepairUI>));
            L_1FA13BC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FA1418;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA1418;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA1418;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA1418:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F890D8 Offset: 0x1F890D8
        public static void ShowFactionsScreen(ScreenNavigator uiController, Faction displayedFaction)
        {
            if ((*(0x3B0B0EB) & 1) != 0) {
                x1 = displayedFaction;
                x19 = displayedFaction;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionsScreen>));
                goto L_1F89160;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionsScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionsScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionsScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Faction>.ScrollToSelected()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Faction>.set_FirstSelectedItem()));
            *(0x3B0B0EB) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionsScreen>));
            L_1F89160:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F89410;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F89410;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F891C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F891C8:
            t2 = UnityEngine.Object.op_Inequality(displayedFaction, 0);
            if ((t2 & 1) == 0) goto L_1F891F4;
            if (displayedFaction == 0) {
                x0 = t2;
                goto L_1F89410;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsMinor(displayedFaction);
            if (x20 != 0) {
                x0 = t3;
                goto L_1F891FC;
            }
            x0 = t3;
            goto L_1F89410;
            L_1F891F4:
            if (x20 == 0) {
                x0 = 0;
                goto L_1F89410;
            }
            x0 = 0;
            L_1F891FC:
            Pixelfactor.IP.UI.FactionsScreen.set_ShowMinorFactions(x20, (x0 & 1));
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F8921C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F8921C:
            t4 = UnityEngine.Object.op_Inequality(displayedFaction, 0);
            if ((t4 & 1) == 0) goto L_1F89244;
            if (displayedFaction == 0) {
                x0 = t4;
                goto L_1F89410;
            }
            x1 = (MEM32(displayedFaction + 0x1B4) == 0x40 ? 1 : 0);
            goto L_1F89248;
            L_1F89244:
            x1 = 0;
            L_1F89248:
            Pixelfactor.IP.UI.FactionsScreen.set_ShowBandits(x20, x1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F89264;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F89264:
            t5 = UnityEngine.Object.op_Inequality(displayedFaction, 0);
            if ((t5 & 1) == 0) goto L_1F8928C;
            if (displayedFaction == 0) {
                x0 = t5;
                goto L_1F89410;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(displayedFaction);
            x0 = t6;
            goto L_1F89290;
            L_1F8928C:
            x0 = 0;
            L_1F89290:
            Pixelfactor.IP.UI.FactionsScreen.set_ShowFreelancers(x20, (x0 & 1));
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F892BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F892BC:
            t7 = UnityEngine.Object.op_Inequality(displayedFaction, 0);
            if ((t7 & 1) == 0) goto L_1F893F4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F892E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F892E8:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_1F89308;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_1F89308:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F8931C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F8931C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F89410;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t8;
                goto L_1F89348;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t8;
            L_1F89348:
            t9 = UnityEngine.Object.op_Inequality(displayedFaction, x21);
            if ((t9 & 1) == 0) goto L_1F893C0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F8936C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F8936C:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1F89388;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1F89388:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F8939C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F8939C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F89410;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t10 == 0) {
                x0 = t10;
                goto L_1F89410;
            }
            Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(t10, displayedFaction);
            L_1F893C0:
            if (MEM64(x20 + 0x168) == 0) {
                x0 = MEM64(x20 + 0x168);
                goto L_1F89410;
            }
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(MEM64(x20 + 0x168), displayedFaction);
            if (MEM64(x20 + 0x168) == 0) {
                x0 = MEM64(x20 + 0x168);
                goto L_1F89410;
            }
            Pixelfactor.IP.UI.ScrollList<object>.ScrollToSelected(MEM64(x20 + 0x168));
            L_1F893F4:
            Pixelfactor.IP.UI.FactionsScreen.Init(x20); // tail call
            return;
            L_1F89410:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F89008 Offset: 0x1F89008
        public static void ShowMissionsScreen(ScreenNavigator uiController)
        {
            if ((*(0x3B0B0EC) & 1) != 0) {
                x19 = uiController;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MissionsScreen>));
                goto L_1F89048;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MissionsScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MissionsScreen>));
            *(0x3B0B0EC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MissionsScreen>));
            L_1F89048:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F89084;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F89084;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0); // tail call
            return;
            L_1F89084:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA141C Offset: 0x1FA141C
        public static void ShowUnitMainScreen(ScreenNavigator uiController)
        {
            if ((*(0x3B0B0ED) & 1) != 0) {
                x19 = uiController;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<DockedScreen>));
                goto L_1FA1468;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<DockedScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<DockedScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<DockedScreen>));
            *(0x3B0B0ED) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<DockedScreen>));
            L_1FA1468:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FA14C4;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA14C4;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToRootScene(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA14C4;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA14C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F88EF0 Offset: 0x1F88EF0
        public static void ShowTransactionsScreen(ScreenNavigator uiController, Faction faction)
        {
            if ((*(0x3B0B0EE) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionTransactionsScreen>));
                goto L_1F88F44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionTransactionsScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionTransactionsScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionTransactionsScreen>));
            *(0x3B0B0EE) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FactionTransactionsScreen>));
            L_1F88F44:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F88FB8;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F88FB8;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F88FB8;
            }
            MEM64(t1 + 0xB8) = faction;
            IL2CPP_WRITE_BARRIER((t1 + 0xB8), faction);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1F88FB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA14C8 Offset: 0x1FA14C8
        public static void ShowJobBoardScreen(ScreenNavigator uiController)
        {
            if ((*(0x3B0B0EF) & 1) != 0) {
                x19 = uiController;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<JobBoardScreen>));
                goto L_1FA1514;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<JobBoardScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<JobBoardScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<JobBoardScreen>));
            *(0x3B0B0EF) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<JobBoardScreen>));
            L_1FA1514:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FA1570;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA1570;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA1570;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA1570:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA1574 Offset: 0x1FA1574
        public static void ToggleMessagesScreen(ScreenNavigator uiController)
        {
            if ((*(0x3B0B0F0) & 1) != 0) {
                x0 = uiController;
                x19 = uiController;
                goto L_1FA15A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.MessagesUI));
            *(0x3B0B0F0) = 1;
            L_1FA15A0:
            if (uiController == 0) goto L_1FA1608;
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(uiController);
            if (t1 == 0) goto L_1FA15E8;
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.MessagesUI) + 0x12C)) goto L_1FA15E8;
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.MessagesUI) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.UI.MessagesUI)) goto L_1FA15F8;
            L_1FA15E8:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowMessagesScreen(uiController); // tail call
            return;
            L_1FA15F8:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(uiController); // tail call
            return;
            L_1FA1608:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA160C Offset: 0x1FA160C
        public static void ToggleGodModeScreen(ScreenNavigator screenNavigator)
        {
            if ((*(0x3B0B0F1) & 1) != 0) {
                x0 = screenNavigator;
                x19 = screenNavigator;
                goto L_1FA1638;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeScreen));
            *(0x3B0B0F1) = 1;
            L_1FA1638:
            if (screenNavigator == 0) goto L_1FA169C;
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(screenNavigator);
            if (t1 == 0) goto L_1FA1680;
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeScreen) + 0x12C)) goto L_1FA1680;
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeScreen) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.UI.Screens.Test.GodModeScreen)) goto L_1FA168C;
            L_1FA1680:
            Pixelfactor.IP.UI.LogScreen.OnGodModeButtonClick(); // tail call
            return;
            L_1FA168C:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(t1); // tail call
            return;
            L_1FA169C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F896A8 Offset: 0x1F896A8
        public static void ShowMessagesScreen(ScreenNavigator uiController)
        {
            if ((*(0x3B0B0F2) & 1) != 0) {
                x19 = uiController;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MessagesUI>));
                goto L_1F896E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MessagesUI>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MessagesUI>));
            *(0x3B0B0F2) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<MessagesUI>));
            L_1F896E8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F89724;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F89724;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0); // tail call
            return;
            L_1F89724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA16A0 Offset: 0x1FA16A0
        public static void ShowCargoTradeScreen(ScreenNavigator uiController, Unit currentUnit, Unit dockUnit)
        {
            if ((*(0x3B0B0F3) & 1) != 0) {
                x1 = currentUnit;
                x19 = dockUnit;
                x2 = dockUnit;
                x20 = currentUnit;
                x21 = uiController;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoTradeScreen>));
                goto L_1FA16F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoTradeScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoTradeScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoTradeScreen>));
            *(0x3B0B0F3) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoTradeScreen>));
            L_1FA16F8:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1FA1784;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA1784;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA1784;
            }
            Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.set_DockedUnit(t1, currentUnit);
            Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.set_DockUnit(t1, dockUnit);
            MEM8(t1 + 0xC0) = 1;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA1784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA1788 Offset: 0x1FA1788
        public static void ShowSellShipScreen(ScreenNavigator uiController)
        {
            if ((*(0x3B0B0F4) & 1) != 0) {
                x19 = uiController;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SellShipScreen>));
                goto L_1FA17D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SellShipScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SellShipScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SellShipScreen>));
            *(0x3B0B0F4) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SellShipScreen>));
            L_1FA17D4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FA1830;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA1830;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA1830;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA1830:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA1834 Offset: 0x1FA1834
        public static void ShowUnitComponentsScreen(ScreenNavigator uiController, Unit unit)
        {
            if ((*(0x3B0B0F5) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitComponentsScreen>));
                goto L_1FA1888;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitComponentsScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitComponentsScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitComponentsScreen>));
            *(0x3B0B0F5) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitComponentsScreen>));
            L_1FA1888:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA18FC;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA18FC;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA18FC;
            }
            MEM64(t1 + 0xD0) = unit;
            IL2CPP_WRITE_BARRIER((t1 + 0xD0), unit);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA18FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F88B70 Offset: 0x1F88B70
        public static void ShowGodModeScreen(ScreenNavigator uiController)
        {
            if ((*(0x3B0B0F6) & 1) != 0) {
                x19 = uiController;
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<GodModeScreen>));
                goto L_1F88BB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<GodModeScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<GodModeScreen>));
            *(0x3B0B0F6) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<GodModeScreen>));
            L_1F88BB0:
            Pixelfactor.IP.UI.Screens.Test.GodModeUtils.OnGodModeActionExecuted();
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F88BF4;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F88BF4;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0); // tail call
            return;
            L_1F88BF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA1900 Offset: 0x1FA1900
        public static void ShowShipScanScreen(ScreenNavigator uiController, Unit unit)
        {
            if ((*(0x3B0B0F7) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ShipScanScreen>));
                goto L_1FA1954;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ShipScanScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ShipScanScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ShipScanScreen>));
            *(0x3B0B0F7) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ShipScanScreen>));
            L_1FA1954:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA19CC;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA19CC;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA19CC;
            }
            MEM64(t1 + 0x140) = unit;
            IL2CPP_WRITE_BARRIER((t1 + 0x140), unit);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA19CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA19D0 Offset: 0x1FA19D0
        public static void ShowUnitInfoScreen(ScreenNavigator uiController, Unit unit)
        {
            if ((*(0x3B0B0F8) & 1) != 0) {
                x0 = uiController;
                x1 = unit;
                x19 = uiController;
                x20 = unit;
                goto L_1FA1A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B0F8) = 1;
            L_1FA1A04:
            if (unit == 0) goto L_1FA1AC4;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 != 4) goto L_1FA1A9C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x80);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FA1A38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x80);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FA1A38:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1FA1AB4;
            if (MEM64(unit + 0x80) == 0) {
                x0 = t2;
                goto L_1FA1AC4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(unit + 0x80) + 0x18);
                goto L_1FA1A68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(unit + 0x80) + 0x18);
            L_1FA1A68:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1FA1AB4;
            if (MEM64(unit + 0x80) == 0) {
                x0 = t3;
                goto L_1FA1AC4;
            }
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoInfoScreen(uiController, MEM64(MEM64(unit + 0x80) + 0x18)); // tail call
            return;
            L_1FA1A9C:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowShipInfoScreen(uiController, unit); // tail call
            return;
            L_1FA1AB4:
            return;
            L_1FA1AC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA1B94 Offset: 0x1FA1B94
        public static void ShowShipInfoScreen(ScreenNavigator uiController, Unit unit)
        {
            if ((*(0x3B0B0F9) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitInfoScreen>));
                goto L_1FA1BE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitInfoScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitInfoScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitInfoScreen>));
            *(0x3B0B0F9) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UnitInfoScreen>));
            L_1FA1BE8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA1C60;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA1C60;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA1C60;
            }
            MEM64(t1 + 0x168) = unit;
            IL2CPP_WRITE_BARRIER((t1 + 0x168), unit);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA1C60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA1C64 Offset: 0x1FA1C64
        public static void ShowScratchcardScreen(ScreenNavigator uiController, Faction faction)
        {
            if ((*(0x3B0B0FA) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ScratchcardScreen>));
                goto L_1FA1CB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ScratchcardScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ScratchcardScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ScratchcardScreen>));
            *(0x3B0B0FA) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ScratchcardScreen>));
            L_1FA1CB8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA1D2C;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA1D2C;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA1D2C;
            }
            MEM64(t1 + 0xC8) = faction;
            IL2CPP_WRITE_BARRIER((t1 + 0xC8), faction);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA1D2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA1D30 Offset: 0x1FA1D30
        public static void ShowBuildModePlacementScreen(ScreenNavigator uiController, BuildModeItemWrapper buildModeItemWrapper, Action<BuildModePlacementScreen> setupAction)
        {
            if ((*(0x3B0B0FB) & 1) != 0) {
                x1 = buildModeItemWrapper;
                x19 = setupAction;
                x2 = setupAction;
                x20 = buildModeItemWrapper;
                x21 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FA1DA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuildModePlacementScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuildModePlacementScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuildModePlacementScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.ThrowIfScreenNull<BuildModePlacementScreen>()));
            *(0x3B0B0FB) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FA1DA4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FA1DB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FA1DB4:
            if (*(0x3B067FB) != 0) goto L_1FA1DD4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FA1DD4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FA1DE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FA1DE8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FA1EB4;
            }
            Pixelfactor.IP.Engine.EngineASX.TrySetCameraSpectatorEnabled(MEM64(MEM64(x0 + 0xB8) + 0x10), 0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuildModePlacementScreen>));
            if (x0 == 0) goto L_1FA1EB4;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA1EB4;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ThrowIfScreenNull<object>(x0, t1);
            if (t1 == 0) goto L_1FA1EB4;
            MEM64(t1 + 0xD8) = buildModeItemWrapper;
            IL2CPP_WRITE_BARRIER((t1 + 0xD8), buildModeItemWrapper);
            if (setupAction == 0) {
                x21 = t1;
                goto L_1FA1E98;
            }
            t2 = INDIRECT_CALL(MEM64(setupAction + 0x18))(MEM64(setupAction + 0x40), t1, MEM64(setupAction + 0x28), x3, x4, x5, x6, x7);
            x21 = t1;
            L_1FA1E98:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x21); // tail call
            return;
            L_1FA1EB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA1EB8 Offset: 0x1FA1EB8
        public static void ShowChangeSectorAppearanceScreen(ScreenNavigator uiController)
        {
            if ((*(0x3B0B0FC) & 1) != 0) {
                x19 = uiController;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ChangeSectorAppearanceScreen>));
                goto L_1FA1F14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ChangeSectorAppearanceScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ChangeSectorAppearanceScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ChangeSectorAppearanceScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.ThrowIfScreenNull<ChangeSectorAppearanceScreen>()));
            *(0x3B0B0FC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ChangeSectorAppearanceScreen>));
            L_1FA1F14:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FA1F94;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA1F94;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ThrowIfScreenNull<object>(x0, t1);
            if (t1 == 0) goto L_1FA1F94;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA1F94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        private static void ThrowIfScreenNull<T>(ScreenNavigationRequest<T> loadRequest, ScreenBase screen) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScreenNavigatorExtensions.ThrowIfScreenNull<object>
        // RVA: 0xDC7BF8 Offset: 0xDC7BF8
        private static void ThrowIfScreenNull<T>(ScreenNavigationRequest<T> loadRequest, ScreenBase screen)
        {
            if (MEM64(x2 + 0x38) != 0) {
                x1 = screen;
                x19 = x2;
                x20 = screen;
                goto L_DC7C2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            if (MEM64(x2 + 0x38) != 0) {
                x19 = x2;
                goto L_DC7C2C;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x19 = x2;
            L_DC7C2C:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_DC7C44;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_DC7C44:
            t1 = UnityEngine.Object.op_Equality(screen, 0);
            if ((t1 & 1) != 0) goto L_DC7C64;
            return;
            L_DC7C64:
            il2cpp_helper_0xB0E95C(typeof(System.Type));
            il2cpp_helper_0x8B28FC(x0);
            t2 = System.Type.GetTypeFromHandle(MEM64(MEM64(x19 + 0x38)));
            il2cpp_helper_0xB0E95C("Screen could not be loaded for request for screen type of {0}" /* string literal */);
            t3 = System.String.Format(x0, t2);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.Exception.ctor(x0, t3);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.ThrowIfScreenNull<object>()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1FA1F98 Offset: 0x1FA1F98
        public static void ShowHypersleepScreen(ScreenNavigator uiController)
        {
            if ((*(0x3B0B0FD) & 1) != 0) {
                x19 = uiController;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<HypersleepScreen>));
                goto L_1FA1FE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<HypersleepScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<HypersleepScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<HypersleepScreen>));
            *(0x3B0B0FD) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<HypersleepScreen>));
            L_1FA1FE4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FA2040;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA2040;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA2040;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA2040:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA2044 Offset: 0x1FA2044
        public static void ShowBuildModeScreen(ScreenNavigator uiController)
        {
            if ((*(0x3B0B0FE) & 1) != 0) {
                x19 = uiController;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuildModeScreen>));
                goto L_1FA20B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.BuildModeItemSelectedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuildModeScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuildModeScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuildModeScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c.<ShowBuildModeScreen>b__58_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c));
            *(0x3B0B0FE) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuildModeScreen>));
            L_1FA20B8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FA21BC;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA21BC;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (MEM32(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c) + 0xE0) != 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c));
                x8 = typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c);
                goto L_1FA2124;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c));
            x19 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c));
            x8 = typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c);
            L_1FA2124:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1FA2190;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.BuildModeItemSelectedHandler));
                goto L_1FA214C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.BuildModeItemSelectedHandler));
            x8 = MEM64(x22);
            L_1FA214C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FA21BC;
            Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.BuildModeItemSelectedHandler.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c.<ShowBuildModeScreen>b__58_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_1FA2190:
            if (x19 == 0) goto L_1FA21BC;
            Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.add_BuildModeItemSelected(x19, x20);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x19); // tail call
            return;
            L_1FA21BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA21C0 Offset: 0x1FA21C0
        public static void ShowCustomBuildModeScreen(ScreenNavigator uiController, BuildModeScreen.BuildModeItemSelectedHandler itemSelectedHandler)
        {
            if ((*(0x3B0B0FF) & 1) != 0) {
                x1 = itemSelectedHandler;
                x19 = itemSelectedHandler;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuildModeScreen>));
                goto L_1FA2214;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuildModeScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuildModeScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuildModeScreen>));
            *(0x3B0B0FF) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<BuildModeScreen>));
            L_1FA2214:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA2288;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA2288;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA2288;
            }
            Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.add_BuildModeItemSelected(t1, itemSelectedHandler);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA2288:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA228C Offset: 0x1FA228C
        public static void TogglePropertyScreen(ScreenNavigator screenNavigator)
        {
            if ((*(0x3B0B100) & 1) != 0) {
                x0 = screenNavigator;
                x19 = screenNavigator;
                goto L_1FA22B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen));
            *(0x3B0B100) = 1;
            L_1FA22B8:
            if (screenNavigator == 0) goto L_1FA2324;
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(screenNavigator);
            if (t1 == 0) goto L_1FA2300;
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen) + 0x12C)) goto L_1FA2300;
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.Screens.PropertyScreen) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.UI.Screens.PropertyScreen)) goto L_1FA2314;
            L_1FA2300:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowPropertyScreen(screenNavigator, 0); // tail call
            return;
            L_1FA2314:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(screenNavigator); // tail call
            return;
            L_1FA2324:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F89464 Offset: 0x1F89464
        public static void ShowPropertyScreen(ScreenNavigator uiController, Action<PropertyScreen> setupAction)
        {
            if ((*(0x3B0B101) & 1) != 0) {
                x1 = setupAction;
                x19 = setupAction;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PropertyScreen>));
                goto L_1F894B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PropertyScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PropertyScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PropertyScreen>));
            *(0x3B0B101) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PropertyScreen>));
            L_1F894B8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F89540;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F89540;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F89540;
            }
            Pixelfactor.IP.UI.Screens.PropertyScreen.ResetFiltersWhenShown(t1);
            if (setupAction == 0) {
                x20 = t1;
                goto L_1F89528;
            }
            t2 = INDIRECT_CALL(MEM64(setupAction + 0x18))(MEM64(setupAction + 0x40), t1, MEM64(setupAction + 0x28), x3, x4, x5, x6, x7);
            x20 = t1;
            L_1F89528:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x20); // tail call
            return;
            L_1F89540:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F89590 Offset: 0x1F89590
        public static void ShowTopPilotsScreen(ScreenNavigator uiController)
        {
            if ((*(0x3B0B102) & 1) != 0) {
                x19 = uiController;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<TopPilotsScreen>));
                goto L_1F895DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<TopPilotsScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<TopPilotsScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<TopPilotsScreen>));
            *(0x3B0B102) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<TopPilotsScreen>));
            L_1F895DC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F89638;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F89638;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F89638;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1F89638:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA2328 Offset: 0x1FA2328
        public static void ShowSectorMapScreen(ScreenNavigator uiController, Sector sector, Action<SectorMapScreen> setupAction)
        {
            if ((*(0x3B0B103) & 1) != 0) {
                x1 = sector;
                x19 = setupAction;
                x2 = setupAction;
                x20 = uiController;
                x21 = sector;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SectorMapScreen>));
                goto L_1FA238C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SectorMapScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SectorMapScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SectorMapScreen>.set_ReuseLoadedExistingScreen()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SectorMapScreen>));
            *(0x3B0B103) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<SectorMapScreen>));
            L_1FA238C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1FA25C0;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            MEM32(x0 + 0x20) = 1;
            if (uiController == 0) goto L_1FA25C0;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA25C0;
            }
            if (MEM64(t1 + 0xB8) == 0) {
                x0 = MEM64(t1 + 0xB8);
                goto L_1FA25C0;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.set_Sector(MEM64(t1 + 0xB8), sector);
            if (MEM64(t1 + 0xB8) == 0) goto L_1FA25C0;
            if (MEM64(MEM64(t1 + 0xB8) + 0x58) == 0) goto L_1FA25C0;
            MEM8(MEM64(MEM64(t1 + 0xB8) + 0x58) + 0x18) = 0;
            MEM8(t1 + 0x18) = 0;
            if (MEM64(MEM64(MEM64(t1 + 0xB8) + 0x58) + 0xC0) == 0) {
                x0 = MEM64(MEM64(MEM64(t1 + 0xB8) + 0x58) + 0xC0);
                goto L_1FA25C0;
            }
            MEM8(MEM64(MEM64(MEM64(t1 + 0xB8) + 0x58) + 0xC0) + 0xA1) = 0;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.ClearSelection(MEM64(MEM64(MEM64(t1 + 0xB8) + 0x58) + 0xC0));
            if (MEM64(t1 + 0xB8) == 0) {
                x0 = MEM64(t1 + 0xB8);
                goto L_1FA25C0;
            }
            if (MEM64(MEM64(t1 + 0xB8) + 0x58) == 0) {
                x0 = MEM64(t1 + 0xB8);
                goto L_1FA25C0;
            }
            if (MEM64(MEM64(MEM64(t1 + 0xB8) + 0x58) + 0xC0) == 0) {
                x0 = MEM64(t1 + 0xB8);
                goto L_1FA25C0;
            }
            MEM8(MEM64(MEM64(MEM64(t1 + 0xB8) + 0x58) + 0xC0) + 0xA0) = 1;
            MEM8(t1 + 0xB1) = 1;
            MEM64(MEM64(t1 + 0xB8) + 0x70) = 0;
            MEM8((MEM64(t1 + 0xB8) + 0x70) - 0x8) = 0;
            IL2CPP_WRITE_BARRIER((MEM64(t1 + 0xB8) + 0x70), 0);
            if (MEM64(t1 + 0xB8) == 0) {
                x0 = MEM64(t1 + 0xB8);
                goto L_1FA25C0;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.SetTitleToSectorName(MEM64(t1 + 0xB8));
            if (MEM64(t1 + 0xB8) == 0) goto L_1FA25C0;
            if (MEM64(MEM64(t1 + 0xB8) + 0x58) == 0) {
                x0 = MEM64(MEM64(t1 + 0xB8) + 0x58);
                goto L_1FA25C0;
            }
            MEM64(MEM64(MEM64(t1 + 0xB8) + 0x58) + 0xD8) = 0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(t1 + 0xB8) + 0x58) + 0xD8), 0);
            if (MEM64(t1 + 0xB8) == 0) goto L_1FA25C0;
            if (MEM64(MEM64(t1 + 0xB8) + 0x58) == 0) {
                x0 = MEM64(MEM64(t1 + 0xB8) + 0x58);
                goto L_1FA25C0;
            }
            MEM64(MEM64(MEM64(t1 + 0xB8) + 0x58) + 0xD0) = 0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(t1 + 0xB8) + 0x58) + 0xD0), 0);
            if (MEM64(t1 + 0xB8) == 0) goto L_1FA25C0;
            if (MEM64(MEM64(t1 + 0xB8) + 0x58) == 0) {
                x0 = MEM64(MEM64(t1 + 0xB8) + 0x58);
                goto L_1FA25C0;
            }
            MEM64(MEM64(MEM64(t1 + 0xB8) + 0x58) + 0xE0) = 0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(t1 + 0xB8) + 0x58) + 0xE0), 0);
            if (MEM64(t1 + 0xB8) == 0) goto L_1FA25C0;
            if (MEM64(MEM64(t1 + 0xB8) + 0x58) == 0) {
                x0 = MEM64(MEM64(t1 + 0xB8) + 0x58);
                goto L_1FA25C0;
            }
            MEM64(MEM64(MEM64(t1 + 0xB8) + 0x58) + 0xC8) = 0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(t1 + 0xB8) + 0x58) + 0xC8), 0);
            if (MEM64(t1 + 0xB8) == 0) goto L_1FA25C0;
            if (MEM64(MEM64(t1 + 0xB8) + 0x58) == 0) {
                x0 = MEM64(MEM64(t1 + 0xB8) + 0x58);
                goto L_1FA25C0;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.UpdateMapSize(MEM64(MEM64(t1 + 0xB8) + 0x58));
            t2 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.get_SectorMap(t1);
            if (*(0x3B0666F) != 0) {
                x0 = t2;
                x20 = t1;
                x21 = t2;
                goto L_1FA2520;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = t1;
            x21 = t2;
            L_1FA2520:
            if (x21 == 0) goto L_1FA25C0;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CenterOnSectorPosition(x21, 0);
            if (MEM64(x20 + 0xB8) == 0) {
                x0 = MEM64(x20 + 0xB8);
                goto L_1FA25C0;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.Redraw(MEM64(x20 + 0xB8));
            if (MEM64(x20 + 0xB8) == 0) {
                x0 = MEM64(x20 + 0xB8);
                goto L_1FA25C0;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.SetNextMapAutoRebuildTime(MEM64(x20 + 0xB8));
            if (MEM64(x20 + 0xB8) == 0) goto L_1FA25C0;
            if (MEM64(MEM64(x20 + 0xB8) + 0x18) == 0) {
                x0 = MEM64(MEM64(x20 + 0xB8) + 0x18);
                goto L_1FA25C0;
            }
            t3 = UnityEngine.Component.get_gameObject(MEM64(MEM64(x20 + 0xB8) + 0x18));
            if (t3 == 0) {
                x0 = t3;
                goto L_1FA25C0;
            }
            UnityEngine.GameObject.SetActive(t3, 0);
            if (setupAction == 0) goto L_1FA25A8;
            t4 = INDIRECT_CALL(MEM64(setupAction + 0x18))(MEM64(setupAction + 0x40), x20, MEM64(setupAction + 0x28), x3, x4, x5, x6, x7);
            L_1FA25A8:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x20); // tail call
            return;
            L_1FA25C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA25C4 Offset: 0x1FA25C4
        public static void ShowSectorMapScreenShowingUnit(ScreenNavigator uiController, Unit unit)
        {
            if ((*(0x3B0B104) & 1) != 0) {
                x1 = unit;
                x19 = uiController;
                x20 = unit;
                x22 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass64_0));
                goto L_1FA2618;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass64_0.<ShowSectorMapScreenShowingUnit>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass64_0));
            *(0x3B0B104) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass64_0));
            L_1FA2618:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA269C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass64_0.ctor(x0);
            MEM64(x0 + 0x10) = unit;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), unit);
            if (MEM64((x0 + 0x10)) == 0) goto L_1FA269C;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapScreen>));
            if (x0 == 0) goto L_1FA269C;
            System.Action<object>.ctor(x0, x0, methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass64_0.<ShowSectorMapScreenShowingUnit>b__0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(uiController, MEM64(MEM64((x0 + 0x10)) + 0x20), x0); // tail call
            return;
            L_1FA269C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8DBA8 Offset: 0x1F8DBA8
        public static void ShowSectorMapScreenForUnitRespectingIntel(ScreenNavigator screenNavigator, Unit unit, Sector fallBackSector, Vector3 fallBackSectorPosition)
        {
            if ((*(0x3B0B105) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = unit;
                x19 = screenNavigator;
                x2 = fallBackSector;
                x20 = fallBackSector;
                x22 = unit;
                x23 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass65_0));
                x3 = fallBackSectorPosition;
                goto L_1F8DC9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass65_0.<ShowSectorMapScreenForUnitRespectingIntel>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass65_0));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass65_1.<ShowSectorMapScreenForUnitRespectingIntel>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass65_1));
            IL2CPP_RUNTIME_CLASS_INIT("Expected unit with valid sector" /* string literal */);
            *(0x3B0B105) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass65_0));
            L_1F8DC9C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1F8DFE8;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass65_0.ctor(x0);
            MEM64(x0 + 0x10) = unit;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), unit);
            MEM64((x0 + 0x10) + 0x8) = f10;
            MEM64((x0 + 0x10) + 0x10) = f9;
            MEM32((x0 + 0x10) + 0x10) = f8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = x0;
                x22 = MEM64((x0 + 0x10));
                x23 = (x0 + 0x10);
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1F8DCEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = x0;
            x22 = MEM64((x0 + 0x10));
            x23 = (x0 + 0x10);
            x26 = &slot(typeof(UnityEngine.Object));
            L_1F8DCEC:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) {
                x25 = &slot(typeof(System.Action<SectorMapScreen>));
                goto L_1F8DF30;
            }
            if (MEM64(x23) == 0) {
                x0 = t1;
                goto L_1F8DFE8;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x23) + 0x20);
                x25 = &slot(typeof(System.Action<SectorMapScreen>));
                goto L_1F8DD24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(MEM64(x23) + 0x20);
            x25 = &slot(typeof(System.Action<SectorMapScreen>));
            L_1F8DD24:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1F8DF30;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass65_1));
            if (x0 == 0) goto L_1F8DFE8;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass65_1.ctor(x0);
            MEM64(x0 + 0x50) = x21;
            IL2CPP_WRITE_BARRIER((x0 + 0x50), x21);
            if (MEM64((x0 + 0x50)) == 0) goto L_1F8DFE8;
            if (MEM64(MEM64((x0 + 0x50)) + 0x10) == 0) goto L_1F8DFE8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x22 = x0;
                x23 = (x0 + 0x50);
                x24 = MEM8(MEM64(MEM64((x0 + 0x50)) + 0x10) + 0x18);
                x27 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x9 = MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0);
                goto L_1F8DD98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = x0;
            x23 = (x0 + 0x50);
            x24 = MEM8(MEM64(MEM64((x0 + 0x50)) + 0x10) + 0x18);
            x27 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F8DD98:
            if (*(0x3B07B16) != 0) goto L_1F8DDB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F8DDB8:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_1F8DDCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_1F8DDCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F8DFE8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F8DFE8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_1F8DFE8;
            MEM32(x22 + 0x10) = MEM32((x24 == 0 ? (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) + 0x18) : (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) + 0x24)));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F8DE18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F8DE18:
            if (*(0x3B067FB) != 0) goto L_1F8DE38;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F8DE38:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1F8DE4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1F8DE4C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F8DFE8;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_1F8DFE8;
            }
            if (MEM64(x23) == 0) {
                x0 = t3;
                goto L_1F8DFE8;
            }
            if (MEM64(MEM64(x23) + 0x10) == 0) {
                x0 = t3;
                goto L_1F8DFE8;
            }
            local_78 = 0;
            System.Nullable<float>.ctor((sp + 0x78), methodof(System.Nullable<float>..ctor()));
            if (MEM64(t3 + 0xA0) == 0) goto L_1F8DFE8;
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetDiscoveryData(MEM64(t3 + 0xA0), MEM32(MEM64(MEM64(x23) + 0x10) + 0xD8), 0);
            local_70 = local_38;
            local_50 = local_18;
            local_58 = local_28;
            local_40 = local_8;
            MEM64(x22 + 0x48) = local_38;
            MEM64(x22 + 0x38) = local_28;
            MEM64(x22 + 0x28) = local_18;
            MEM64(x22 + 0x18) = local_8;
            IL2CPP_WRITE_BARRIER((x22 + 0x28), 0);
            if (MEM8(x22 + 0x18) == 0) goto L_1F8DF5C;
            System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value((x22 + 0x18));
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1F8DFE8;
            x23 = x0;
            x8 = &slot(methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass65_1.<ShowSectorMapScreenForUnitRespectingIntel>b__1()));
            goto L_1F8DF9C;
            L_1F8DF30:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x22 = &slot("Expected unit with valid sector" /* string literal */);
                goto L_1F8DF50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x22 = &slot("Expected unit with valid sector" /* string literal */);
            L_1F8DF50:
            UnityEngine.Debug.LogError(MEM64(x22));
            L_1F8DF5C:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1F8DF6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1F8DF6C:
            t5 = UnityEngine.Object.op_Inequality(fallBackSector, 0);
            if ((t5 & 1) == 0) goto L_1F8DFC0;
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1F8DFE8;
            x22 = x21;
            x23 = x0;
            x8 = &slot(methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass65_0.<ShowSectorMapScreenForUnitRespectingIntel>b__0()));
            L_1F8DF9C:
            System.Action<object>.ctor(x23, x22, MEM64(x8));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(screenNavigator, fallBackSector, x23);
            L_1F8DFC0:
            return;
            L_1F8DFE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA26A0 Offset: 0x1FA26A0
        public static void ShowSectorMapScreenShowingSectorPosition(ScreenNavigator screenNavigator, Sector sector, Vector3 sectorPosition)
        {
            if ((*(0x3B0B106) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = sector;
                x19 = sector;
                x2 = sectorPosition;
                x20 = screenNavigator;
                x22 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass66_0));
                goto L_1FA2708;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass66_0.<ShowSectorMapScreenShowingSectorPosition>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass66_0));
            *(0x3B0B106) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass66_0));
            L_1FA2708:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA277C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass66_0.ctor(x0);
            MEM64(x0 + 0x10) = f10;
            MEM64(x0 + 0x18) = f9;
            MEM32(x0 + 0x18) = f8;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapScreen>));
            if (x0 == 0) goto L_1FA277C;
            System.Action<object>.ctor(x0, x0, methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass66_0.<ShowSectorMapScreenShowingSectorPosition>b__0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(screenNavigator, sector, x0); // tail call
            return;
            L_1FA277C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8DFEC Offset: 0x1F8DFEC
        public static void ShowSectorMapScreenShowingWorldPosition(ScreenNavigator screenNavigator, Sector sector, Vector3 worldPosition)
        {
            if ((*(0x3B0B107) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = sector;
                x19 = screenNavigator;
                x2 = worldPosition;
                x20 = sector;
                x22 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass67_0));
                goto L_1F8E054;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass67_0.<ShowSectorMapScreenShowingWorldPosition>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass67_0));
            *(0x3B0B107) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass67_0));
            L_1F8E054:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F8E0E0;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass67_0.ctor(x0);
            MEM64(x0 + 0x10) = sector;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), sector);
            MEM64((x0 + 0x10) + 0x8) = f10;
            MEM64((x0 + 0x10) + 0x10) = f9;
            MEM32((x0 + 0x10) + 0x10) = f8;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapScreen>));
            if (x0 == 0) goto L_1F8E0E0;
            System.Action<object>.ctor(x0, x0, methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass67_0.<ShowSectorMapScreenShowingWorldPosition>b__0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(screenNavigator, MEM64((x0 + 0x10)), x0); // tail call
            return;
            L_1F8E0E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA2780 Offset: 0x1FA2780
        public static void ToggleSectorMapScreenWhenPilotting(ScreenNavigator screenNavigator)
        {
            if ((*(0x3B0B108) & 1) != 0) {
                x0 = screenNavigator;
                x19 = screenNavigator;
                goto L_1FA27AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen));
            *(0x3B0B108) = 1;
            L_1FA27AC:
            if (screenNavigator == 0) goto L_1FA2814;
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(screenNavigator);
            if (t1 == 0) goto L_1FA27F4;
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen) + 0x12C)) goto L_1FA27F4;
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen)) goto L_1FA2804;
            L_1FA27F4:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreenWhenPilotting(screenNavigator); // tail call
            return;
            L_1FA2804:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(screenNavigator); // tail call
            return;
            L_1FA2814:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F89C14 Offset: 0x1F89C14
        public static void ShowSectorMapScreenWhenPilotting(ScreenNavigator uiController)
        {
            if ((*(0x3B0B109) & 1) != 0) {
                x19 = uiController;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F89C70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c.<ShowSectorMapScreenWhenPilotting>b__69_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c));
            *(0x3B0B109) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F89C70:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F89C80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F89C80:
            if (*(0x3B067FB) != 0) goto L_1F89CA0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F89CA0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F89CB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F89CB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F89D64;
            if (MEM32(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c);
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                x23 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c));
                goto L_1F89CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c));
            x0 = typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c);
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            x23 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c));
            L_1F89CE0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_1F89D48;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<SectorMapScreen>));
                goto L_1F89D04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Action<SectorMapScreen>));
            L_1F89D04:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F89D64;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c.<ShowSectorMapScreenWhenPilotting>b__69_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_1F89D48:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(uiController, x20, x21); // tail call
            return;
            L_1F89D64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA2818 Offset: 0x1FA2818
        public static void ToggleLogScreen(ScreenNavigator screenNavigator)
        {
            if ((*(0x3B0B10A) & 1) != 0) {
                x0 = screenNavigator;
                x19 = screenNavigator;
                goto L_1FA2844;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.LogScreen));
            *(0x3B0B10A) = 1;
            L_1FA2844:
            if (screenNavigator == 0) goto L_1FA28AC;
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(screenNavigator);
            if (t1 == 0) goto L_1FA288C;
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.LogScreen) + 0x12C)) goto L_1FA288C;
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.LogScreen) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.UI.LogScreen)) goto L_1FA289C;
            L_1FA288C:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowLogScreen(screenNavigator); // tail call
            return;
            L_1FA289C:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(screenNavigator); // tail call
            return;
            L_1FA28AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA28B0 Offset: 0x1FA28B0
        public static void ShowLogScreen(ScreenNavigator uiController)
        {
            if ((*(0x3B0B10B) & 1) != 0) {
                x19 = uiController;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<LogScreen>));
                goto L_1FA2908;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<LogScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<LogScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<LogScreen>.set_ReuseLoadedExistingScreen()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<LogScreen>));
            *(0x3B0B10B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<LogScreen>));
            L_1FA2908:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FA2968;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA2968;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            MEM32(x0 + 0x20) = 0;
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA2968;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA2968:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA296C Offset: 0x1FA296C
        public static void ShowCargoTradeItemScreen(ScreenNavigator uiController, Unit dockedUnit, Unit dockUnit, CargoClass cargoClass)
        {
            if ((*(0x3B0B10C) & 1) != 0) {
                x1 = dockedUnit;
                x19 = cargoClass;
                x2 = dockUnit;
                x20 = dockUnit;
                x21 = dockedUnit;
                x22 = uiController;
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoTradeItemScreen>));
                x3 = cargoClass;
                goto L_1FA29CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoTradeItemScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoTradeItemScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoTradeItemScreen>));
            *(0x3B0B10C) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoTradeItemScreen>));
            L_1FA29CC:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1FA2A64;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA2A64;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA2A64;
            }
            Pixelfactor.IP.UI.CargoTradeItemScreen.set_DockedUnit(t1, dockedUnit);
            Pixelfactor.IP.UI.CargoTradeItemScreen.set_DockUnit(t1, dockUnit);
            Pixelfactor.IP.UI.CargoTradeItemScreen.set_CargoClass(t1, cargoClass);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA2A64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA2A68 Offset: 0x1FA2A68
        public static void ToggleCustomUniverseMapScreen(ScreenNavigator screenNavigator, Action<UniverseMapScreen> setupAction, Action<UniverseMapScreen> postRefreshAction)
        {
            if ((*(0x3B0B10D) & 1) != 0) {
                x0 = screenNavigator;
                x1 = setupAction;
                x19 = postRefreshAction;
                x2 = postRefreshAction;
                x20 = setupAction;
                x21 = screenNavigator;
                goto L_1FA2AA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen));
            *(0x3B0B10D) = 1;
            L_1FA2AA0:
            if (screenNavigator == 0) goto L_1FA2B18;
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(screenNavigator);
            if (t1 == 0) goto L_1FA2AE8;
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen) + 0x12C)) goto L_1FA2AE8;
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen)) goto L_1FA2B04;
            L_1FA2AE8:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(screenNavigator, setupAction, postRefreshAction); // tail call
            return;
            L_1FA2B04:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(screenNavigator); // tail call
            return;
            L_1FA2B18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F898D8 Offset: 0x1F898D8
        public static void ShowCustomUniverseMapScreen(ScreenNavigator uiController, Action<UniverseMapScreen> setupAction, Action<UniverseMapScreen> postRefreshAction)
        {
            if ((*(0x3B0B10E) & 1) != 0) {
                x1 = setupAction;
                x19 = postRefreshAction;
                x2 = postRefreshAction;
                x20 = setupAction;
                x21 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UniverseMapScreen>));
                goto L_1F8997C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseMapItemUI>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UniverseMapScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UniverseMapScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UniverseMapScreen>.set_ReuseLoadedExistingScreen()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT("Universe Map" /* string literal */);
            *(0x3B0B10E) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UniverseMapScreen>));
            L_1F8997C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F89B44;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            MEM32(x0 + 0x20) = 1;
            if (uiController == 0) goto L_1F89B44;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F89B44;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ClearSelectedItem(t1);
            if (MEM64(t1 + 0xD8) == 0) {
                x0 = MEM64(t1 + 0xD8);
                x21 = t1;
                goto L_1F89B44;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapZoomer.ResetZoom(MEM64(t1 + 0xD8));
            MEM8(t1 + 0x18) = 0;
            MEM8(t1 + 0xB2) = 0;
            MEM64(t1 + 0xB8) = 0;
            IL2CPP_WRITE_BARRIER((t1 + 0xB8), 0);
            MEM64(t1 + 0xC0) = 0;
            IL2CPP_WRITE_BARRIER((t1 + 0xC0), 0);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(t1, "Universe Map" /* string literal */);
            MEM8(t1 + 0x158) = 1;
            MEM64(t1 + 0x120) = 0;
            IL2CPP_WRITE_BARRIER((t1 + 0x120), 0);
            MEM8(t1 + 0x118) = 1;
            MEM8(t1 + 0xB1) = 1;
            MEM64(t1 + 0x108) = 0;
            IL2CPP_WRITE_BARRIER((t1 + 0x108), 0);
            MEM8(t1 + 0x159) = 0;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RebuildIfNeededAndApplyPlayerIntel(t1);
            if (MEM64(t1 + 0x1A8) == 0) {
                x0 = MEM64(t1 + 0x1A8);
                x21 = t1;
                goto L_1F89B44;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(t1 + 0x1A8));
            x0 = t2;
            x21 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.MoveNext()));
            L_1F89AA0:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F89AD0;
            }
            if (0 == 0) {
                x0 = t3;
                goto L_1F89B3C;
            }
            if (*(0x68) == 0) {
                x0 = *(0x68);
                goto L_1F89B40;
            }
            UnityEngine.Behaviour.set_enabled(*(0x68), 0);
            goto L_1F89AA0;
            L_1F89AD0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F89ADC:
            if (setupAction == 0) goto L_1F89AF4;
            t4 = INDIRECT_CALL(MEM64(setupAction + 0x18))(MEM64(setupAction + 0x40), x21, MEM64(setupAction + 0x28), x3, x4, x5, x6, x7);
            L_1F89AF4:
            MEM8(x21 + 0x159) = (MEM64(x21 + 0x120) != 0 ? 1 : 0);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x21);
            if (postRefreshAction == 0) goto L_1F89B28;
            t5 = INDIRECT_CALL(MEM64(postRefreshAction + 0x18))(MEM64(postRefreshAction + 0x40), x21, MEM64(postRefreshAction + 0x28), x3, x4, x5, x6, x7);
            L_1F89B28:
            return;
            L_1F89B3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F89B40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F89B44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F89B54;
            L_1F89B54:
            if (x1 != 1) {
                x22 = x0;
                goto L_1F89B90;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_1F89ADC;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x22 = x0;
            L_1F89B90:
            x23 = 0;
            goto L_1F89B9C;
            L_1F89B9C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x23 != 0) goto L_1F89BBC;
            _Unwind_Resume(x22);
            L_1F89BBC:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FA2B1C Offset: 0x1FA2B1C
        public static void ShowPatrolOrderCreatorScreen(ScreenNavigator uiController, Action<PatrolOrderCreatorScreen> setupAction)
        {
            if ((*(0x3B0B10F) & 1) != 0) {
                x1 = setupAction;
                x19 = setupAction;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PatrolOrderCreatorScreen>));
                goto L_1FA2B70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PatrolOrderCreatorScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PatrolOrderCreatorScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PatrolOrderCreatorScreen>));
            *(0x3B0B10F) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PatrolOrderCreatorScreen>));
            L_1FA2B70:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA2BF0;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA2BF0;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (setupAction == 0) {
                x0 = t1;
                x20 = t1;
                goto L_1FA2BD4;
            }
            t2 = INDIRECT_CALL(MEM64(setupAction + 0x18))(MEM64(setupAction + 0x40), t1, MEM64(setupAction + 0x28), x3, x4, x5, x6, x7);
            x0 = t2;
            x20 = t1;
            L_1FA2BD4:
            if (x20 == 0) goto L_1FA2BF0;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x20); // tail call
            return;
            L_1FA2BF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA2BF4 Offset: 0x1FA2BF4
        public static void ShowNewFleetOrderScreen(ScreenNavigator screenNavigator, NewOrderTarget newOrderTarget, Action orderIssuedCallback, bool stack = True)
        {
            if ((*(0x3B0B110) & 1) != 0) {
                x1 = newOrderTarget;
                x19 = orderIssuedCallback;
                x2 = orderIssuedCallback;
                x20 = newOrderTarget;
                x21 = stack;
                x22 = screenNavigator;
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<NewFleetOrderScreen>));
                x3 = stack;
                goto L_1FA2C54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<NewFleetOrderScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<NewFleetOrderScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<NewFleetOrderScreen>));
            *(0x3B0B110) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<NewFleetOrderScreen>));
            L_1FA2C54:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1FA2CE4;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (screenNavigator == 0) goto L_1FA2CE4;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(screenNavigator, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA2CE4;
            }
            Pixelfactor.IP.UI.Screens.NewFleetOrder.NewFleetOrderScreen.set_OrderTarget(t1, newOrderTarget);
            MEM64(t1 + 0xD8) = orderIssuedCallback;
            IL2CPP_WRITE_BARRIER((t1 + 0xD8), orderIssuedCallback);
            MEM8(t1 + 0xB2) = (stack & 1);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA2CE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA2CE8 Offset: 0x1FA2CE8
        public static void ShowNewFleetOrderScreen(ScreenNavigator screenNavigator, Unit orderedUnit, Action orderIssuedCallback, bool stack = True)
        {
            if ((*(0x3B0B111) & 1) != 0) {
                x19 = orderIssuedCallback;
                x2 = orderIssuedCallback;
                x20 = stack;
                x21 = screenNavigator;
                x22 = orderedUnit;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.Unit[]));
                x3 = stack;
                goto L_1FA2D30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit[]));
            *(0x3B0B111) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.Unit[]));
            L_1FA2D30:
            il2cpp_helper_0xB0E9F0(MEM64(x24));
            if (x0 == 0) goto L_1FA2DA4;
            if (orderedUnit == 0) {
                x23 = x0;
                goto L_1FA2D5C;
            }
            il2cpp_helper_0xB0EA84(orderedUnit);
            if (x0 == 0) goto L_1FA2DAC;
            x23 = x0;
            L_1FA2D5C:
            if (MEM32(x23 + 0x18) == 0) goto L_1FA2DA8;
            MEM64(x23 + 0x20) = orderedUnit;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), orderedUnit);
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateFromUnits(x23);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowNewFleetOrderScreen(screenNavigator, t1, orderIssuedCallback, (stack & 1)); // tail call
            return;
            L_1FA2DA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FA2DA8:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FA2DAC:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1FA2DB8 Offset: 0x1FA2DB8
        public static void ShowNewFleetOrderScreen(ScreenNavigator screenNavigator, Fleet orderedFleet, Action orderIssuedCallback, bool stack = True)
        {
            if ((*(0x3B0B112) & 1) != 0) {
                x19 = orderIssuedCallback;
                x2 = orderIssuedCallback;
                x20 = stack;
                x21 = screenNavigator;
                x22 = orderedFleet;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.Fleet[]));
                x3 = stack;
                goto L_1FA2E00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleet[]));
            *(0x3B0B112) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.Fleet[]));
            L_1FA2E00:
            il2cpp_helper_0xB0E9F0(MEM64(x24));
            if (x0 == 0) goto L_1FA2E74;
            if (orderedFleet == 0) {
                x23 = x0;
                goto L_1FA2E2C;
            }
            il2cpp_helper_0xB0EA84(orderedFleet);
            if (x0 == 0) goto L_1FA2E7C;
            x23 = x0;
            L_1FA2E2C:
            if (MEM32(x23 + 0x18) == 0) goto L_1FA2E78;
            MEM64(x23 + 0x20) = orderedFleet;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), orderedFleet);
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateFromFleets(x23);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowNewFleetOrderScreen(screenNavigator, t1, orderIssuedCallback, (stack & 1)); // tail call
            return;
            L_1FA2E74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FA2E78:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FA2E7C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1F9FBE0 Offset: 0x1F9FBE0
        public static void ShowOrdersScreen(ScreenNavigator uiController, Unit unit)
        {
            if ((*(0x3B0B113) & 1) != 0) {
                x1 = unit;
                x19 = uiController;
                x20 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F9FC34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B113) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F9FC34:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F9FC4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F9FC4C:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t1;
                goto L_1F9FC70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t1;
            L_1F9FC70:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F9FCAC;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) goto L_1F9FC9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_1F9FC9C:
            t3 = Pixelfactor.IP.UI.Screens.OrdersHelper.FindOrCreateNpcAndFleetAndPilotShip(unit);
            x21 = t3;
            L_1F9FCAC:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowOrdersScreen(uiController, x21); // tail call
            return;
        }

        // RVA: 0x1FA2E88 Offset: 0x1FA2E88
        public static void ShowOrdersScreen(ScreenNavigator uiController, Fleet fleet)
        {
            if ((*(0x3B0B114) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<OrdersScreen>));
                goto L_1FA2EDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<OrdersScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<OrdersScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<OrdersScreen>));
            *(0x3B0B114) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<OrdersScreen>));
            L_1FA2EDC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA2F58;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA2F58;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA2F58;
            }
            Pixelfactor.IP.UI.Screens.OrdersScreen.set_OrderedFleet(t1, fleet);
            MEM8(t1 + 0xE8) = 1;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA2F58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA2F5C Offset: 0x1FA2F5C
        public static void ShowFleetSettingsScreen(ScreenNavigator uiController, Fleet fleet)
        {
            if ((*(0x3B0B115) & 1) != 0) {
                x19 = uiController;
                x20 = fleet;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Fleet[]));
                goto L_1FA2F98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleet[]));
            *(0x3B0B115) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Fleet[]));
            L_1FA2F98:
            il2cpp_helper_0xB0E9F0(MEM64(x22));
            if (x0 == 0) goto L_1FA2FF4;
            if (fleet == 0) {
                x21 = x0;
                goto L_1FA2FC4;
            }
            il2cpp_helper_0xB0EA84(fleet);
            if (x0 == 0) goto L_1FA2FFC;
            x21 = x0;
            L_1FA2FC4:
            if (MEM32(x21 + 0x18) == 0) goto L_1FA2FF8;
            MEM64(x21 + 0x20) = fleet;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), fleet);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFleetSettingsScreen(uiController, x21); // tail call
            return;
            L_1FA2FF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FA2FF8:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FA2FFC:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1FA3008 Offset: 0x1FA3008
        public static void ShowFleetSettingsScreen(ScreenNavigator uiController, IEnumerable<Fleet> fleets)
        {
            if ((*(0x3B0B116) & 1) != 0) {
                x1 = fleets;
                x19 = fleets;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetSettingsScreen>));
                goto L_1FA305C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetSettingsScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetSettingsScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetSettingsScreen>));
            *(0x3B0B116) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetSettingsScreen>));
            L_1FA305C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA30D0;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA30D0;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA30D0;
            }
            MEM64(t1 + 0xE0) = fleets;
            IL2CPP_WRITE_BARRIER((t1 + 0xE0), fleets);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA30D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA30D4 Offset: 0x1FA30D4
        public static void ShowFleetOrderSettingsScreen(ScreenNavigator uiController, Fleet fleet, FleetOrder fleetOrder)
        {
            if ((*(0x3B0B117) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x2 = fleetOrder;
                x20 = fleetOrder;
                x21 = uiController;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetOrderSettingsScreen>));
                goto L_1FA312C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetOrderSettingsScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetOrderSettingsScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetOrderSettingsScreen>));
            *(0x3B0B117) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetOrderSettingsScreen>));
            L_1FA312C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1FA31B0;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA31B0;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA31B0;
            }
            MEM64(t1 + 0xF8) = fleetOrder;
            IL2CPP_WRITE_BARRIER((t1 + 0xF8), fleetOrder);
            MEM64(t1 + 0x100) = fleet;
            IL2CPP_WRITE_BARRIER((t1 + 0x100), fleet);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA31B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA31B4 Offset: 0x1FA31B4
        public static void ShowRenameSectorScreen(ScreenNavigator uiController, Sector sector, RenameUnitScreen.RenameConfirmedHandler callback)
        {
            if (sector == 0) {
                x0 = uiController;
                x1 = sector;
                x2 = callback;
                goto L_1FA31EC;
            }
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameScreen(uiController, MEM64(sector + 0xB0), MEM64(sector + 0xB0), 3, 0x1e, callback, 0, 0);
            return;
            L_1FA31EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F922EC Offset: 0x1F922EC
        public static void ShowRenameScreen(ScreenNavigator uiController, string currentName, int minCharacters, int maxCharacters, RenameUnitScreen.RenameConfirmedHandler callback, string validRegexPattern, string validRegexPatternMessage)
        {
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameScreen(uiController, currentName, currentName, minCharacters, maxCharacters, callback, validRegexPattern, validRegexPatternMessage);
            return;
        }

        // RVA: 0x1FA31F0 Offset: 0x1FA31F0
        private static void ShowRenameScreen(ScreenNavigator uiController, string currentName, string originalName, int minCharacters, int maxCharacters, RenameUnitScreen.RenameConfirmedHandler callback, string validRegexPattern, string validRegexPatternMessage)
        {
            if ((*(0x3B0B118) & 1) != 0) {
                x1 = currentName;
                x19 = validRegexPatternMessage;
                x2 = originalName;
                x20 = validRegexPattern;
                x21 = callback;
                x22 = maxCharacters;
                x23 = minCharacters;
                x24 = originalName;
                x25 = currentName;
                x26 = uiController;
                x28 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RenameUnitScreen>));
                x3 = minCharacters;
                x4 = maxCharacters;
                x5 = callback;
                x6 = validRegexPattern;
                x7 = validRegexPatternMessage;
                goto L_1FA3268;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RenameUnitScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RenameUnitScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RenameUnitScreen>));
            *(0x3B0B118) = 1;
            x28 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RenameUnitScreen>));
            L_1FA3268:
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) goto L_1FA333C;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA333C;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA333C;
            }
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.set_CurrentName(t1, currentName);
            MEM64(t1 + 0xE8) = originalName;
            IL2CPP_WRITE_BARRIER((t1 + 0xE8), originalName);
            MEM32(t1 + 0xF8) = minCharacters;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.set_MaxCharacters(t1, maxCharacters);
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.add_RenameConfirmed(t1, callback);
            MEM64(t1 + 0xB0) = validRegexPattern;
            IL2CPP_WRITE_BARRIER((t1 + 0xB0), validRegexPattern);
            MEM64(t1 + 0xB8) = validRegexPatternMessage;
            IL2CPP_WRITE_BARRIER((t1 + 0xB8), validRegexPatternMessage);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA333C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA3340 Offset: 0x1FA3340
        public static void ShowRenameScreen(ScreenNavigator uiController, Action<RenameUnitScreen> setupAction)
        {
            if ((*(0x3B0B119) & 1) != 0) {
                x1 = setupAction;
                x19 = setupAction;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RenameUnitScreen>));
                goto L_1FA3394;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RenameUnitScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RenameUnitScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RenameUnitScreen>));
            *(0x3B0B119) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RenameUnitScreen>));
            L_1FA3394:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA3420;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA3420;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA3420;
            }
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.set_CurrentName(t1, 0);
            if (setupAction == 0) {
                x20 = t1;
                goto L_1FA3408;
            }
            t2 = INDIRECT_CALL(MEM64(setupAction + 0x18))(MEM64(setupAction + 0x40), t1, MEM64(setupAction + 0x28), x3, x4, x5, x6, x7);
            x20 = t1;
            L_1FA3408:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x20); // tail call
            return;
            L_1FA3420:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA3424 Offset: 0x1FA3424
        public static void ShowRenameUnitScreen(ScreenNavigator uiController, Unit unit, RenameUnitScreen.RenameConfirmedHandler callback)
        {
            if ((*(0x3B0B11A) & 1) != 0) {
                x1 = unit;
                x19 = callback;
                x2 = callback;
                x21 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass88_0));
                x23 = unit;
                goto L_1FA34B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RenameUnitScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RenameUnitScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RenameUnitScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass88_0.<ShowRenameUnitScreen>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass88_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B11A) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass88_0));
            L_1FA34B4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA364C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass88_0.ctor(x0);
            MEM64(x0 + 0x10) = unit;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), unit);
            if (MEM64((x0 + 0x10)) == 0) {
                x0 = MEM64((x0 + 0x10));
                goto L_1FA364C;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(MEM64((x0 + 0x10)));
            if (MEM64((x0 + 0x10)) == 0) {
                x0 = t1;
                goto L_1FA364C;
            }
            if (t1 != 1) {
                x20 = x0;
                x22 = (x0 + 0x10);
                x24 = MEM64((x0 + 0x10));
                goto L_1FA3510;
            }
            if (MEM64(MEM64((x0 + 0x10)) + 0x88) == 0) {
                x0 = t1;
                goto L_1FA364C;
            }
            x20 = x0;
            x22 = (x0 + 0x10);
            x24 = MEM64((x0 + 0x10));
            x8 = (MEM64(MEM64((x0 + 0x10)) + 0x88) + 0x168);
            goto L_1FA3514;
            L_1FA3510:
            x8 = (x24 + 0xe8);
            L_1FA3514:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x23 = MEM64(x8);
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RenameUnitScreen>));
                goto L_1FA3538;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x23 = MEM64(x8);
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<RenameUnitScreen>));
            L_1FA3538:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x24, 0);
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1FA364C;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA364C;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t3 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FA364C;
            }
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.set_CurrentName(t3, t2);
            MEM64(t3 + 0xE8) = x23;
            IL2CPP_WRITE_BARRIER((t3 + 0xE8), x23);
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.add_RenameConfirmed(t3, callback);
            if (MEM64(x22) == 0) {
                x0 = MEM64(x22);
                goto L_1FA364C;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(MEM64(x22));
            MEM32(t3 + 0xF8) = (t4 == 1 ? 1 : 0);
            if (callback != 0) {
                x21 = t3;
                goto L_1FA362C;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_1FA364C;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, x20, methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass88_0.<ShowRenameUnitScreen>b__0()));
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.add_RenameConfirmed(t3, x0);
            x21 = t3;
            L_1FA362C:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x21); // tail call
            return;
            L_1FA364C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA3650 Offset: 0x1FA3650
        public static void ShowEnterValueScreen(ScreenNavigator uiController, Nullable<float> initialValue, Nullable<float> minValue, Nullable<float> maxValue, EnterValueScreen.EnterValueConfirmedHandler callback, string prompt = "Enter value", Action<EnterValueScreen> setupAction)
        {
            local_8 = initialValue;
            if ((*(0x3B0B11B) & 1) != 0) {
                x1 = initialValue;
                x19 = setupAction;
                x2 = minValue;
                x20 = callback;
                x21 = prompt;
                x22 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass89_0));
                x23 = initialValue;
                x24 = uiController;
                x25 = maxValue;
                x26 = minValue;
                x3 = maxValue;
                x4 = callback;
                x5 = prompt;
                x6 = setupAction;
                goto L_1FA3704;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<string, string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<EnterValueScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<EnterValueScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<EnterValueScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass89_0.<ShowEnterValueScreen>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass89_0));
            *(0x3B0B11B) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass89_0));
            L_1FA3704:
            local_4 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA3888;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass89_0.ctor(x0);
            MEM64(x0 + 0x10) = minValue;
            MEM64(x0 + 0x18) = maxValue;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<EnterValueScreen>));
            if (x0 == 0) goto L_1FA3888;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA3888;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if ((initialValue & 0xff) == 0) {
                x0 = t1;
                x22 = x0;
                x23 = t1;
                goto L_1FA37C4;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA3888;
            }
            t2 = System.Nullable<float>.get_Value((sp + 8));
            local_4 = t2;
            t3 = System.Single.ToString((sp + 4));
            if (MEM64(t1 + 0xA8) == 0) {
                x0 = t3;
                goto L_1FA3888;
            }
            TMPro.TMP_InputField.set_text(MEM64(t1 + 0xA8), t3);
            x22 = x0;
            x23 = t1;
            goto L_1FA37C8;
            L_1FA37C4:
            if (x23 == 0) goto L_1FA3888;
            L_1FA37C8:
            if (MEM64(x23 + 0xC8) == 0) {
                x0 = MEM64(x23 + 0xC8);
                goto L_1FA3888;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(x23 + 0xC8)) + 0x558))(MEM64(x23 + 0xC8), prompt, MEM64(MEM64(MEM64(x23 + 0xC8)) + 0x560), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen.add_EnterValueConfirmed(x23, callback);
            if (MEM64(x23 + 0xA8) == 0) {
                x0 = MEM64(x23 + 0xA8);
                goto L_1FA3888;
            }
            TMPro.TMP_InputField.set_contentType(MEM64(x23 + 0xA8), 3);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<string, string>));
            if (x0 == 0) goto L_1FA3888;
            System.Func<object, object>.ctor(x0, x22, methodof(Pixelfactor.IP.UI.ScreenNavigatorExtensions.<>c__DisplayClass89_0.<ShowEnterValueScreen>b__0()));
            MEM64(x23 + 0xD8) = x0;
            IL2CPP_WRITE_BARRIER((x23 + 0xD8), x0);
            if (setupAction == 0) goto L_1FA3860;
            t5 = INDIRECT_CALL(MEM64(setupAction + 0x18))(MEM64(setupAction + 0x40), x23, MEM64(setupAction + 0x28), x3, x4, x5, x6, x7);
            L_1FA3860:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x23);
            return;
            L_1FA3888:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA388C Offset: 0x1FA388C
        public static void ShowLegacyEnterNumberScreen(ScreenNavigator uiController, Nullable<int> initialValue, EnterNumberScreen.EnterNumberConfirmedHandler callback, string prompt = "Enter value", Action<EnterNumberScreen> setupAction)
        {
            local_8 = initialValue;
            if ((*(0x3B0B11C) & 1) != 0) {
                x1 = initialValue;
                x19 = setupAction;
                x2 = callback;
                x20 = callback;
                x21 = prompt;
                x22 = initialValue;
                x23 = uiController;
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<EnterNumberScreen>));
                x3 = prompt;
                x4 = setupAction;
                goto L_1FA3910;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<EnterNumberScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<EnterNumberScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<EnterNumberScreen>));
            *(0x3B0B11C) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<EnterNumberScreen>));
            L_1FA3910:
            local_4 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1FA3A18;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA3A18;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if ((initialValue & 0xff) == 0) {
                x0 = t1;
                x22 = t1;
                goto L_1FA39AC;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA3A18;
            }
            t2 = System.Nullable<int>.get_Value((sp + 8));
            local_4 = t2;
            t3 = System.Int32.ToString((sp + 4));
            if (MEM64(t1 + 0xA8) == 0) {
                x0 = t3;
                goto L_1FA3A18;
            }
            UnityEngine.UI.InputField.set_text(MEM64(t1 + 0xA8), t3);
            x22 = t1;
            goto L_1FA39B0;
            L_1FA39AC:
            if (x22 == 0) goto L_1FA3A18;
            L_1FA39B0:
            if (MEM64(x22 + 0xD0) == 0) {
                x0 = MEM64(x22 + 0xD0);
                goto L_1FA3A18;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(x22 + 0xD0)) + 0x5E8))(MEM64(x22 + 0xD0), prompt, MEM64(MEM64(MEM64(x22 + 0xD0)) + 0x5F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.add_EnterNumberConfirmed(x22, callback);
            if (setupAction == 0) goto L_1FA39F4;
            t5 = INDIRECT_CALL(MEM64(setupAction + 0x18))(MEM64(setupAction + 0x40), x22, MEM64(setupAction + 0x28), x3, x4, x5, x6, x7);
            L_1FA39F4:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x22);
            return;
            L_1FA3A18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA3A1C Offset: 0x1FA3A1C
        public static void ShowEnterSliderScreen(ScreenNavigator uiController, Action<EnterSliderIngameScreen> setupAction)
        {
            if ((*(0x3B0B11D) & 1) != 0) {
                x1 = setupAction;
                x19 = setupAction;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<EnterSliderIngameScreen>));
                goto L_1FA3A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<EnterSliderIngameScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<EnterSliderIngameScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<EnterSliderIngameScreen>));
            *(0x3B0B11D) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<EnterSliderIngameScreen>));
            L_1FA3A70:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA3AF0;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA3AF0;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (setupAction == 0) {
                x0 = t1;
                x20 = t1;
                goto L_1FA3AD4;
            }
            t2 = INDIRECT_CALL(MEM64(setupAction + 0x18))(MEM64(setupAction + 0x40), t1, MEM64(setupAction + 0x28), x3, x4, x5, x6, x7);
            x0 = t2;
            x20 = t1;
            L_1FA3AD4:
            if (x20 == 0) goto L_1FA3AF0;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x20); // tail call
            return;
            L_1FA3AF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA3AF4 Offset: 0x1FA3AF4
        public static void ShowComponentInfoScreen(ScreenNavigator uiController, ComponentClass component)
        {
            if ((*(0x3B0B11E) & 1) != 0) {
                x1 = component;
                x19 = component;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ComponentInfoUI>));
                goto L_1FA3B48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ComponentInfoUI>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ComponentInfoUI>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ComponentInfoUI>));
            *(0x3B0B11E) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ComponentInfoUI>));
            L_1FA3B48:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA3BBC;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA3BBC;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA3BBC;
            }
            MEM64(t1 + 0xC0) = component;
            IL2CPP_WRITE_BARRIER((t1 + 0xC0), component);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA3BBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA1AC8 Offset: 0x1FA1AC8
        public static void ShowCargoInfoScreen(ScreenNavigator uiController, CargoClass cargoClass)
        {
            if ((*(0x3B0B11F) & 1) != 0) {
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoInfoScreen>));
                goto L_1FA1B1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoInfoScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoInfoScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoInfoScreen>));
            *(0x3B0B11F) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoInfoScreen>));
            L_1FA1B1C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FA1B90;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA1B90;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA1B90;
            }
            MEM64(t1 + 0xC8) = cargoClass;
            IL2CPP_WRITE_BARRIER((t1 + 0xC8), cargoClass);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA1B90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F88DAC Offset: 0x1F88DAC
        public static void ShowCargoPricesScreen(ScreenNavigator uiController, CargoClass cargoClass)
        {
            if ((*(0x3B0B120) & 1) != 0) {
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoPricesScreen>));
                goto L_1F88E00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoPricesScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoPricesScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoPricesScreen>));
            *(0x3B0B120) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<CargoPricesScreen>));
            L_1F88E00:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F88E74;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F88E74;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F88E74;
            }
            MEM64(t1 + 0xF8) = cargoClass;
            IL2CPP_WRITE_BARRIER((t1 + 0xF8), cargoClass);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1F88E74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA3BC0 Offset: 0x1FA3BC0
        public static void ToggleFleetsScreen(ScreenNavigator screenNavigator)
        {
            if ((*(0x3B0B121) & 1) != 0) {
                x0 = screenNavigator;
                x19 = screenNavigator;
                goto L_1FA3BF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen));
            IL2CPP_RUNTIME_CLASS_INIT("There are no fleets to display" /* string literal */);
            *(0x3B0B121) = 1;
            L_1FA3BF8:
            if (screenNavigator == 0) goto L_1FA3CDC;
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(screenNavigator);
            if (t1 == 0) goto L_1FA3C40;
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen) + 0x12C)) goto L_1FA3C40;
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen)) goto L_1FA3CCC;
            L_1FA3C40:
            t2 = Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.PlayerHasAnyVisibleFleets(1);
            if ((t2 & 1) == 0) goto L_1FA3C64;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFleetsScreen(screenNavigator, 0); // tail call
            return;
            L_1FA3C64:
            if (*(0x3B067FC) != 0) goto L_1FA3C84;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1FA3C84:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1FA3CDC;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "There are no fleets to display" /* string literal */, 1, 0, 5, 0, 0x202); // tail call
            return;
            L_1FA3CCC:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8))); // tail call
            return;
            L_1FA3CDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F87DD4 Offset: 0x1F87DD4
        public static void ShowFleetsScreen(ScreenNavigator uiController, Action<FleetsScreen> setupAction)
        {
            if ((*(0x3B0B122) & 1) != 0) {
                x1 = setupAction;
                x19 = setupAction;
                x20 = uiController;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetsScreen>));
                goto L_1F87E28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetsScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetsScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetsScreen>));
            *(0x3B0B122) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<FleetsScreen>));
            L_1F87E28:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F87EB0;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1F87EB0;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F87EB0;
            }
            Pixelfactor.IP.UI.Screens.Fleets.FleetsScreen.ResetFiltersWhenShown(t1);
            if (setupAction == 0) {
                x20 = t1;
                goto L_1F87E98;
            }
            t2 = INDIRECT_CALL(MEM64(setupAction + 0x18))(MEM64(setupAction + 0x40), t1, MEM64(setupAction + 0x28), x3, x4, x5, x6, x7);
            x20 = t1;
            L_1F87E98:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x20); // tail call
            return;
            L_1F87EB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA3CE0 Offset: 0x1FA3CE0
        public static void ShowPassengerInfoScreen(ScreenNavigator uiController, Unit unit, Unit dockUnit)
        {
            if ((*(0x3B0B123) & 1) != 0) {
                x1 = unit;
                x19 = dockUnit;
                x2 = dockUnit;
                x20 = unit;
                x21 = uiController;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PassengersScreen>));
                goto L_1FA3D38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PassengersScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PassengersScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PassengersScreen>));
            *(0x3B0B123) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<PassengersScreen>));
            L_1FA3D38:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1FA3DBC;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA3DBC;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA3DBC;
            }
            Pixelfactor.IP.UI.PassengersScreen.set_CurrentUnit(t1, unit);
            Pixelfactor.IP.UI.PassengersScreen.set_DockUnit(t1, dockUnit);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA3DBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA3DC0 Offset: 0x1FA3DC0
        public static void ShowEndGameScreen(ScreenNavigator uiController)
        {
            if ((*(0x3B0B124) & 1) != 0) {
                x19 = uiController;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<EndGameUI>));
                goto L_1FA3E0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<EndGameUI>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<EndGameUI>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<EndGameUI>));
            *(0x3B0B124) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<EndGameUI>));
            L_1FA3E0C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FA3E68;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA3E68;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToRootScene(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA3E68;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA3E68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8AF74 Offset: 0x1F8AF74
        public static void ShowScenariosScreen(ScreenNavigator uiController)
        {
            if ((*(0x3B0B125) & 1) != 0) {
                x19 = uiController;
                x21 = &slot("Scenarios" /* string literal */);
                goto L_1F8AFA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Scenarios" /* string literal */);
            *(0x3B0B125) = 1;
            x21 = &slot("Scenarios" /* string literal */);
            L_1F8AFA8:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowScenariosScreen(uiController, 4, 0, 1, MEM64(x21)); // tail call
            return;
        }

        // RVA: 0x1F8A2AC Offset: 0x1F8A2AC
        public static void ShowTutorialsScreen(ScreenNavigator uiController)
        {
            if ((*(0x3B0B126) & 1) != 0) {
                x19 = uiController;
                x21 = &slot("Tutorials" /* string literal */);
                goto L_1F8A2E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Tutorials" /* string literal */);
            *(0x3B0B126) = 1;
            x21 = &slot("Tutorials" /* string literal */);
            L_1F8A2E0:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowScenariosScreen(uiController, 2, 1, 0, MEM64(x21)); // tail call
            return;
        }

        // RVA: 0x1FA3E6C Offset: 0x1FA3E6C
        public static void ShowScenariosScreen(ScreenNavigator uiController, GameController.EngineLaunchSource launchSource, bool showTutorials, bool showMissions, string title = "Scenarios")
        {
            if ((*(0x3B0B127) & 1) != 0) {
                x1 = launchSource;
                x19 = title;
                x2 = showTutorials;
                x20 = launchSource;
                x21 = showMissions;
                x22 = showTutorials;
                x23 = uiController;
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ScenariosUI>));
                x3 = showMissions;
                x4 = title;
                goto L_1FA3EDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ScenariosUI>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ScenariosUI>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ScenariosUI>));
            *(0x3B0B127) = 1;
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<ScenariosUI>));
            L_1FA3EDC:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1FA3FB0;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA3FB0;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA3FB0;
            }
            if (MEM64(t1 + 0xE8) == 0) {
                x0 = t1;
                goto L_1FA3FB0;
            }
            MEM8(MEM64(t1 + 0xE8) + 0x100) = (showTutorials & 1);
            MEM8(MEM64(t1 + 0xE8) + 0x101) = (showMissions & 1);
            MEM32(t1 + 0xC4) = launchSource;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0xA8);
                x23 = t1;
                goto L_1FA3F64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t1 + 0xA8);
            x23 = t1;
            L_1FA3F64:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FA3F94;
            if (MEM64(x23 + 0xA8) == 0) {
                x0 = MEM64(x23 + 0xA8);
                goto L_1FA3FB0;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(x23 + 0xA8)) + 0x5E8))(MEM64(x23 + 0xA8), title, MEM64(MEM64(MEM64(x23 + 0xA8)) + 0x5F0), x3, x4, x5, x6, x7);
            L_1FA3F94:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(x23); // tail call
            return;
            L_1FA3FB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA3FB4 Offset: 0x1FA3FB4
        public static void ShowUniverseGameTypeScreen(ScreenNavigator uiController, ScenarioInfo scenarioInfo, WorldSeedSettings seedSettings)
        {
            if ((*(0x3B0B128) & 1) != 0) {
                x1 = scenarioInfo;
                x19 = seedSettings;
                x2 = seedSettings;
                x20 = scenarioInfo;
                x21 = uiController;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UniverseGameTypeScreen>));
                goto L_1FA400C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UniverseGameTypeScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UniverseGameTypeScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UniverseGameTypeScreen>));
            *(0x3B0B128) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UniverseGameTypeScreen>));
            L_1FA400C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1FA409C;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA409C;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA409C;
            }
            if (MEM64(t1 + 0xC8) == 0) {
                x0 = MEM64(t1 + 0xC8);
                goto L_1FA409C;
            }
            MEM64(MEM64(t1 + 0xC8) + 0x18) = scenarioInfo;
            IL2CPP_WRITE_BARRIER((MEM64(t1 + 0xC8) + 0x18), scenarioInfo);
            if (MEM64(t1 + 0xC8) == 0) {
                x0 = MEM64(t1 + 0xC8);
                goto L_1FA409C;
            }
            MEM64(MEM64(t1 + 0xC8) + 0x28) = seedSettings;
            IL2CPP_WRITE_BARRIER((MEM64(t1 + 0xC8) + 0x28), seedSettings);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA409C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA40A0 Offset: 0x1FA40A0
        public static void ShowUniverseBlueprintScreen(ScreenNavigator uiController, WorldBlueprint worldBlueprint, WorldGeneratorSettings worldGeneratorSettings, CreateBlueprintSectorsSeederSettings createBlueprintSectorsSeederSettings, Func<WorldBlueprint> regenerateCallback)
        {
            if ((*(0x3B0B129) & 1) != 0) {
                x1 = worldBlueprint;
                x19 = regenerateCallback;
                x2 = worldGeneratorSettings;
                x20 = createBlueprintSectorsSeederSettings;
                x21 = worldGeneratorSettings;
                x22 = worldBlueprint;
                x23 = uiController;
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UniverseBlueprintMapScreen>));
                x3 = createBlueprintSectorsSeederSettings;
                x4 = regenerateCallback;
                goto L_1FA4104;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UniverseBlueprintMapScreen>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UniverseBlueprintMapScreen>.get_ResultConcrete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UniverseBlueprintMapScreen>));
            *(0x3B0B129) = 1;
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<UniverseBlueprintMapScreen>));
            L_1FA4104:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1FA41AC;
            Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.ctor(x0);
            if (uiController == 0) goto L_1FA41AC;
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(uiController, x0);
            t1 = Pixelfactor.IP.UI.Screens.ScreenNavigationRequest<object>.get_ResultConcrete(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA41AC;
            }
            MEM64(t1 + 0xC0) = worldBlueprint;
            IL2CPP_WRITE_BARRIER((t1 + 0xC0), worldBlueprint);
            MEM64(t1 + 0xB8) = worldGeneratorSettings;
            IL2CPP_WRITE_BARRIER((t1 + 0xB8), worldGeneratorSettings);
            MEM64(t1 + 0xB0) = createBlueprintSectorsSeederSettings;
            IL2CPP_WRITE_BARRIER((t1 + 0xB0), createBlueprintSectorsSeederSettings);
            MEM64(t1 + 0xD0) = regenerateCallback;
            IL2CPP_WRITE_BARRIER((t1 + 0xD0), regenerateCallback);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(t1); // tail call
            return;
            L_1FA41AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
