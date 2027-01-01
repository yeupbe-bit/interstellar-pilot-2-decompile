// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.BuildMode
// TypeDefIndex: 862
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.BuildMode
{
    public class BuildModeScreen : EngineScreen
    {
        // ---- Fields ----
        public Toggle ShowCustomVariantsToggle; // 0xB8
        public Button CreateNewVariantButton; // 0xC0
        public Button ManageVariantsButton; // 0xC8
        public BuildModeList BuildModeList; // 0xD0
        private BuildModeScreen.BuildModeItemSelectedHandler BuildModeItemSelected; // 0xD8

        // ---- Methods ----

        // RVA: 0x1EA6DA0 Offset: 0x1EA6DA0
        public void add_BuildModeItemSelected(BuildModeScreen.BuildModeItemSelectedHandler value)
        {
            if ((*(0x3B0A708) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EA6DD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.BuildModeItemSelectedHandler));
            *(0x3B0A708) = 1;
            L_1EA6DD4:
            x20 = (this + 0xD8);
            x21 = this.BuildModeItemSelected;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.BuildModeItemSelectedHandler));
            L_1EA6DE0:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EA6E08;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EA6E34;
            }
            x8 = t1;
            L_1EA6E08:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EA6DE0;
            }
            return;
            L_1EA6E34:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EA6E3C Offset: 0x1EA6E3C
        public void remove_BuildModeItemSelected(BuildModeScreen.BuildModeItemSelectedHandler value)
        {
            if ((*(0x3B0A709) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EA6E70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.BuildModeItemSelectedHandler));
            *(0x3B0A709) = 1;
            L_1EA6E70:
            x20 = (this + 0xD8);
            x21 = this.BuildModeItemSelected;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.BuildModeItemSelectedHandler));
            L_1EA6E7C:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EA6EA4;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EA6ED0;
            }
            x8 = t1;
            L_1EA6EA4:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EA6E7C;
            }
            return;
            L_1EA6ED0:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EA6ED8 Offset: 0x1EA6ED8
        protected override void awake()
        {
            if ((*(0x3B0A70A) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.ItemClickedHandler<BuildModeItemWrapper>));
                goto L_1EA6F70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.BuildModeList_ItemClicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.CreateNewVariantButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.ManageVariantsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<awake>b__8_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.ItemClickedHandler<BuildModeItemWrapper>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<BuildModeItemWrapper>.add_ItemClicked()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0A70A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.ItemClickedHandler<BuildModeItemWrapper>));
            L_1EA6F70:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EA70C0;
            Pixelfactor.IP.UI.ScrollList.ItemClickedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.BuildModeList_ItemClicked()));
            if (this.BuildModeList == 0) goto L_1EA70C0;
            Pixelfactor.IP.UI.ScrollList<object>.add_ItemClicked(this.BuildModeList, x0);
            if (this.CreateNewVariantButton == 0) goto L_1EA70C0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EA70C0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.CreateNewVariantButtonClick()));
            if (MEM64(this.CreateNewVariantButton + 0xF8) == 0) goto L_1EA70C0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CreateNewVariantButton + 0xF8), x0);
            if (this.ManageVariantsButton == 0) goto L_1EA70C0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EA70C0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.ManageVariantsButtonClick()));
            if (MEM64(this.ManageVariantsButton + 0xF8) == 0) goto L_1EA70C0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ManageVariantsButton + 0xF8), x0);
            if (this.ShowCustomVariantsToggle == 0) goto L_1EA70C0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1EA70C0;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<awake>b__8_0()));
            if (MEM64(this.ShowCustomVariantsToggle + 0x110) == 0) goto L_1EA70C0;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowCustomVariantsToggle + 0x110), x0); // tail call
            return;
            L_1EA70C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA70C4 Offset: 0x1EA70C4
        private void CreateNewVariantButtonClick()
        {
        }

        // RVA: 0x1EA70C8 Offset: 0x1EA70C8
        private void CreateNewVariant()
        {
            if ((*(0x3B0A70B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EA7158;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<BuildModeItemWrapper, UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<BuildModeItemWrapper>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<BuildModeItemWrapper, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<BuildModeItemWrapper, UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<BuildModeItemWrapper>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c.<CreateNewVariant>b__10_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c.<CreateNewVariant>b__10_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c));
            *(0x3B0A70B) = 1;
            L_1EA7158:
            if (*(0x3B067FC) != 0) goto L_1EA7178;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EA7178:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EA730C;
            if (this.BuildModeList == 0) goto L_1EA730C;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c);
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x20 = MEM64(this.BuildModeList + 0x40);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c));
                goto L_1EA71BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c);
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x20 = MEM64(this.BuildModeList + 0x40);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c));
            L_1EA71BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EA7224;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<BuildModeItemWrapper, bool>));
                goto L_1EA71E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<BuildModeItemWrapper, bool>));
            L_1EA71E0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EA730C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c.<CreateNewVariant>b__10_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1EA7224:
            t1 = System.Linq.Enumerable.Where<object>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                x8 = MEM64(x23);
                goto L_1EA7258;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            x8 = MEM64(x23);
            L_1EA7258:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1EA72C4;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<BuildModeItemWrapper, UnitClass>));
                goto L_1EA7280;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<BuildModeItemWrapper, UnitClass>));
            x8 = MEM64(x23);
            L_1EA7280:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EA730C;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c.<CreateNewVariant>b__10_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_1EA72C4:
            t2 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            t3 = System.Linq.Enumerable.ToList<object>(t2);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCreateCustomUnitVariantWizard(x19, t3, 1); // tail call
            return;
            L_1EA730C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA7310 Offset: 0x1EA7310
        private void BuildModeList_ItemClicked(ScrollList<BuildModeItemWrapper> sender, ScrollListItem<BuildModeItemWrapper> item)
        {
            if ((*(0x3B0A70C) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = item;
                x20 = item;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EA734C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A70C) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EA734C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EA735C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EA735C:
            t1 = UnityEngine.Object.op_Inequality(item, 0);
            if ((t1 & 1) == 0) goto L_1EA73A0;
            if (this.BuildModeItemSelected == 0) goto L_1EA73A0;
            if (item == 0) {
                x0 = t1;
                goto L_1EA73B0;
            }
            goto MEM64(this.BuildModeItemSelected + 0x18); // indirect jump / switch
            L_1EA73A0:
            return;
            L_1EA73B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA73B4 Offset: 0x1EA73B4
        private void ManageVariantsButtonClick()
        {
            if ((*(0x3B0A70D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_1EA741C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<ManageVariantsButtonClick>b__12_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<CustomUnitVariant>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT("You have not created any variants. Create one now?" /* string literal */);
            *(0x3B0A70D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_1EA741C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = &slot(methodof(System.Linq.Enumerable.Any<CustomUnitVariant>()));
                goto L_1EA7434;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = &slot(methodof(System.Linq.Enumerable.Any<CustomUnitVariant>()));
            L_1EA7434:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.LoadCustomVariantStations(1);
            t2 = System.Linq.Enumerable.Any<object>(t1);
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                x21 = t2;
                goto L_1EA746C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = t2;
            L_1EA746C:
            if ((x21 & 1) == 0) {
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1EA74A4;
            }
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EA7510;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowManageCustomUnitVariantsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 1); // tail call
            return;
            L_1EA74A4:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            if (x0 == 0) goto L_1EA7510;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<ManageVariantsButtonClick>b__12_0()));
            if (x20 == 0) goto L_1EA7510;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(x20, "You have not created any variants. Create one now?" /* string literal */, 2, x0, 4, 0, 0x202); // tail call
            return;
            L_1EA7510:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA7514 Offset: 0x1EA7514
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1));
            if ((navigatedForward & 1) == 0) {
                x19 = this;
                goto L_1EA7540;
            }
            return;
            L_1EA7540:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1EA7554 Offset: 0x1EA7554
        protected override void refresh()
        {
            if ((*(0x3B0A70E) & 1) != 0) {
                x19 = this;
                goto L_1EA7580;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A70E) = 1;
            L_1EA7580:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.ShowCustomVariantsToggle == 0) goto L_1EA7624;
            t1 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.GetBuildableItems(x0, MEM8(this.ShowCustomVariantsToggle + 0x118));
            if (this.BuildModeList == 0) {
                x0 = t1;
                goto L_1EA7624;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.BuildModeList) + 0x1E8))(this.BuildModeList, t1, MEM64(MEM64(this.BuildModeList) + 0x1F0), x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA75D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA75D0:
            if (*(0x3B067FB) != 0) goto L_1EA75F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EA75F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EA7604;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EA7604:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA7624;
            }
            Pixelfactor.IP.Engine.EngineASX.TrySetCameraSpectatorEnabled(MEM64(MEM64(x0 + 0xB8) + 0x10), 0); // tail call
            return;
            L_1EA7624:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA7628 Offset: 0x1EA7628
        private IEnumerable<BuildModeItemWrapper> GetBuildableItems(bool showCustomVariants)
        {
            if ((*(0x3B0A70F) & 1) != 0) {
                x1 = showCustomVariants;
                x19 = showCustomVariants;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA773C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<BuildModeItemWrapper, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<CustomUnitVariant, BuildModeItemWrapper>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<UnitClass, BuildModeItemWrapper>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<BuildModeItemWrapper, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<BuildModeItemWrapper>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CustomUnitVariant, BuildModeItemWrapper>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, BuildModeItemWrapper>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<BuildModeItemWrapper, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BuildModeItemWrapper>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c.<GetBuildableItems>b__15_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c.<GetBuildableItems>b__15_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c.<GetBuildableItems>b__15_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c.<GetBuildableItems>b__15_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c.<GetBuildableItems>b__15_4()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c));
            *(0x3B0A70F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA773C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EA774C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EA774C:
            if (*(0x3B067FB) != 0) goto L_1EA776C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EA776C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EA7780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EA7780:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EA7B08;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c);
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x618);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c));
                goto L_1EA77AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c);
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x618);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c));
            L_1EA77AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_1EA7814;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<UnitClass, bool>));
                goto L_1EA77D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<UnitClass, bool>));
            L_1EA77D0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EA7B08;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c.<GetBuildableItems>b__15_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_1EA7814:
            t1 = System.Linq.Enumerable.Where<object>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                x8 = MEM64(x23);
                goto L_1EA7848;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            x8 = MEM64(x23);
            L_1EA7848:
            if (MEM64(MEM64(x8 + 0xB8) + 0x20) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x20);
                goto L_1EA78B4;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<UnitClass, BuildModeItemWrapper>));
                goto L_1EA7870;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<UnitClass, BuildModeItemWrapper>));
            x8 = MEM64(x23);
            L_1EA7870:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EA7B08;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c.<GetBuildableItems>b__15_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x20), x0);
            x21 = x0;
            L_1EA78B4:
            t2 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            t3 = System.Linq.Enumerable.ToList<object>(t2);
            if ((showCustomVariants & 1) == 0) {
                x20 = t3;
                x24 = &slot(methodof(System.Linq.Enumerable.ToList<BuildModeItemWrapper>()));
                goto L_1EA79C4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO) + 0xE0) != 0) {
                x20 = t3;
                x24 = &slot(methodof(System.Linq.Enumerable.ToList<BuildModeItemWrapper>()));
                goto L_1EA78FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            x20 = t3;
            x24 = &slot(methodof(System.Linq.Enumerable.ToList<BuildModeItemWrapper>()));
            L_1EA78FC:
            t4 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.LoadCustomVariantStations(1);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t4;
                x8 = MEM64(x23);
                goto L_1EA7924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t4;
            x8 = MEM64(x23);
            L_1EA7924:
            if (MEM64(MEM64(x8 + 0xB8) + 0x28) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x28);
                goto L_1EA7990;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<CustomUnitVariant, BuildModeItemWrapper>));
                goto L_1EA794C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<CustomUnitVariant, BuildModeItemWrapper>));
            x8 = MEM64(x23);
            L_1EA794C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EA7B08;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c.<GetBuildableItems>b__15_2()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x28), x0);
            x21 = x0;
            L_1EA7990:
            t5 = System.Linq.Enumerable.Select<object, object>(x19, x21);
            if (x20 == 0) {
                x0 = t5;
                goto L_1EA7B08;
            }
            System.Collections.Generic.List<object>.AddRange(x20, t5);
            L_1EA79C4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EA79D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EA79D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x30) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x30);
                x22 = &slot(typeof(System.Func<BuildModeItemWrapper, int>));
                goto L_1EA7A40;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<BuildModeItemWrapper, int>));
                goto L_1EA79FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x22 = &slot(typeof(System.Func<BuildModeItemWrapper, int>));
            L_1EA79FC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EA7B08;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c.<GetBuildableItems>b__15_3()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x30), x0);
            x19 = x0;
            L_1EA7A40:
            t6 = System.Linq.Enumerable.OrderBy<object, int>(x20, x19);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t6;
                x8 = MEM64(x23);
                goto L_1EA7A74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t6;
            x8 = MEM64(x23);
            L_1EA7A74:
            if (MEM64(MEM64(x8 + 0xB8) + 0x38) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x38);
                goto L_1EA7AD8;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_1EA7A94;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x23);
            L_1EA7A94:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EA7B08;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.<>c.<GetBuildableItems>b__15_4()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x38) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x38), x0);
            x20 = x0;
            L_1EA7AD8:
            System.Linq.Enumerable.ThenBy<object, int>(x19, x20);
            return System.Linq.Enumerable.ToList<object>(x0); // tail call
            L_1EA7B08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA7B0C Offset: 0x1EA7B0C
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }

        // RVA: 0x1EA7B14 Offset: 0x1EA7B14
        private void <awake>b__8_0(bool value)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1EA7B1C Offset: 0x1EA7B1C
        private void <ManageVariantsButtonClick>b__12_0(MessageBoxScreen sender, MessageBoxResult result)
        {
            if (result != 1) goto L_1EA7B28;
            Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.CreateNewVariant(this); // tail call
            return;
            L_1EA7B28:
            return;
        }
    }
}
