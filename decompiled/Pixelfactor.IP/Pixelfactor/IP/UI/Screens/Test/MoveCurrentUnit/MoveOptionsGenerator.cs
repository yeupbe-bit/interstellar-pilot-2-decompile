// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit
// TypeDefIndex: 489
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit
{
    public class MoveOptionsGenerator : MonoBehaviour
    {
        // ---- Fields ----
        public CanvasGroup MoveOptionsCanvasGroup; // 0x18
        public Button ButtonPrefab; // 0x20
        public Transform TargetTransform; // 0x28
        public Button MoveToButton; // 0x30
        public TargetUnitOptions TargetUnitOptions; // 0x38
        private ScreenBase godModeScreen; // 0x40
        public TextMeshProUGUI CurrentLocationLabel; // 0x48

        // ---- Methods ----

        // RVA: 0x21AB204 Offset: 0x21AB204
        private void Awake()
        {
            if ((*(0x3B0C2DC) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponentInParent<GodModeScreen>()));
                goto L_21AB268;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInParent<GodModeScreen>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.MoveToButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<Awake>b__7_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.OptionChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C2DC) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponentInParent<GodModeScreen>()));
            L_21AB268:
            t1 = UnityEngine.Component.GetComponentInParent<object>(this);
            this.godModeScreen = t1;
            IL2CPP_WRITE_BARRIER((this + 0x40), t1);
            if (MEM64((this + 0x40) - 0x10) == 0) goto L_21AB35C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21AB35C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.MoveToButtonClick()));
            if (MEM64(MEM64((this + 0x40) - 0x10) + 0xF8) == 0) goto L_21AB35C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x40) - 0x10) + 0xF8), x0);
            if (this.TargetUnitOptions == 0) {
                x0 = this.TargetUnitOptions;
                goto L_21AB35C;
            }
            t2 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.get_TargetUnitType(this.TargetUnitOptions);
            if (this.MoveOptionsCanvasGroup == 0) {
                x0 = t2;
                goto L_21AB35C;
            }
            UnityEngine.CanvasGroup.set_interactable(this.MoveOptionsCanvasGroup, (t2 == 1 ? 1 : 0));
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.OptionChangedHandler));
            if (x0 == 0) goto L_21AB35C;
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.OptionChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<Awake>b__7_0()));
            if (this.TargetUnitOptions == 0) goto L_21AB35C;
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.add_OptionChanged(this.TargetUnitOptions, x0);
            if (this.TargetUnitOptions == 0) {
                x0 = this.TargetUnitOptions;
                goto L_21AB35C;
            }
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.Refresh(this.TargetUnitOptions);
            Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.RefreshCurrentLocationLabel(this); // tail call
            return;
            L_21AB35C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AB4AC Offset: 0x21AB4AC
        private void Update()
        {
            if ((*(0x3B0C2DD) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21AB4D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C2DD) = 1;
            L_21AB4D8:
            if (this.TargetUnitOptions == 0) goto L_21AB544;
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.get_TargetUnitType(this.TargetUnitOptions);
            t2 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.GetTargetUnit(this.TargetUnitOptions, t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.MoveToButton;
                x20 = t2;
                goto L_21AB518;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.MoveToButton;
            x20 = t2;
            L_21AB518:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if (x19 == 0) {
                x0 = t3;
                goto L_21AB544;
            }
            UnityEngine.UI.Selectable.set_interactable(x19, (t3 & 1)); // tail call
            return;
            L_21AB544:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AB360 Offset: 0x21AB360
        private void RefreshCurrentLocationLabel()
        {
            if ((*(0x3B0C2DE) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21AB3B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.PlayerPropertyListItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0C2DE) = 1;
            L_21AB3B4:
            if (this.TargetUnitOptions == 0) goto L_21AB4A8;
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.get_TargetUnitType(this.TargetUnitOptions);
            t2 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.GetTargetUnit(this.TargetUnitOptions, t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_21AB3F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_21AB3F0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21AB478;
            il2cpp_helper_0xB0EBB0(typeof(System.Text.StringBuilder));
            if (x0 == 0) goto L_21AB4A8;
            System.Text.StringBuilder.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.UI.PlayerPropertyListItem) + 0xE0) != 0) {
                x21 = x0;
                goto L_21AB43C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.PlayerPropertyListItem));
            x21 = x0;
            L_21AB43C:
            Pixelfactor.IP.UI.PlayerPropertyListItem.GetSectorAndLocationTextOrDockNameNonAlloc(x20, x21);
            t4 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x168))(x21, MEM64(MEM64(x21) + 0x170), x2, x3, x4, x5, x6, x7);
            if (this.CurrentLocationLabel == 0) {
                x0 = t4;
                goto L_21AB4A8;
            }
            x8 = MEM64(this.CurrentLocationLabel);
            goto L_21AB494;
            L_21AB478:
            if (MEM64(x19 + 0x48) == 0) {
                x0 = MEM64(x19 + 0x48);
                goto L_21AB4A8;
            }
            x8 = MEM64(MEM64(x19 + 0x48));
            L_21AB494:
            goto MEM64(MEM64(MEM64(x19 + 0x48)) + 0x558); // indirect jump / switch
            L_21AB4A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AB548 Offset: 0x21AB548
        private void MoveToButtonClick()
        {
            if ((*(0x3B0C2DF) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21AB580;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<MoveToButtonClick>b__10_0()));
            *(0x3B0C2DF) = 1;
            L_21AB580:
            if (*(0x3B067FC) != 0) goto L_21AB5A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21AB5A0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21AB608;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_21AB608;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<MoveToButtonClick>b__10_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0, 0); // tail call
            return;
            L_21AB608:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AB60C Offset: 0x21AB60C
        private void SectorPicked(UniverseMapScreen sender, Sector selectedSector)
        {
            if ((*(0x3B0C2E0) & 1) != 0) {
                x1 = sender;
                x19 = selectedSector;
                x2 = selectedSector;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21AB648;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C2E0) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21AB648:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21AB658;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21AB658:
            t1 = UnityEngine.Object.op_Inequality(selectedSector, 0);
            if ((t1 & 1) == 0) goto L_21AB684;
            Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.ShowSectorMap(this, selectedSector); // tail call
            return;
            L_21AB684:
            return;
        }

        // RVA: 0x21AB694 Offset: 0x21AB694
        private void ShowSectorMap(Sector selectedSector)
        {
            if ((*(0x3B0C2E1) & 1) != 0) {
                x0 = this;
                x1 = selectedSector;
                x19 = selectedSector;
                x20 = this;
                goto L_21AB6D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<ShowSectorMap>b__12_0()));
            *(0x3B0C2E1) = 1;
            L_21AB6D4:
            if (*(0x3B067FC) != 0) goto L_21AB6F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21AB6F4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21AB760;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapScreen>));
            if (x0 == 0) goto L_21AB760;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<ShowSectorMap>b__12_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), selectedSector, x0); // tail call
            return;
            L_21AB760:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AB764 Offset: 0x21AB764
        private void SectorMapItemPicked(SectorMapForm sender, SectorMapSelectionItem selected)
        {
            if ((*(0x3B0C2E2) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                x2 = selected;
                x21 = selected;
                goto L_21AB7C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C2E2) = 1;
            L_21AB7C8:
            local_18 = 0;
            if (this.TargetUnitOptions == 0) goto L_21ABBA8;
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.get_TargetUnitType(this.TargetUnitOptions);
            t2 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.GetTargetUnit(this.TargetUnitOptions, t1);
            t3 = Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.CanMoveTargetUnit(this, MEM64(selected + 0x8), (sp + 0x18));
            if ((t3 & 1) == 0) {
                x24 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                x25 = 0x3b06000;
                goto L_21AB8B4;
            }
            if (t2 == 0) {
                x0 = t3;
                goto L_21ABBA8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = t2;
                x23 = MEM64(t2 + 0x20);
                x24 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                x25 = 0x3b06000;
                x26 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21AB82C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = t2;
            x23 = MEM64(t2 + 0x20);
            x24 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            x25 = 0x3b06000;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21AB82C:
            if (*(0x3B067FB) != 0) {
                x27 = 0x3b06000;
                goto L_21AB84C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x27 = 0x3b06000;
            L_21AB84C:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_21AB860;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_21AB860:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21ABBA8;
            t4 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(x22);
            if ((t4 & 1) == 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_21AB904;
            }
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveLocalUnitToSectorPosition(MEM64(selected + 0x8), sp, 0);
            Pixelfactor.IP.Testing.MoveUtils.OnUnitMoved(x22, x23);
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            goto L_21AB958;
            L_21AB8B4:
            if (MEM8(x25 + 0x7FC) != 0) goto L_21AB8D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x25 + 0x7FC) = 1;
            L_21AB8D0:
            if (MEM64(MEM64(MEM64(x24) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x24) + 0xB8));
                goto L_21ABBA8;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(MEM64(x24) + 0xB8)), 0, 1, 0, 1, 0, 0x202);
            goto L_21ABAB8;
            L_21AB904:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_21AB91C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21AB91C:
            Pixelfactor.IP.Engine.UnitExtensions.UndockIfDocked(x22);
            Pixelfactor.IP.Engine.SectorObject.set_Sector(x22, MEM64(selected + 0x8));
            t5 = UnityEngine.Component.get_transform(x22);
            if (t5 == 0) {
                x0 = t5;
                goto L_21ABBA8;
            }
            UnityEngine.Transform.set_localPosition(t5, 0);
            L_21AB958:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_21AB968;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_21AB968:
            if (MEM8(x27 + 0x7FB) != 0) goto L_21AB984;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x27 + 0x7FB) = 1;
            L_21AB984:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_21AB998;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_21AB998:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21ABBA8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21AB9C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            x22 = &slot(typeof(UnityEngine.Object));
            L_21AB9C0:
            t6 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t6 & 1) == 0) goto L_21ABAB0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.godModeScreen;
                goto L_21AB9E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.godModeScreen;
            L_21AB9E8:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_21ABAB0;
            if (MEM8(x25 + 0x7FC) != 0) {
                x0 = t7;
                goto L_21ABA18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x25 + 0x7FC) = 1;
            L_21ABA18:
            if (MEM64(MEM64(MEM64(x24) + 0xB8)) == 0) goto L_21ABBA8;
            if (MEM64(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x58);
                goto L_21ABBA8;
            }
            t8 = Pixelfactor.IP.UI.Screens.ScreenNavigator.get_CurrentScreen(MEM64(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x58));
            if (t8 == 0) goto L_21ABAB0;
            if (MEM8(MEM64(t8) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen) + 0x12C)) goto L_21ABAB0;
            if (MEM64((MEM64(MEM64(t8) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen)) goto L_21ABAB0;
            if (MEM8(x25 + 0x7FC) != 0) {
                x0 = t8;
                goto L_21ABA8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x25 + 0x7FC) = 1;
            L_21ABA8C:
            if (MEM64(MEM64(MEM64(x24) + 0xB8)) == 0) goto L_21ABBA8;
            if (MEM64(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x58);
                goto L_21ABBA8;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateBackTo(MEM64(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x58), this.godModeScreen);
            L_21ABAB0:
            Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.RefreshCurrentLocationLabel(this);
            L_21ABAB8:
            return;
            L_21ABBA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            t9 = __cxa_allocate_exception(8);
            MEM64(t9) = MEM64(x21);
            t10 = __cxa_throw(t9);
            __cxa_end_catch(t10);
            t11 = _Unwind_Resume(t10);
            il2cpp_helper_0x8B290C(t11);
        }

        // RVA: 0x21ABBE0 Offset: 0x21ABBE0
        public bool CanMoveTargetUnit(Sector sector, out string errorMessage)
        {
            if (this.TargetUnitOptions == 0) {
                x0 = this;
                x1 = sector;
                x2 = errorMessage;
                goto L_21ABC24;
            }
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.get_TargetUnitType(this.TargetUnitOptions);
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.GetTargetUnit(this.TargetUnitOptions, t1);
            return Pixelfactor.IP.Testing.MoveUtils.CanMoveUnitToSector(x0, sector, errorMessage); // tail call
            L_21ABC24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219E4FC Offset: 0x219E4FC
        public void Generate()
        {
            if ((*(0x3B0C2E3) & 1) != 0) {
                x20 = this;
                goto L_219E5D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<TextMeshProUGUI>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveCurrentUnitDestinationType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveCurrentUnitDestinationType));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextUtils));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<>c__DisplayClass15_0.<Generate>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<>c__DisplayClass15_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT("Button_{0}" /* string literal */);
            *(0x3B0C2E3) = 1;
            L_219E5D8:
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x19 = typevar(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveCurrentUnitDestinationType);
                x21 = &slot(typeof(System.Enum));
                goto L_219E604;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x19 = typevar(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveCurrentUnitDestinationType);
            x21 = &slot(typeof(System.Enum));
            L_219E604:
            t1 = System.Type.GetTypeFromHandle(x19);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t1;
                goto L_219E628;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t1;
            L_219E628:
            t2 = System.Enum.GetValues(x19);
            if (t2 == 0) {
                x0 = t2;
                goto L_219E9D4;
            }
            t3 = System.Array.GetEnumerator(t2);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                goto L_219E9D8;
            }
            x0 = t3;
            x19 = t3;
            x25 = &slot(methodof(UnityEngine.Component.GetComponentInChildren<TextMeshProUGUI>()));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveCurrentUnitDestinationType));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.TextUtils));
            x28 = &slot(methodof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<>c__DisplayClass15_0.<Generate>b__0()));
            L_219E670:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_219E6A0;
            }
            x1 = local_b0;
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_219E688:
            if (MEM64(x10 - 0x8) == x1) goto L_219E6B0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_219E688;
            }
            L_219E6A0:
            il2cpp_helper_0xB00148(x19);
            goto L_219E6BC;
            L_219E6B0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_219E6BC:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) goto L_219E918;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<>c__DisplayClass15_0));
            if (x0 == 0) {
                x21 = x0;
                goto L_219E9B4;
            }
            Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<>c__DisplayClass15_0.ctor(x0);
            MEM64(x0 + 0x18) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this);
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = local_b0;
                x21 = x0;
                goto L_219E730;
            }
            x1 = local_b0;
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x21 = x0;
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_219E718:
            if (MEM64(x10 - 0x8) == x1) goto L_219E740;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_219E718;
            }
            L_219E730:
            il2cpp_helper_0xB00148(x19);
            goto L_219E750;
            L_219E740:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_219E750:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                goto L_219E9B8;
            }
            if (MEM64(MEM64(t5) + 0x40) != MEM64(MEM64(x26) + 0x40)) {
                x0 = t5;
                x1 = MEM64(x26);
                goto L_219E9D0;
            }
            il2cpp_helper_0xB0EA8C(t5);
            MEM32(x21 + 0x10) = MEM32(x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = this.TargetTransform;
                x23 = this.ButtonPrefab;
                goto L_219E7A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = this.TargetTransform;
            x23 = this.ButtonPrefab;
            L_219E7A0:
            t6 = UnityEngine.Object.Instantiate<object>(x23, x22);
            if (t6 == 0) {
                x0 = t6;
                goto L_219E9BC;
            }
            t7 = UnityEngine.Component.get_gameObject(t6);
            local_c = MEM32(x21 + 0x10);
            il2cpp_helper_0xB0EA88(MEM64(x26));
            t8 = System.String.Format("Button_{0}" /* string literal */, x0);
            if (t7 == 0) {
                x0 = t8;
                x1 = t8;
                goto L_219E9C0;
            }
            UnityEngine.Object.set_name(t7, t8);
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_219E9C4;
            UnityEngine.Events.UnityAction.ctor(x0, x21, MEM64(x28));
            if (MEM64(t6 + 0xF8) == 0) goto L_219E9C8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(t6 + 0xF8), x0);
            t9 = UnityEngine.Component.GetComponentInChildren<object>(t6);
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x22 = t9;
                x23 = typevar(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveCurrentUnitDestinationType);
                goto L_219E888;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x22 = t9;
            x23 = typevar(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveCurrentUnitDestinationType);
            L_219E888:
            t10 = System.Type.GetTypeFromHandle(x23);
            local_8 = MEM32(x21 + 0x10);
            il2cpp_helper_0xB0EA88(MEM64(x26));
            if (MEM32(typeof(System.Enum) + 0xE0) != 0) {
                x21 = x0;
                x23 = t10;
                goto L_219E8C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Enum));
            x21 = x0;
            x23 = t10;
            L_219E8C8:
            t11 = System.Enum.GetName(x23, x21);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = t11;
                goto L_219E8EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = t11;
            L_219E8EC:
            t12 = Pixelfactor.IP.Engine.TextUtils.FromTitleCase(x21);
            if (x22 == 0) {
                x0 = t12;
                x1 = t12;
                goto L_219E9CC;
            }
            t13 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x558))(x22, t12, MEM64(MEM64(x22) + 0x560), x3, x4, x5, x6, x7);
            x0 = t13;
            goto L_219E670;
            L_219E918:
            x21 = 0;
            x22 = &slot(typeof(System.IDisposable));
            L_219E924:
            il2cpp_helper_0xB0EA84(x19);
            if (x0 == 0) goto L_219E990;
            if (MEM16(MEM64(x0) + 0x12A) == 0) {
                x1 = MEM64(x22);
                x19 = x0;
                goto L_219E968;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x0) + 0xB0) + 8);
            x19 = x0;
            x8 = MEM64(x0);
            x9 = MEM16(MEM64(x0) + 0x12A);
            L_219E950:
            if (MEM64(x10 - 0x8) == x1) goto L_219E978;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_219E950;
            }
            L_219E968:
            il2cpp_helper_0xB00148(x19);
            goto L_219E984;
            L_219E978:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_219E984:
            t14 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_219E990:
            if (x21 != 0) goto L_219E9DC;
            return;
            L_219E9B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219E9B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219E9BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219E9C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219E9C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219E9C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219E9CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219E9D0:
            il2cpp_helper_0xB0EE7C(x0);
            L_219E9D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219E9D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219E9DC:
            il2cpp_helper_0xAF5570(x21);
            goto L_219EA3C;
            L_219EA3C:
            if (x1 != 1) {
                x20 = x0;
                x22 = &slot(typeof(System.IDisposable));
                goto L_219EA68;
            }
            t15 = __cxa_begin_catch(x0);
            __cxa_end_catch(t15);
            x21 = MEM64(t15);
            x22 = &slot(typeof(System.IDisposable));
            goto L_219E924;
            L_219EA68:
            x21 = 0;
            L_219EA6C:
            il2cpp_helper_0xB0EA84(x19);
            if (x0 == 0) {
                x19 = x0;
                goto L_219EAD8;
            }
            if (MEM16(MEM64(x0) + 0x12A) == 0) {
                x1 = MEM64(x22);
                x19 = x0;
                goto L_219EAB0;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x0) + 0xB0) + 8);
            x19 = x0;
            x8 = MEM64(x0);
            x9 = MEM16(MEM64(x0) + 0x12A);
            L_219EA98:
            if (MEM64(x10 - 0x8) == x1) goto L_219EAC0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_219EA98;
            }
            L_219EAB0:
            il2cpp_helper_0xB00148(x19);
            goto L_219EACC;
            L_219EAC0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_219EACC:
            t16 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_219EAD8:
            if (x21 != 0) goto L_219EAE4;
            _Unwind_Resume(x20);
            L_219EAE4:
            il2cpp_helper_0xAF5570(x21);
            x20 = x0;
            goto L_219EA6C;
        }

        // RVA: 0x21ABC28 Offset: 0x21ABC28
        private void OnButtonClick(MoveCurrentUnitDestinationType moveType)
        {
            Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.ExecuteMoveType(this, moveType);
            Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.RefreshCurrentLocationLabel(this);
            return;
        }

        // RVA: 0x21ABD34 Offset: 0x21ABD34
        private void ExecuteMoveType(MoveCurrentUnitDestinationType moveType)
        {
            if ((*(0x3B0C2E4) & 1) != 0) {
                x20 = moveType;
                goto L_21ABD8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Unable to move to current target" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("No target selected" /* string literal */);
            *(0x3B0C2E4) = 1;
            L_21ABD8C:
            if (moveType > 0x1e) goto L_21AC0B4;
            goto (0x21abdbc + MEM16(0x2b45424[moveType])); // indirect jump / switch
            L_21AC0B4:
            return;
        }

        // RVA: 0x21AC31C Offset: 0x21AC31C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21AC324 Offset: 0x21AC324
        private void <Awake>b__7_0(TargetUnitOptions sender)
        {
            if (this.TargetUnitOptions == 0) {
                x0 = this.TargetUnitOptions;
                x1 = sender;
                goto L_21AC368;
            }
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.get_TargetUnitType(this.TargetUnitOptions);
            if (this.MoveOptionsCanvasGroup == 0) {
                x0 = t1;
                goto L_21AC368;
            }
            UnityEngine.CanvasGroup.set_interactable(this.MoveOptionsCanvasGroup, (t1 == 1 ? 1 : 0));
            Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.RefreshCurrentLocationLabel(this); // tail call
            return;
            L_21AC368:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AC36C Offset: 0x21AC36C
        private void <MoveToButtonClick>b__10_0(UniverseMapScreen universeMap)
        {
            if ((*(0x3B0C2E5) & 1) != 0) {
                x0 = this;
                x1 = universeMap;
                x19 = universeMap;
                x20 = this;
                goto L_21AC3C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.SectorPicked()));
            IL2CPP_RUNTIME_CLASS_INIT("Select sector to move to..." /* string literal */);
            *(0x3B0C2E5) = 1;
            L_21AC3C4:
            if (universeMap == 0) goto L_21AC50C;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(universeMap, "Select sector to move to..." /* string literal */);
            MEM8(universeMap + 0x158) = 1;
            MEM8(universeMap + 0xB2) = 1;
            MEM64(universeMap + 0x108) = 0;
            IL2CPP_WRITE_BARRIER((universeMap + 0x108), 0);
            MEM8(universeMap + 0x118) = 0;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen, Sector>));
            if (x0 == 0) goto L_21AC50C;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.SectorPicked()));
            MEM64(universeMap + 0x120) = x0;
            IL2CPP_WRITE_BARRIER((universeMap + 0x120), x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21AC458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21AC458:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_21AC478;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_21AC478:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21AC48C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21AC48C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21AC50C;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SelectSector(universeMap, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8));
            if (MEM8(x20 + 0x7FB) != 0) goto L_21AC4C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x20 + 0x7FB) = 1;
            L_21AC4C4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21AC4D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21AC4D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21AC50C;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CenterOnSector(universeMap, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8));
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictNavigationAway(universeMap); // tail call
            return;
            L_21AC50C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AC510 Offset: 0x21AC510
        private void <ShowSectorMap>b__12_0(SectorMapScreen sectorMap)
        {
            if ((*(0x3B0C2E6) & 1) != 0) {
                x0 = this;
                x1 = sectorMap;
                x19 = sectorMap;
                x20 = this;
                goto L_21AC584;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorMapSelectionItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.SectorMapItemPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<>c.<ShowSectorMap>b__12_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Select location to move to" /* string literal */);
            *(0x3B0C2E6) = 1;
            L_21AC584:
            if (sectorMap == 0) goto L_21AC6D0;
            if (MEM64(sectorMap + 0xB8) == 0) {
                x0 = MEM64(sectorMap + 0xB8);
                goto L_21AC6D0;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.set_Title(MEM64(sectorMap + 0xB8), "Select location to move to" /* string literal */);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21AC6D0;
            MEM8(MEM64(sectorMap + 0xB8) + 0x68) = 1;
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.get_SectorMap(sectorMap);
            if (t1 == 0) {
                x0 = t1;
                goto L_21AC6D0;
            }
            MEM8(t1 + 0x18) = 1;
            if (MEM64(sectorMap + 0xB8) == 0) {
                x0 = t1;
                goto L_21AC6D0;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<>c);
                x21 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<>c));
                goto L_21AC5F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<>c);
            x21 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<>c));
            L_21AC5F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21AC658;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
                goto L_21AC614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
            L_21AC614:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21AC6D0;
            System.Func<SectorMapSelectionItem, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<>c.<ShowSectorMap>b__12_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_21AC658:
            if (x21 == 0) goto L_21AC6D0;
            MEM64(x21 + 0xE0) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0xE0), x22);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            if (x0 == 0) goto L_21AC6D0;
            System.Action<object, SectorMapSelectionItem>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.SectorMapItemPicked()));
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21AC6D0;
            MEM64(MEM64(sectorMap + 0xB8) + 0x70) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(sectorMap + 0xB8) + 0x70), x0);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.RestrictNavigationAway(sectorMap); // tail call
            return;
            L_21AC6D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.<>c..cctor(); // tail call
            return;
        }
    }
}
