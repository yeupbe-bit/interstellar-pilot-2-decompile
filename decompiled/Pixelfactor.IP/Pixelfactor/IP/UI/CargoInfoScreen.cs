// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 86
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class CargoInfoScreen : EngineScreen
    {
        // ---- Fields ----
        public Image CargoItemPreviewImage; // 0xB8
        public Button StationInfoButton; // 0xC0
        public static CargoClass ShowItem; // 0x0
        public CargoClass CargoClass; // 0xC8
        public Text ItemDescriptionLabel; // 0xD0
        public Text ItemLabel; // 0xD8
        public Button NextCargoButton; // 0xE0
        public Button PreviousCargoButton; // 0xE8
        public CargoStatGenerator StatGenerator; // 0xF0
        public CargoTradeItemScreen TradeItemUI; // 0xF8
        public CargoTradeScreen TradeMenuUI; // 0x100

        // ---- Methods ----

        // RVA: 0x1D794CC Offset: 0x1D794CC
        public void SwitchCargo(int change)
        {
            if ((*(0x3B09D71) & 1) != 0) {
                x1 = change;
                x19 = this;
                x20 = change;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1D79508;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D71) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1D79508:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.TradeMenuUI;
                goto L_1D7951C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.TradeMenuUI;
            L_1D7951C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1D795B4;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.TradeItemUI;
                goto L_1D79544;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.TradeItemUI;
            L_1D79544:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1D795B4;
            if (this.TradeMenuUI == 0) {
                x0 = this.TradeMenuUI;
                goto L_1D795C4;
            }
            t3 = Pixelfactor.IP.UI.Screens.CargoTrade.CargoTradeScreen.SwitchCargo(this.TradeMenuUI, MEM64((this + 0xc8)), change);
            if (this.TradeItemUI == 0) {
                x0 = t3;
                goto L_1D795C4;
            }
            Pixelfactor.IP.UI.CargoTradeItemScreen.set_CargoClass(this.TradeItemUI, t3);
            this.CargoClass = t3;
            IL2CPP_WRITE_BARRIER((this + 0xc8), t3);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1D795B4:
            return;
            L_1D795C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D79670 Offset: 0x1D79670
        protected override void awake()
        {
            if ((*(0x3B09D72) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1D796D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CargoInfoScreen.NextCargo()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CargoInfoScreen.PreviousCargo()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CargoInfoScreen.StationInfoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B09D72) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1D796D8:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.NextCargoButton;
                goto L_1D796F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.NextCargoButton;
            L_1D796F8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Events.UnityAction));
                goto L_1D7975C;
            }
            if (this.NextCargoButton == 0) {
                x0 = t1;
                goto L_1D79820;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1D79820;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CargoInfoScreen.NextCargo()));
            if (MEM64(this.NextCargoButton + 0xF8) == 0) goto L_1D79820;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.NextCargoButton + 0xF8), x0);
            x22 = &slot(typeof(UnityEngine.Events.UnityAction));
            L_1D7975C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.PreviousCargoButton;
                goto L_1D79770;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.PreviousCargoButton;
            L_1D79770:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1D797CC;
            }
            if (this.PreviousCargoButton == 0) {
                x0 = t2;
                goto L_1D79820;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1D79820;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CargoInfoScreen.PreviousCargo()));
            if (MEM64(this.PreviousCargoButton + 0xF8) == 0) goto L_1D79820;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PreviousCargoButton + 0xF8), x0);
            L_1D797CC:
            if (this.StationInfoButton == 0) goto L_1D79820;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1D79820;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.CargoInfoScreen.StationInfoButtonClick()));
            if (MEM64(this.StationInfoButton + 0xF8) == 0) goto L_1D79820;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.StationInfoButton + 0xF8), x0); // tail call
            return;
            L_1D79820:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D79824 Offset: 0x1D79824
        private void StationInfoButtonClick()
        {
            if ((*(0x3B09D73) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1D7985C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D73) = 1;
            L_1D7985C:
            if (this.CargoClass == 0) goto L_1D7990C;
            if (MEM64(this.CargoClass + 0x58) == 0) {
                x0 = MEM64(this.CargoClass + 0x58);
                goto L_1D7990C;
            }
            t1 = UnityEngine.GameObject.GetComponent<object>(MEM64(this.CargoClass + 0x58));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_1D7989C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_1D7989C:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1D79900;
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                goto L_1D798D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1D798D0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1D7990C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x19); // tail call
            return;
            L_1D79900:
            return;
            L_1D7990C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D79910 Offset: 0x1D79910
        protected override void refresh()
        {
            if ((*(0x3B09D74) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1D79984;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<CargoTradeItemScreen>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<CargoTradeScreen>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OfType<CargoTradeItemScreen>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OfType<CargoTradeScreen>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<CargoClass>.Refresh()));
            *(0x3B09D74) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1D79984:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.StationInfoButton;
                x21 = this.CargoClass;
                goto L_1D799A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.StationInfoButton;
            x21 = this.CargoClass;
            L_1D799A4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1D799F8;
            }
            if (this.CargoClass == 0) {
                x0 = t1;
                goto L_1D79D1C;
            }
            if (MEM8(this.CargoClass + 0x49) == 0) {
                x0 = t1;
                goto L_1D799F8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this.CargoClass + 0x58);
                goto L_1D799DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this.CargoClass + 0x58);
            L_1D799DC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 != 0) {
                x1 = (t2 & 1);
                goto L_1D79A00;
            }
            x0 = t2;
            x1 = (t2 & 1);
            goto L_1D79D1C;
            L_1D799F8:
            if (x20 == 0) {
                x1 = 0;
                goto L_1D79D1C;
            }
            x1 = 0;
            L_1D79A00:
            UnityEngine.UI.Selectable.set_interactable(x20, x1);
            if (this.StatGenerator == 0) {
                x0 = this.StatGenerator;
                goto L_1D79D1C;
            }
            MEM64(this.StatGenerator + 0x20) = this.CargoClass;
            IL2CPP_WRITE_BARRIER((this.StatGenerator + 0x20), this.CargoClass);
            if (this.StatGenerator == 0) {
                x0 = this.StatGenerator;
                goto L_1D79D1C;
            }
            Pixelfactor.IP.UI.StatGeneratorUI<object>.Refresh(this.StatGenerator);
            if (*(0x3B067FC) != 0) {
                x20 = 0x3b06000;
                goto L_1D79A58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = 0x3b06000;
            L_1D79A58:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1D79D1C;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) goto L_1D79D1C;
            t3 = System.Linq.Enumerable.OfType<object>(MEM64(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) + 0x48));
            t4 = System.Linq.Enumerable.FirstOrDefault<object>(t3);
            this.TradeItemUI = t4;
            IL2CPP_WRITE_BARRIER((this + 0xF8), t4);
            if (MEM8(x20 + 0x7FC) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_1D79AC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x20 + 0x7FC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            L_1D79AC8:
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) goto L_1D79D1C;
            if (MEM64(MEM64(MEM64(MEM64(x21) + 0xB8)) + 0x58) == 0) goto L_1D79D1C;
            t5 = System.Linq.Enumerable.OfType<object>(MEM64(MEM64(MEM64(MEM64(MEM64(x21) + 0xB8)) + 0x58) + 0x48));
            t6 = System.Linq.Enumerable.FirstOrDefault<object>(t5);
            this.TradeMenuUI = t6;
            IL2CPP_WRITE_BARRIER((this + 0x100), t6);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x100);
                x21 = this.TradeItemUI;
                goto L_1D79B2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x100);
            x21 = this.TradeItemUI;
            L_1D79B2C:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_1D79B6C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(x20);
                goto L_1D79B54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(x20);
            L_1D79B54:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            x20 = t8;
            goto L_1D79B70;
            L_1D79B6C:
            x20 = 0;
            L_1D79B70:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.NextCargoButton;
                goto L_1D79B84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.NextCargoButton;
            L_1D79B84:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) goto L_1D79BB8;
            if (this.NextCargoButton == 0) {
                x0 = this.NextCargoButton;
                goto L_1D79D1C;
            }
            t10 = UnityEngine.Component.get_gameObject(this.NextCargoButton);
            if (t10 == 0) {
                x0 = t10;
                goto L_1D79D1C;
            }
            UnityEngine.GameObject.SetActive(t10, (x20 & 1));
            L_1D79BB8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.PreviousCargoButton;
                goto L_1D79BCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.PreviousCargoButton;
            L_1D79BCC:
            t11 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t11 & 1) == 0) goto L_1D79C00;
            if (this.PreviousCargoButton == 0) {
                x0 = this.PreviousCargoButton;
                goto L_1D79D1C;
            }
            t12 = UnityEngine.Component.get_gameObject(this.PreviousCargoButton);
            if (t12 == 0) {
                x0 = t12;
                goto L_1D79D1C;
            }
            UnityEngine.GameObject.SetActive(t12, (x20 & 1));
            L_1D79C00:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.CargoClass;
                goto L_1D79C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.CargoClass;
            L_1D79C14:
            t13 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t13 & 1) == 0) goto L_1D79D0C;
            t14 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t14 == 0) {
                x0 = t14;
                goto L_1D79D1C;
            }
            if (MEM64(t14 + 0x210) == 0) {
                x0 = MEM64(t14 + 0x210);
                goto L_1D79D1C;
            }
            t15 = Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(t14 + 0x210), this.CargoClass);
            if (this.CargoItemPreviewImage == 0) {
                x0 = t15;
                goto L_1D79D1C;
            }
            UnityEngine.UI.Image.set_sprite(this.CargoItemPreviewImage, t15);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.ItemLabel;
                goto L_1D79C78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.ItemLabel;
            L_1D79C78:
            t16 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t16 & 1) == 0) goto L_1D79CB0;
            if (this.CargoClass == 0) {
                x0 = t16;
                goto L_1D79D1C;
            }
            if (this.ItemLabel == 0) {
                x0 = this.ItemLabel;
                goto L_1D79D1C;
            }
            t17 = INDIRECT_CALL(MEM64(MEM64(this.ItemLabel) + 0x5E8))(this.ItemLabel, MEM64(this.CargoClass + 0x30), MEM64(MEM64(this.ItemLabel) + 0x5F0), x3, x4, x5, x6, x7);
            L_1D79CB0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.ItemDescriptionLabel;
                goto L_1D79CC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.ItemDescriptionLabel;
            L_1D79CC4:
            t18 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t18 & 1) == 0) goto L_1D79D0C;
            t19 = Pixelfactor.IP.UI.CargoInfoScreen.GetCargoClassDescription(this);
            if (this.ItemDescriptionLabel == 0) {
                x0 = t19;
                goto L_1D79D1C;
            }
            goto MEM64(MEM64(this.ItemDescriptionLabel) + 0x5E8); // indirect jump / switch
            L_1D79D0C:
            return;
            L_1D79D1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D79D20 Offset: 0x1D79D20
        private string GetCargoClassDescription()
        {
            if ((*(0x3B09D75) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1D79D64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("This package contains all the materials needed to construct a {0} in a single container. Station builders carry this cargo to a suitable deployment location to start construction." /* string literal */);
            *(0x3B09D75) = 1;
            L_1D79D64:
            if (this.CargoClass == 0) goto L_1D79E6C;
            t1 = System.String.IsNullOrEmpty(MEM64(this.CargoClass + 0x40));
            if (this.CargoClass == 0) {
                x0 = t1;
                goto L_1D79E6C;
            }
            if ((t1 & 1) == 0) {
                x8 = this.CargoClass;
                goto L_1D79E54;
            }
            if (MEM8(this.CargoClass + 0x49) == 0) goto L_1D79E5C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.CargoClass + 0x58);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D79DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.CargoClass + 0x58);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D79DA8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1D79E60;
            }
            if (this.CargoClass == 0) {
                x0 = 0;
                goto L_1D79E6C;
            }
            if (MEM64(this.CargoClass + 0x58) == 0) {
                x0 = MEM64(this.CargoClass + 0x58);
                goto L_1D79E6C;
            }
            t3 = UnityEngine.GameObject.GetComponent<object>(MEM64(this.CargoClass + 0x58));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                goto L_1D79DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            L_1D79DFC:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) {
                x0 = 0;
                goto L_1D79E60;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_1D79E6C;
            }
            if (MEM64(x19 + 0xE0) == 0) {
                x0 = MEM64(x19 + 0xE0);
                goto L_1D79E6C;
            }
            t5 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(MEM64(x19 + 0xE0), 0);
            return System.String.Format("This package contains all the materials needed to construct a {0} in a single container. Station builders carry this cargo to a suitable deployment location to start construction." /* string literal */, t5); // tail call
            L_1D79E54:
            x0 = MEM64(x8 + 0x40);
            goto L_1D79E60;
            L_1D79E5C:
            x0 = 0;
            L_1D79E60:
            return x0;
            L_1D79E6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D79E70 Offset: 0x1D79E70
        private void PreviousCargo()
        {
            Pixelfactor.IP.UI.CargoInfoScreen.SwitchCargo(this, -1); // tail call
            return;
        }

        // RVA: 0x1D79E78 Offset: 0x1D79E78
        private void NextCargo()
        {
            Pixelfactor.IP.UI.CargoInfoScreen.SwitchCargo(this, 1); // tail call
            return;
        }

        // RVA: 0x1D79E80 Offset: 0x1D79E80
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
