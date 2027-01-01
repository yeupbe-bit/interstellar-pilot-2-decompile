// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UniverseGameType
// TypeDefIndex: 388
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UniverseGameType
{
    public class UniverseGameTypeScreen : ScreenBase
    {
        // ---- Fields ----
        public UniverseGameTypeList GameTypeList; // 0xA8
        public Button PlayButton; // 0xB0
        public Text StartingCreditsLabel; // 0xB8
        public Text StartingShipsLabel; // 0xC0
        public UniverseScenarioData UniverseScenarioData; // 0xC8
        public GameObject PlayableGameTypesRoot; // 0xD0

        // ---- Methods ----

        // RVA: 0x21840AC Offset: 0x21840AC
        public void Play()
        {
            if ((*(0x3B0C172) & 1) != 0) {
                x19 = this;
                goto L_2184100;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.SingleOrDefault<IPProduct>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UniverseGameTypeInfo>.get_FirstSelectedItem()));
            *(0x3B0C172) = 1;
            L_2184100:
            if (this.GameTypeList == 0) {
                x0 = this.GameTypeList;
                goto L_218426C;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.GameTypeList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UniverseGameTypeInfo>.get_FirstSelectedItem()));
                goto L_2184138;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UniverseGameTypeInfo>.get_FirstSelectedItem()));
            L_2184138:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2184220;
            t3 = Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.HasAllRequiredProductsForSelectedItem(this);
            if ((t3 & 1) == 0) goto L_2184230;
            if (this.GameTypeList == 0) {
                x0 = this.GameTypeList;
                goto L_218426C;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.GameTypeList);
            if (this.UniverseScenarioData == 0) {
                x0 = t4;
                goto L_218426C;
            }
            MEM64(this.UniverseScenarioData + 0x38) = t4;
            IL2CPP_WRITE_BARRIER((this.UniverseScenarioData + 0x38), t4);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = this.UniverseScenarioData;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_218419C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = this.UniverseScenarioData;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_218419C:
            if (*(0x3B07B16) != 0) goto L_21841BC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21841BC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21841D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21841D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_218426C;
            if (x20 == 0) goto L_218426C;
            MEM64(x20 + 0x40) = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x308);
            IL2CPP_WRITE_BARRIER((x20 + 0x40), MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x308));
            if (this.UniverseScenarioData == 0) {
                x0 = this.UniverseScenarioData;
                goto L_218426C;
            }
            MEM64(this.UniverseScenarioData + 0x10) = 0;
            IL2CPP_WRITE_BARRIER((this.UniverseScenarioData + 0x10), 0);
            Pixelfactor.IP.UI.ScenarioUI.PlayScenario(this.UniverseScenarioData, 0); // tail call
            return;
            L_2184220:
            return;
            L_2184230:
            if (this.GameTypeList == 0) {
                x0 = this.GameTypeList;
                goto L_218426C;
            }
            t5 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.GameTypeList);
            if (t5 == 0) {
                x0 = t5;
                goto L_218426C;
            }
            t6 = System.Linq.Enumerable.SingleOrDefault<object>(MEM64(t5 + 0x58));
            Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.NavigateToStoreScreen(t6, t6); // tail call
            return;
            L_218426C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2184270 Offset: 0x2184270
        private bool HasAllRequiredProductsForSelectedItem()
        {
            if ((*(0x3B0C173) & 1) != 0) {
                x19 = this;
                goto L_21842DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<IPProduct>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<IPProduct>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<IPProduct>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<IPProduct>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IPProduct>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UniverseGameTypeInfo>.get_FirstSelectedItem()));
            *(0x3B0C173) = 1;
            L_21842DC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.GameTypeList == 0) {
                x0 = this.GameTypeList;
                goto L_218439C;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.GameTypeList);
            if (t1 == 0) {
                x0 = t1;
                goto L_218439C;
            }
            Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<object>(MEM64(t1 + 0x58));
            if (MEM64(t1 + 0x58) == 0) {
                x0 = MEM64(t1 + 0x58);
                goto L_218439C;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(t1 + 0x58));
            x0 = t2;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<IPProduct>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<IPProduct>.MoveNext()));
            L_2184344:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2184370;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_2184398;
            }
            t4 = Pixelfactor.IP.billing.IPProduct.get_IsPurchased(0);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_2184344;
            }
            x0 = t4;
            x20 = 4;
            goto L_2184374;
            L_2184370:
            x20 = 5;
            L_2184374:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2184380:
            return (x20 != 4 ? 1 : 0);
            L_2184398:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_218439C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21843A8;
            L_21843A8:
            if (x1 != 1) {
                x19 = x0;
                goto L_21843E4;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) {
                x20 = MEM64(t5);
                goto L_2184380;
            }
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_21843E4:
            x20 = 0;
            goto L_21843F0;
            L_21843F0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_2184410;
            _Unwind_Resume(x19);
            L_2184410:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x218441C Offset: 0x218441C
        private void NavigateToStoreScreen(IPProduct requestedProduct)
        {
            if ((*(0x3B0C174) & 1) != 0) {
                x19 = requestedProduct;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
                goto L_2184450;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            *(0x3B0C174) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            L_2184450:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowStoreScreen(MEM64(MEM64(MEM64(x21) + 0xB8)), requestedProduct); // tail call
            return;
        }

        // RVA: 0x2184470 Offset: 0x2184470
        protected override void awake()
        {
            if ((*(0x3B0C175) & 1) != 0) {
                x19 = this;
                goto L_21844D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UniverseGameTypeInfo>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<UniverseGameTypeInfo>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.GameTypeList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.Play()));
            *(0x3B0C175) = 1;
            L_21844D0:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.PlayButton == 0) goto L_2184588;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2184588;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.Play()));
            if (MEM64(this.PlayButton + 0xF8) == 0) goto L_2184588;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PlayButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<UniverseGameTypeInfo>));
            if (x0 == 0) goto L_2184588;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.GameTypeList_SelectedItemChanged()));
            if (this.GameTypeList == 0) goto L_2184588;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.GameTypeList, x0); // tail call
            return;
            L_2184588:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218458C Offset: 0x218458C
        protected override void refresh()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            t1 = Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.get_ShownGameTypes(this);
            if (this.GameTypeList == 0) {
                x0 = t1;
                goto L_21845C4;
            }
            goto MEM64(MEM64(this.GameTypeList) + 0x1E8); // indirect jump / switch
            L_21845C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2184788 Offset: 0x2184788
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1));
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x21845C8 Offset: 0x21845C8
        public List<UniverseGameTypeInfo> get_ShownGameTypes()
        {
            if ((*(0x3B0C176) & 1) != 0) {
                x19 = this;
                goto L_2184658;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<UniverseGameTypeOption, UniverseGameTypeInfo>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<UniverseGameTypeInfo>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UniverseGameTypeOption>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UniverseGameTypeOption, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UniverseGameTypeOption, UniverseGameTypeInfo>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentsInChildren<UniverseGameTypeOption>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c.<get_ShownGameTypes>b__13_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<get_ShownGameTypes>b__13_0()));
            *(0x3B0C176) = 1;
            L_2184658:
            if (this.PlayableGameTypesRoot == 0) {
                x0 = this.PlayableGameTypesRoot;
                goto L_2184784;
            }
            t1 = UnityEngine.GameObject.GetComponentsInChildren<object>(this.PlayableGameTypesRoot);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UniverseGameTypeOption, bool>));
            if (x0 == 0) goto L_2184784;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<get_ShownGameTypes>b__13_0()));
            t2 = System.Linq.Enumerable.Where<object>(t1, x0);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c) + 0xE0) != 0) {
                x19 = t2;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c));
                x8 = typeof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c);
                goto L_21846E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c));
            x19 = t2;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c));
            x8 = typeof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c);
            L_21846E4:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_2184750;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<UniverseGameTypeOption, UniverseGameTypeInfo>));
                goto L_218470C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<UniverseGameTypeOption, UniverseGameTypeInfo>));
            x8 = MEM64(x22);
            L_218470C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2184784;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c.<get_ShownGameTypes>b__13_1()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_2184750:
            System.Linq.Enumerable.Select<object, object>(x19, x20);
            return System.Linq.Enumerable.ToList<object>(x0); // tail call
            L_2184784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21847AC Offset: 0x21847AC
        private bool CanPlayGameType(UniverseGameTypeOption e)
        {
            if ((*(0x3B0C177) & 1) != 0) {
                x0 = this;
                x1 = e;
                x19 = this;
                x20 = e;
                goto L_21847EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C177) = 1;
            L_21847EC:
            if (e == 0) goto L_2184A00;
            if (MEM64(e + 0x18) == 0) goto L_2184A00;
            if ((MEM32(MEM64(e + 0x18) + 0x38) - 13) < 2) {
                x20 = &slot(typeof(UnityEngine.Object));
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2184908;
            }
            if (MEM32(MEM64(e + 0x18) + 0x38) != 15) goto L_21849EC;
            if (this.UniverseScenarioData == 0) goto L_2184A00;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = MEM64(this.UniverseScenarioData + 0x18);
                x20 = &slot(typeof(UnityEngine.Object));
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_218483C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = MEM64(this.UniverseScenarioData + 0x18);
            x20 = &slot(typeof(UnityEngine.Object));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_218483C:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_218485C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_218485C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2184870;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2184870:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2184A00;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1C0);
                goto L_2184890;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1C0);
            L_2184890:
            t1 = UnityEngine.Object.op_Equality(x19, x20);
            if ((t1 & 1) == 0) goto L_21849EC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21848B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21848B4:
            if (MEM8(x22 + 0xB16) != 0) goto L_21848D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_21848D0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21848E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21848E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2184A00;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) == 0) goto L_2184A00;
            x0 = (MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x148) + 0x104) != 0 ? 1 : 0);
            goto L_21849F0;
            L_2184908:
            if (MEM64(x19 + 0xC8) == 0) goto L_2184A00;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x19 + 0xC8) + 0x18);
                goto L_2184924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(x19 + 0xC8) + 0x18);
            L_2184924:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_2184944;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_2184944:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2184958;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2184958:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2184A00;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1C0);
                goto L_2184978;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1C0);
            L_2184978:
            t2 = UnityEngine.Object.op_Equality(x19, x20);
            if ((t2 & 1) == 0) goto L_21849EC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_218499C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_218499C:
            if (MEM8(x22 + 0xB16) != 0) goto L_21849B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_21849B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21849CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21849CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2184A00;
            }
            return Pixelfactor.IP.Engine.GameController.get_IsEmpireSeedingInSandboxEnabled(MEM64(MEM64(x0 + 0xB8) + 0x8)); // tail call
            L_21849EC:
            x0 = 1;
            L_21849F0:
            return x0;
            L_2184A00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2184A04 Offset: 0x2184A04
        private void GameTypeList_SelectedItemChanged(ScrollList<UniverseGameTypeInfo> sender, UniverseGameTypeInfo oldItem, UniverseGameTypeInfo newItem)
        {
            if ((*(0x3B0C178) & 1) != 0) {
                x1 = sender;
                x19 = newItem;
                x2 = oldItem;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                x3 = newItem;
                goto L_2184AA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<UniverseGameTypeSpawnUnit, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UniverseGameTypeSpawnUnit, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c.<GameTypeList_SelectedItemChanged>b__15_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            *(0x3B0C178) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2184AA4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2184AB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2184AB4:
            t1 = UnityEngine.Object.op_Inequality(newItem, 0);
            if ((t1 & 1) == 0) {
                x21 = this.StartingCreditsLabel;
                goto L_2184BFC;
            }
            if (newItem == 0) {
                x0 = t1;
                goto L_2184C58;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x21 = this.StartingCreditsLabel;
                x22 = MEM32(newItem + 0x50);
                goto L_2184AEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x21 = this.StartingCreditsLabel;
            x22 = MEM32(newItem + 0x50);
            L_2184AEC:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCreditsWithDashForZero(x22, 1);
            if (x21 == 0) {
                x0 = t2;
                goto L_2184C58;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x5E8))(x21, t2, MEM64(MEM64(x21) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c);
                x19 = MEM64(newItem + 0x48);
                x20 = this.StartingShipsLabel;
                x23 = &slot(", " /* string literal */);
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c));
                goto L_2184B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c);
            x19 = MEM64(newItem + 0x48);
            x20 = this.StartingShipsLabel;
            x23 = &slot(", " /* string literal */);
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c));
            L_2184B44:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(x23);
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2184BB0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = MEM64(x23);
                x22 = &slot(typeof(System.Func<UniverseGameTypeSpawnUnit, string>));
                goto L_2184B6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x21 = MEM64(x23);
            x22 = &slot(typeof(System.Func<UniverseGameTypeSpawnUnit, string>));
            L_2184B6C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2184C58;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.<>c.<GameTypeList_SelectedItemChanged>b__15_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x10), x0);
            x22 = x0;
            L_2184BB0:
            t4 = System.Linq.Enumerable.Select<object, object>(x19, x22);
            t5 = System.Linq.Enumerable.ToArray<object>(t4);
            t6 = System.String.Join(x21, t5);
            if (x20 == 0) {
                x0 = t6;
                goto L_2184C58;
            }
            x8 = MEM64(x20);
            goto L_2184C3C;
            L_2184BFC:
            if (MEM64(x20 + 0xC0) == 0) {
                x0 = MEM64(x20 + 0xC0);
                goto L_2184C58;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20 + 0xC0)) + 0x5E8))(MEM64(x20 + 0xC0), MEM64(MEM64(typeof(string) + 0xB8)), MEM64(MEM64(MEM64(x20 + 0xC0)) + 0x5F0), x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t7;
                goto L_2184C58;
            }
            x8 = MEM64(x21);
            L_2184C3C:
            goto MEM64(x8 + 0x5E8); // indirect jump / switch
            L_2184C58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2184C5C Offset: 0x2184C5C
        public void .ctor()
        {
            if ((*(0x3B0C179) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UniverseScenarioData));
                goto L_2184C90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UniverseScenarioData));
            *(0x3B0C179) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UniverseScenarioData));
            L_2184C90:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2184CCC;
            Pixelfactor.IP.Engine.UniverseScenarioData.ctor(x0);
            this.UniverseScenarioData = x0;
            IL2CPP_WRITE_BARRIER((this + 0xC8), x0);
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
            L_2184CCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2184CD0 Offset: 0x2184CD0
        private bool <get_ShownGameTypes>b__13_0(UniverseGameTypeOption e)
        {
            if ((*(0x3B0C17A) & 1) != 0) {
                x0 = this;
                x1 = e;
                x19 = e;
                x20 = this;
                goto L_2184D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C17A) = 1;
            L_2184D00:
            if (e == 0) goto L_2184D58;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(e + 0x18);
                goto L_2184D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(e + 0x18);
            L_2184D20:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2184D48;
            return Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeScreen.CanPlayGameType(this, e); // tail call
            L_2184D48:
            return 0;
            L_2184D58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
