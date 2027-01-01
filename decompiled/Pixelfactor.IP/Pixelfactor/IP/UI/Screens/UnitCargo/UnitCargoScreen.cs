// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UnitCargo
// TypeDefIndex: 412
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UnitCargo
{
    public class UnitCargoScreen : EngineScreen
    {
        // ---- Fields ----
        public Image CargoIconImage; // 0xB8
        public Text UnitNameText; // 0xC0
        public Button DeployButton; // 0xC8
        public CargoUsageSlider CargoUsageSlider; // 0xD0
        public Button EjectButton; // 0xD8
        public Text EjectCargoQuantityLabel; // 0xE0
        public GameObject EjectCargoRoot; // 0xE8
        public Slider EjectCargoSlider; // 0xF0
        public Button InfoButton; // 0xF8
        public GameObject InfoRoot; // 0x100
        public ShipCargoItemList ItemList; // 0x108
        public Button PricesButton; // 0x110
        public Text SelectedLabel; // 0x118
        private Unit sourceUnit; // 0x120
        public bool NavigateBackWhenUnitInvaild; // 0x128
        private float lastCargoBayChangeTime; // 0x12C

        // ---- Methods ----

        // RVA: 0x218F224 Offset: 0x218F224
        public Unit get_SourceUnit()
        {
            return this.sourceUnit;
        }

        // RVA: 0x218F22C Offset: 0x218F22C
        public void set_SourceUnit(Unit value)
        {
            this.sourceUnit = value;
            IL2CPP_WRITE_BARRIER((this + 0x120), value); // tail call
            return;
        }

        // RVA: 0x218F23C Offset: 0x218F23C
        public int GetEjectCargoQuantity()
        {
            if ((*(0x3B0C1DE) & 1) != 0) {
                x19 = this;
                goto L_218F27C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C1DE) = 1;
            L_218F27C:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_218F3EC;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_218F3D8;
            }
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_218F3EC;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t2 == 0) {
                x0 = t2;
                goto L_218F3EC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = this.sourceUnit;
                x21 = MEM64(t2 + 0x10);
                goto L_218F2D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = this.sourceUnit;
            x21 = MEM64(t2 + 0x10);
            L_218F2D0:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetCargoCountOf(x20, x21);
            if (this.EjectCargoSlider == 0) {
                x0 = t3;
                goto L_218F3EC;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.EjectCargoSlider) + 0x418))(this.EjectCargoSlider, MEM64(MEM64(this.EjectCargoSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06C10) != 0) {
                f8 = f0;
                f9 = (float)((t3 - (t3 < 1 ? t3 : (0 + 1))));
                x20 = (t3 < 1 ? t3 : (0 + 1));
                goto L_218F334;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = f0;
            f9 = (float)((t3 - (t3 < 1 ? t3 : (0 + 1))));
            x20 = (t3 < 1 ? t3 : (0 + 1));
            L_218F334:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x0 = typeof(System.Math);
                goto L_218F350;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 * f9);
            L_218F350:
            t5 = modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                x0 = t5;
                goto L_218F380;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                x0 = t5;
                goto L_218F3A8;
            }
            f0 = local_8;
            f1 = ?;
            x0 = t5;
            goto L_218F394;
            L_218F380:
            if (f0 != ?) {
                f1 = ?;
                goto L_218F3B4;
            }
            f0 = local_8;
            f1 = ?;
            L_218F394:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_218F3BC;
            L_218F3A8:
            f0 = ((int)((f8 + f1)));
            goto L_218F3BC;
            L_218F3B4:
            f0 = ((int)((f8 + f1)));
            L_218F3BC:
            x0 = ((f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))) + x20);
            L_218F3D8:
            return x0;
            L_218F3EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218F3F0 Offset: 0x218F3F0
        public void EjectSelectedQuantity()
        {
            if ((*(0x3B0C1DF) & 1) != 0) {
                x19 = this;
                goto L_218F42C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_SelectedUIItem()));
            *(0x3B0C1DF) = 1;
            L_218F42C:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_218F57C;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) goto L_218F554;
            t2 = Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.GetEjectCargoQuantity(this);
            if (t2 < 1) goto L_218F554;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_218F57C;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t3 == 0) {
                x0 = t3;
                goto L_218F57C;
            }
            if (this.sourceUnit == 0) {
                x0 = t3;
                goto L_218F57C;
            }
            if (MEM64(this.sourceUnit + 0x88) == 0) {
                x0 = t3;
                goto L_218F57C;
            }
            if (MEM64(MEM64(this.sourceUnit + 0x88) + 0xC8) == 0) {
                x0 = t3;
                goto L_218F57C;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.EjectCargo(MEM64(MEM64(this.sourceUnit + 0x88) + 0xC8), MEM64(t3 + 0x10), t2, 1);
            if (this.sourceUnit == 0) goto L_218F57C;
            if (MEM64(this.sourceUnit + 0x88) == 0) goto L_218F57C;
            if (MEM64(MEM64(this.sourceUnit + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(this.sourceUnit + 0x88) + 0xC8);
                goto L_218F57C;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(MEM64(MEM64(this.sourceUnit + 0x88) + 0xC8), MEM64(t3 + 0x10));
            if (t4 == 0) goto L_218F564;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_218F57C;
            }
            t5 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t5 == 0) goto L_218F564;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_218F57C;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t6 == 0) {
                x0 = t6;
                goto L_218F57C;
            }
            MEM32(t6 + 0x18) = t4;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_218F57C;
            }
            t7 = Pixelfactor.IP.UI.ScrollList<object>.get_SelectedUIItem(this.ItemList);
            if (t7 == 0) {
                x0 = t7;
                goto L_218F57C;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(t7) + 0x188))(t7, MEM64(MEM64(t7) + 0x190), x2, x3, x4, x5, x6, x7);
            if (this.sourceUnit == 0) {
                x0 = this.sourceUnit;
                goto L_218F57C;
            }
            t9 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.sourceUnit);
            if (t9 == 0) {
                x0 = t9;
                goto L_218F57C;
            }
            this.lastCargoBayChangeTime = MEM32(t9 + 0x18);
            Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.RefreshSelectedItemInfo(this); // tail call
            return;
            L_218F554:
            return;
            L_218F564:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_218F57C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218F744 Offset: 0x218F744
        public void DeployCargo()
        {
            if ((*(0x3B0C1E0) & 1) != 0) {
                x19 = this;
                x21 = &slot("" /* string literal */);
                goto L_218F7C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<DeployableUnitCargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B0C1E0) = 1;
            x21 = &slot("" /* string literal */);
            L_218F7C8:
            local_8 = MEM64(x21);
            t1 = Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.CanDeployCargo(this, (sp + 8));
            if ((t1 & 1) == 0) goto L_218F990;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_218FA10;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t2 == 0) {
                x0 = t2;
                goto L_218FA10;
            }
            if (MEM64(t2 + 0x10) == 0) {
                x0 = t2;
                goto L_218FA10;
            }
            t3 = UnityEngine.Component.GetComponent<object>(MEM64(t2 + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t3;
                x21 = MEM64(t2 + 0x10);
                goto L_218F838;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t3;
            x21 = MEM64(t2 + 0x10);
            L_218F838:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_218F9F0;
            if (this.sourceUnit == 0) {
                x0 = this.sourceUnit;
                goto L_218FA10;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.sourceUnit) + 0x1B8))(this.sourceUnit, MEM64(MEM64(this.sourceUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.sourceUnit == 0) {
                x0 = this.sourceUnit;
                goto L_218FA10;
            }
            t6 = UnityEngine.Component.get_transform(this.sourceUnit);
            if (t6 == 0) {
                x0 = t6;
                goto L_218FA10;
            }
            t7 = UnityEngine.Transform.get_forward(t6);
            t8 = Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.GetDeployableRadius(t7, x21);
            if (this.sourceUnit == 0) goto L_218FA10;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f2;
                f11 = t8;
                f12 = f0;
                f13 = f1;
                f14 = f2;
                f8 = f0;
                f9 = f1;
                x21 = MEM64(this.sourceUnit + 0x20);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_218F8C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f2;
            f11 = t8;
            f12 = f0;
            f13 = f1;
            f14 = f2;
            f8 = f0;
            f9 = f1;
            x21 = MEM64(this.sourceUnit + 0x20);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_218F8C4:
            if (*(0x3B07B16) != 0) goto L_218F8E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_218F8E4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_218F8F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_218F8F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_218FA10;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f10 = (f10 + (f14 * 0x42480000));
                f8 = (f8 + (f12 * 0x42480000));
                f9 = (f9 + (f13 * 0x42480000));
                x22 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
                goto L_218F940;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f10 = (f10 + (f14 * 0x42480000));
            f8 = (f8 + (f12 * 0x42480000));
            f9 = (f9 + (f13 * 0x42480000));
            x22 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
            L_218F940:
            t9 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(x21, x22, 4, 0, x4);
            if (this.sourceUnit == 0) {
                x0 = t9;
                x2 = this.sourceUnit;
                goto L_218FA10;
            }
            if (x20 == 0) {
                x0 = t9;
                x2 = this.sourceUnit;
                goto L_218FA10;
            }
            Pixelfactor.IP.Engine.DeployableUnitCargoClass.DeployUnit(x20, MEM64(this.sourceUnit + 0x20), this.sourceUnit, 0);
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this);
            goto L_218F9F0;
            L_218F990:
            if (MEM64(x21) == 0) goto L_218F9F0;
            if (*(0x3B067FC) != 0) goto L_218F9B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_218F9B8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_218FA10;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), MEM64(x21), 1, 0, 1, 0, 0x202);
            L_218F9F0:
            return;
            L_218FA10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218FDE0 Offset: 0x218FDE0
        protected override void awake()
        {
            if ((*(0x3B0C1E1) & 1) != 0) {
                x19 = this;
                goto L_218FE88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<CargoBayItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.DeployCargo()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.EjectCargoSlider_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.EjectSelectedQuantity()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.ItemList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.ShowCargoInfo()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.ShowPrices()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            *(0x3B0C1E1) = 1;
            L_218FE88:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.EjectCargoSlider == 0) goto L_2190070;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_2190070;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.EjectCargoSlider_ValueChanged()));
            if (MEM64(this.EjectCargoSlider + 0x120) == 0) goto L_2190070;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.EjectCargoSlider + 0x120), x0);
            if (this.EjectButton == 0) goto L_2190070;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2190070;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.EjectSelectedQuantity()));
            if (MEM64(this.EjectButton + 0xF8) == 0) goto L_2190070;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EjectButton + 0xF8), x0);
            if (this.InfoButton == 0) goto L_2190070;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2190070;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.ShowCargoInfo()));
            if (MEM64(this.InfoButton + 0xF8) == 0) goto L_2190070;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.InfoButton + 0xF8), x0);
            if (this.PricesButton == 0) goto L_2190070;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2190070;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.ShowPrices()));
            if (MEM64(this.PricesButton + 0xF8) == 0) goto L_2190070;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PricesButton + 0xF8), x0);
            if (this.DeployButton == 0) goto L_2190070;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2190070;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.DeployCargo()));
            if (MEM64(this.DeployButton + 0xF8) == 0) goto L_2190070;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DeployButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<CargoBayItem>));
            if (x0 == 0) goto L_2190070;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.ItemList_SelectedItemChanged()));
            if (this.ItemList == 0) goto L_2190070;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.ItemList, x0); // tail call
            return;
            L_2190070:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2190074 Offset: 0x2190074
        protected override void onEnable()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onEnable(this);
            if (this.EjectCargoSlider == 0) {
                x0 = this.EjectCargoSlider;
                goto L_21900A4;
            }
            goto MEM64(MEM64(this.EjectCargoSlider) + 0x428); // indirect jump / switch
            L_21900A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21900A8 Offset: 0x21900A8
        protected override void refresh()
        {
            if ((*(0x3B0C1E2) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21900F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C1E2) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21900F8:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t1;
                goto L_2190128;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t1;
            L_2190128:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21902D0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.sourceUnit;
                goto L_2190150;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.sourceUnit;
            L_2190150:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21902D0;
            if (this.sourceUnit == 0) {
                x0 = this.sourceUnit;
                goto L_21902E8;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.sourceUnit);
            t5 = Pixelfactor.IP.UI.Screens.UIHelper.GetCargoItems(t4);
            if (this.ItemList == 0) {
                x0 = t5;
                goto L_21902E8;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.ItemList) + 0x1E8))(this.ItemList, t5, MEM64(MEM64(this.ItemList) + 0x1F0), x3, x4, x5, x6, x7);
            if (this.sourceUnit == 0) {
                x0 = this.sourceUnit;
                goto L_21902E8;
            }
            t7 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.sourceUnit);
            if (this.CargoUsageSlider == 0) {
                x0 = t7;
                goto L_21902E8;
            }
            Pixelfactor.IP.UI.CargoUsageSlider.RefreshFromCargoBayComponent(this.CargoUsageSlider, t7);
            Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.RefreshSelectedItemInfo(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = this.UnitNameText;
                x21 = this.sourceUnit;
                goto L_21901E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = this.UnitNameText;
            x21 = this.sourceUnit;
            L_21901E8:
            t8 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x21, 0);
            if (x20 == 0) {
                x0 = t8;
                goto L_21902E8;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t8, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.sourceUnit == 0) {
                x0 = this.sourceUnit;
                goto L_21902E8;
            }
            t10 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.sourceUnit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t10;
                goto L_219023C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t10;
            L_219023C:
            t11 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t11 & 1) == 0) goto L_219026C;
            if (this.sourceUnit == 0) {
                x0 = this.sourceUnit;
                goto L_21902E8;
            }
            t12 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.sourceUnit);
            if (t12 == 0) {
                x0 = t12;
                goto L_21902E8;
            }
            this.lastCargoBayChangeTime = MEM32(t12 + 0x18);
            L_219026C:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_21902E8;
            }
            t13 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t13 == 0) {
                x0 = t13;
                x20 = this.PricesButton;
                goto L_21902E0;
            }
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_21902E8;
            }
            t14 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t14 == 0) {
                x0 = t14;
                goto L_21902E8;
            }
            if (MEM64(t14 + 0x10) == 0) {
                x0 = t14;
                goto L_21902E8;
            }
            if (this.PricesButton == 0) {
                x0 = t14;
                x1 = (MEM8(MEM64(t14 + 0x10) + 0x25) == 0 ? 1 : 0);
                goto L_21902E8;
            }
            x20 = this.PricesButton;
            L_21902B8:
            UnityEngine.UI.Selectable.set_interactable(x20, (MEM8(MEM64(t14 + 0x10) + 0x25) == 0 ? 1 : 0)); // tail call
            return;
            L_21902D0:
            return;
            L_21902E0:
            if (x20 != 0) goto L_21902B8;
            x1 = 0;
            L_21902E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21902EC Offset: 0x21902EC
        protected override void update()
        {
            if ((*(0x3B0C1E3) & 1) != 0) {
                x19 = this;
                goto L_2190324;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Lost contact with target" /* string literal */);
            *(0x3B0C1E3) = 1;
            L_2190324:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (this.NavigateBackWhenUnitInvaild == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2190460;
            }
            t1 = Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.UnitsInvalid(this);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2190460;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2190374;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2190374:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2190460;
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_2190508;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t4);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t5;
                goto L_21903B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t5;
            L_21903B8:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_219044C;
            t7 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_2190508;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t7);
            if (t8 == 0) {
                x0 = t8;
                goto L_2190508;
            }
            if (MEM8(t8 + 0x30) == 0) goto L_219044C;
            if (*(0x3B067FC) != 0) {
                x0 = t8;
                goto L_2190410;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_2190410:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_2190508;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_2190508;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), "Lost contact with target" /* string literal */, 0, 0);
            L_219044C:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
            L_2190460:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.sourceUnit;
                goto L_2190474;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.sourceUnit;
            L_2190474:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_21904FC;
            if (this.sourceUnit == 0) {
                x0 = this.sourceUnit;
                goto L_2190508;
            }
            t10 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.sourceUnit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t10;
                goto L_21904B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t10;
            L_21904B0:
            t11 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t11 & 1) == 0) goto L_21904FC;
            if (this.sourceUnit == 0) {
                x0 = this.sourceUnit;
                goto L_2190508;
            }
            t12 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.sourceUnit);
            if (t12 == 0) {
                x0 = t12;
                goto L_2190508;
            }
            if (MEM32(t12 + 0x18) <= this.lastCargoBayChangeTime) goto L_21904FC;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_21904FC:
            return;
            L_2190508:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219050C Offset: 0x219050C
        private bool UnitsInvalid()
        {
            if ((*(0x3B0C1E4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2190540;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C1E4) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2190540:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.sourceUnit;
                goto L_2190554;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.sourceUnit;
            L_2190554:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2190570;
            }
            x0 = 1;
            goto L_2190584;
            L_2190570:
            if (this.sourceUnit == 0) goto L_2190590;
            x0 = (MEM8(this.sourceUnit + 0x30) == 0 ? 1 : 0);
            L_2190584:
            return x0;
            L_2190590:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2190594 Offset: 0x2190594
        private void ItemList_SelectedItemChanged(ScrollList<CargoBayItem> sender, CargoBayItem oldItem, CargoBayItem newItem)
        {
            Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.RefreshSelectedItemInfo(this); // tail call
            return;
        }

        // RVA: 0x218F580 Offset: 0x218F580
        private void RefreshSelectedItemInfo()
        {
            if ((*(0x3B0C1E5) & 1) != 0) {
                x19 = this;
                goto L_218F5B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0C1E5) = 1;
            L_218F5B0:
            if (this.InfoRoot == 0) {
                x0 = this.InfoRoot;
                goto L_218F740;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.InfoRoot);
            if (this.ItemList == 0) {
                x0 = t1;
                goto L_218F740;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t2;
                goto L_218F740;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 != 0 ? 1 : 0));
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_218F740;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t3 == 0) {
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
                goto L_218F6C0;
            }
            t4 = Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.IsSelectedItemDeployable(this);
            if (this.DeployButton == 0) {
                x0 = t4;
                goto L_218F740;
            }
            UnityEngine.UI.Selectable.set_interactable(this.DeployButton, (t4 & 1));
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_218F740;
            }
            t5 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t5 == 0) {
                x0 = t5;
                goto L_218F740;
            }
            if (MEM64(t5 + 0x10) == 0) {
                x0 = t5;
                goto L_218F740;
            }
            if (this.SelectedLabel == 0) {
                x0 = t5;
                goto L_218F740;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.SelectedLabel) + 0x5E8))(this.SelectedLabel, MEM64(MEM64(t5 + 0x10) + 0x30), MEM64(MEM64(this.SelectedLabel) + 0x5F0), x3, x4, x5, x6, x7);
            t7 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_218F740;
            }
            if (this.ItemList == 0) {
                x0 = t7;
                goto L_218F740;
            }
            t8 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t8 == 0) {
                x0 = t8;
                goto L_218F740;
            }
            if (MEM64(t7 + 0x210) == 0) {
                x0 = t8;
                goto L_218F740;
            }
            t9 = Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(t7 + 0x210), MEM64(t8 + 0x10));
            if (this.CargoIconImage == 0) {
                x0 = t9;
                goto L_218F740;
            }
            UnityEngine.UI.Image.set_sprite(this.CargoIconImage, t9);
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            L_218F6C0:
            if (this.EjectCargoRoot == 0) {
                x0 = this.EjectCargoRoot;
                goto L_218F740;
            }
            t10 = UnityEngine.GameObject.get_gameObject(this.EjectCargoRoot);
            if (this.ItemList == 0) {
                x0 = t10;
                goto L_218F740;
            }
            t11 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t11 == 0) {
                x0 = t11;
                x20 = t10;
                goto L_218F6F4;
            }
            t12 = Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.CanEjectCargo(this);
            x0 = t12;
            x20 = t10;
            L_218F6F4:
            if (x20 == 0) goto L_218F740;
            UnityEngine.GameObject.SetActive(x20, (x0 & 1));
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_218F740;
            }
            t13 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t13 == 0) goto L_218F730;
            Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.RefreshEjectQuantity(this); // tail call
            return;
            L_218F730:
            return;
            L_218F740:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2190730 Offset: 0x2190730
        private void ShowPrices()
        {
            if ((*(0x3B0C1E6) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_219075C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0C1E6) = 1;
            L_219075C:
            if (*(0x3B067FC) != 0) goto L_219077C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_219077C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21907CC;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_21907CC;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_21907CC;
            }
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoPricesScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(t1 + 0x10)); // tail call
            return;
            L_21907CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21907D0 Offset: 0x21907D0
        private void ShowCargoInfo()
        {
            if ((*(0x3B0C1E7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21907FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0C1E7) = 1;
            L_21907FC:
            if (*(0x3B067FC) != 0) goto L_219081C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_219081C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_219086C;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_219086C;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_219086C;
            }
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(t1 + 0x10)); // tail call
            return;
            L_219086C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2190870 Offset: 0x2190870
        private void EjectCargoSlider_ValueChanged(float delta)
        {
            if ((*(0x3B0C1E8) & 1) != 0) {
                x1 = delta;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21908A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C1E8) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21908A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.sourceUnit;
                goto L_21908B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.sourceUnit;
            L_21908B8:
            t1 = UnityEngine.Object.op_Implicit(x20);
            if ((t1 & 1) == 0) goto L_21908D8;
            Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.RefreshEjectQuantity(this); // tail call
            return;
            L_21908D8:
            return;
        }

        // RVA: 0x2190598 Offset: 0x2190598
        public bool IsSelectedItemDeployable()
        {
            if ((*(0x3B0C1E9) & 1) != 0) {
                x19 = this;
                goto L_21905DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<DeployableUnitCargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            *(0x3B0C1E9) = 1;
            L_21905DC:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_2190648;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_2190648;
            }
            if (MEM64(t1 + 0x10) == 0) {
                x0 = MEM64(t1 + 0x10);
                goto L_2190648;
            }
            t2 = UnityEngine.Component.GetComponent<object>(MEM64(t1 + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                goto L_2190630;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            L_2190630:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_2190648:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218FD2C Offset: 0x218FD2C
        private float GetDeployableRadius(CargoClass cargoClass)
        {
            if ((*(0x3B0C1EA) & 1) != 0) {
                x0 = this;
                x1 = cargoClass;
                x19 = cargoClass;
                goto L_218FD64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C1EA) = 1;
            L_218FD64:
            if (cargoClass == 0) goto L_218FDDC;
            if (MEM64(cargoClass + 0x58) == 0) {
                x0 = MEM64(cargoClass + 0x58);
                goto L_218FDDC;
            }
            t1 = UnityEngine.GameObject.GetComponent<object>(MEM64(cargoClass + 0x58));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_218FDA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_218FDA0:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_218FDD0;
            }
            if (x19 == 0) {
                x0 = t2;
                goto L_218FDDC;
            }
            if (MEM64(x19 + 0xE0) == 0) {
                x0 = t2;
                goto L_218FDDC;
            }
            if (MEM64(MEM64(x19 + 0xE0) + 0x40) == 0) {
                x0 = t2;
                goto L_218FDDC;
            }
            x0 = t2;
            L_218FDD0:
            return x0;
            L_218FDDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218FA14 Offset: 0x218FA14
        private bool CanDeployCargo(out string msg)
        {
            if ((*(0x3B0C1EB) & 1) != 0) {
                x19 = msg;
                x20 = this;
                goto L_218FAB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<DeployableUnitCargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot deploy while cloaked" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot deploy - too close to \"{0}\"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot deploy while docked" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot deploy - too close to objects" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Trade station can only be built in a Planet sector" /* string literal */);
            *(0x3B0C1EB) = 1;
            L_218FAB8:
            local_8 = 0;
            MEM64(msg) = 0;
            IL2CPP_WRITE_BARRIER(msg, 0);
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_218FD28;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_218FD28;
            }
            if (MEM64(t1 + 0x10) == 0) {
                x0 = MEM64(t1 + 0x10);
                goto L_218FD28;
            }
            t2 = UnityEngine.Component.GetComponent<object>(MEM64(t1 + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t2;
                x23 = &slot(typeof(UnityEngine.Object));
                x24 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
                goto L_218FB20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t2;
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.get_FirstSelectedItem()));
            L_218FB20:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_218FC7C;
            if (this.sourceUnit == 0) {
                x0 = this.sourceUnit;
                goto L_218FD28;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_IsDocked(this.sourceUnit);
            if ((t4 & 1) == 0) goto L_218FB54;
            x8 = &slot("Cannot deploy while docked" /* string literal */);
            goto L_218FC68;
            L_218FB54:
            if (this.sourceUnit == 0) {
                x0 = this.sourceUnit;
                goto L_218FD28;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_IsFullyDecloaked(this.sourceUnit);
            if ((t5 & 1) == 0) goto L_218FC60;
            local_8 = 0;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_218FD28;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t6 == 0) {
                x0 = t6;
                goto L_218FD28;
            }
            if (MEM64(t6 + 0x10) == 0) {
                x0 = t6;
                goto L_218FD28;
            }
            if (MEM64(MEM64(t6 + 0x10) + 0x58) == 0) {
                x0 = MEM64(MEM64(t6 + 0x10) + 0x58);
                goto L_218FD28;
            }
            t7 = UnityEngine.GameObject.GetComponent<object>(MEM64(MEM64(t6 + 0x10) + 0x58));
            if (this.ItemList == 0) {
                x0 = t7;
                goto L_218FD28;
            }
            t8 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t8 == 0) {
                x0 = t8;
                goto L_218FD28;
            }
            Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.GetDeployableRadius(t8, MEM64(t8 + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = t7;
                goto L_218FBD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = t7;
            L_218FBD4:
            t9 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t9 & 1) == 0) goto L_218FC24;
            if (x22 == 0) {
                x0 = t9;
                goto L_218FD28;
            }
            if (MEM64(x22 + 0xE0) == 0) {
                x0 = t9;
                goto L_218FD28;
            }
            if (MEM32(MEM64(x22 + 0xE0) + 0xE0) != 2) goto L_218FC24;
            if (MEM32(MEM64(x22 + 0xE0) + 0x38) != 2) goto L_218FC24;
            if (this.sourceUnit == 0) {
                x0 = t9;
                goto L_218FD28;
            }
            if (MEM64(this.sourceUnit + 0x20) == 0) {
                x0 = t9;
                goto L_218FD28;
            }
            if (MEM8(MEM64(this.sourceUnit + 0x20) + 0x118) == 0) goto L_218FD1C;
            L_218FC24:
            if (this.sourceUnit == 0) {
                x0 = this.sourceUnit;
                goto L_218FD28;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(this.sourceUnit) + 0x1B8))(this.sourceUnit, MEM64(MEM64(this.sourceUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t10;
                goto L_218FD28;
            }
            t11 = Pixelfactor.IP.Engine.DeployableUnitCargoClass.CanDeploy(x21, MEM64(this.sourceUnit + 0x20), (sp + 8), 0);
            if ((t11 & 1) == 0) goto L_218FC94;
            x0 = 1;
            goto L_218FC80;
            L_218FC60:
            x8 = &slot("Cannot deploy while cloaked" /* string literal */);
            L_218FC68:
            MEM64(msg) = MEM64(x8);
            x1 = MEM64(x8);
            L_218FC74:
            IL2CPP_WRITE_BARRIER(msg, x1);
            L_218FC7C:
            x0 = 0;
            L_218FC80:
            return x0;
            L_218FC94:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this.sourceUnit + 0x20);
                goto L_218FCA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this.sourceUnit + 0x20);
            L_218FCA8:
            t12 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t12 & 1) == 0) goto L_218FD10;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = &slot("Cannot deploy - too close to \"{0}\"" /* string literal */);
                goto L_218FCE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = &slot("Cannot deploy - too close to \"{0}\"" /* string literal */);
            L_218FCE0:
            t13 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x20, 0);
            t14 = System.String.Format(MEM64(x21), t13);
            MEM64(msg) = t14;
            x1 = t14;
            goto L_218FC74;
            L_218FD10:
            x8 = &slot("Cannot deploy - too close to objects" /* string literal */);
            goto L_218FC68;
            L_218FD1C:
            x8 = &slot("Trade station can only be built in a Planet sector" /* string literal */);
            goto L_218FC68;
            L_218FD28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219064C Offset: 0x219064C
        private bool CanEjectCargo()
        {
            if (this.sourceUnit == 0) {
                x0 = this.sourceUnit;
                goto L_21906A0;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_IsDocked(this.sourceUnit);
            if ((t1 & 1) == 0) goto L_2190694;
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_21906A0;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_21906A0;
            }
            x0 = (MEM8(t3 + 0x3B8) != 0 ? 1 : 0);
            goto L_2190698;
            L_2190694:
            x0 = 1;
            L_2190698:
            return x0;
            L_21906A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21906A4 Offset: 0x21906A4
        private void RefreshEjectQuantity()
        {
            if ((*(0x3B0C1EC) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_21906D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0C1EC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_21906D8:
            t1 = Pixelfactor.IP.UI.Screens.UnitCargo.UnitCargoScreen.GetEjectCargoQuantity(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.EjectCargoQuantityLabel;
                x20 = t1;
                goto L_21906FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.EjectCargoQuantityLabel;
            x20 = t1;
            L_21906FC:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(x20);
            if (x19 == 0) {
                x0 = t2;
                goto L_219072C;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_219072C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21908E4 Offset: 0x21908E4
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
