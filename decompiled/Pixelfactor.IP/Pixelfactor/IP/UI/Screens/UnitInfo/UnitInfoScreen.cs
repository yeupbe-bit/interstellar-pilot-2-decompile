// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UnitInfo
// TypeDefIndex: 402
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UnitInfo
{
    public class UnitInfoScreen : ScreenBase
    {
        // ---- Fields ----
        private const string NoDescriptionText = "No information available";
        public Toggle HangarButton; // 0xA8
        public Toggle BaysButton; // 0xB0
        public Toggle ShowCargoButton; // 0xB8
        public ShipInfoBaysListUI BaysListUI; // 0xC0
        public HangarBayList HangarBaysList; // 0xC8
        public CargoFactoryProfileItemListUI CargoFactoryProfileList; // 0xD0
        public GameObject ComponentBaysRoot; // 0xD8
        public GameObject HangarBaysRoot; // 0xE0
        public GameObject CargoRoot; // 0xE8
        public GameObject FactoryRoot; // 0xF0
        public Text ClassLabel; // 0xF8
        public Toggle DescriptionButton; // 0x100
        public Toggle FactoryToggle; // 0x108
        public Text DescriptionLabel; // 0x110
        public GameObject DescriptionRoot; // 0x118
        public Text ManufacturerLabel; // 0x120
        private PanelMode panelMode; // 0x128
        public ActiveUnitPreviewerUI Previewer; // 0x130
        public Image ShipImage; // 0x138
        public Text ShipNameLabel; // 0x140
        public ShipStatsGenerator ShipStatsGenerator; // 0x148
        public bool ShowingStats; // 0x150
        public Toggle StatsButton; // 0x158
        public GameObject StatsRoot; // 0x160
        public Unit Unit; // 0x168
        public ShipCargoItemList CargoItemList; // 0x170

        // ---- Methods ----

        // RVA: 0x2187E40 Offset: 0x2187E40
        public UnitClass get_UnitClass()
        {
            if ((*(0x3B0C19A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2187E74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C19A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2187E74:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_2187E88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Unit;
            L_2187E88:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_2187EB0;
            }
            if (this.Unit == 0) {
                x0 = 0;
                goto L_2187EBC;
            }
            x0 = MEM64(this.Unit + 0xE0);
            L_2187EB0:
            return x0;
            L_2187EBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2187EC0 Offset: 0x2187EC0
        protected override void awake()
        {
            if ((*(0x3B0C19B) & 1) != 0) {
                x19 = this;
                goto L_2187F44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.FactoryToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.ShowBaysToggleChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.ShowCargoButtonToggleChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.ShowDescriptionToggleChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.ShowHangarBaysToggleChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.ShowStatsToggleChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0C19B) = 1;
            L_2187F44:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.BaysButton == 0) goto L_218811C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_218811C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.ShowBaysToggleChanged()));
            if (MEM64(this.BaysButton + 0x110) == 0) goto L_218811C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.BaysButton + 0x110), x0);
            if (this.DescriptionButton == 0) goto L_218811C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_218811C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.ShowDescriptionToggleChanged()));
            if (MEM64(this.DescriptionButton + 0x110) == 0) goto L_218811C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.DescriptionButton + 0x110), x0);
            if (this.StatsButton == 0) goto L_218811C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_218811C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.ShowStatsToggleChanged()));
            if (MEM64(this.StatsButton + 0x110) == 0) goto L_218811C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.StatsButton + 0x110), x0);
            if (this.ShowCargoButton == 0) goto L_218811C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_218811C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.ShowCargoButtonToggleChanged()));
            if (MEM64(this.ShowCargoButton + 0x110) == 0) goto L_218811C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowCargoButton + 0x110), x0);
            if (this.HangarButton == 0) goto L_218811C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_218811C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.ShowHangarBaysToggleChanged()));
            if (MEM64(this.HangarButton + 0x110) == 0) goto L_218811C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.HangarButton + 0x110), x0);
            if (this.FactoryToggle == 0) goto L_218811C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_218811C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.FactoryToggleValueChanged()));
            if (MEM64(this.FactoryToggle + 0x110) == 0) goto L_218811C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.FactoryToggle + 0x110), x0); // tail call
            return;
            L_218811C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2188120 Offset: 0x2188120
        protected override void start()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.start(this);
        }

        // RVA: 0x21881F4 Offset: 0x21881F4
        protected override void refresh()
        {
            if ((*(0x3B0C19C) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2188244;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitHangar>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C19C) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2188244:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_2188264;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.Unit;
            L_2188264:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2188380;
            if (this.BaysButton == 0) {
                x0 = this.BaysButton;
                goto L_2188588;
            }
            t2 = UnityEngine.Component.get_gameObject(this.BaysButton);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = t2;
                x21 = this.Unit;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_21882AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = t2;
            x21 = this.Unit;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21882AC:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(x21);
            if (x20 == 0) {
                x0 = t3;
                goto L_2188588;
            }
            UnityEngine.GameObject.SetActive(x20, (t3 & 1));
            if (this.StatsButton == 0) {
                x0 = this.StatsButton;
                goto L_2188588;
            }
            t4 = UnityEngine.Component.get_gameObject(this.StatsButton);
            t5 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(this.Unit);
            if (t4 == 0) {
                x0 = t5;
                goto L_2188588;
            }
            UnityEngine.GameObject.SetActive(t4, (t5 & 1));
            t6 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(this.Unit);
            if ((t6 & 1) == 0) goto L_218831C;
            Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.RefreshStats(this);
            L_218831C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_2188330;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.Unit;
            L_2188330:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(x20);
            t8 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.get_UnitClass(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_2188588;
            }
            if ((t7 & 1) == 0) {
                x0 = t8;
                x20 = this.ShipNameLabel;
                goto L_21883B8;
            }
            t9 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(t8, 0);
            if (this.ShipNameLabel == 0) {
                x0 = t9;
                goto L_2188588;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(this.ShipNameLabel) + 0x5E8))(this.ShipNameLabel, t9, MEM64(MEM64(this.ShipNameLabel) + 0x5F0), x3, x4, x5, x6, x7);
            goto L_21883DC;
            L_2188380:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.Previewer;
                goto L_2188394;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.Previewer;
            L_2188394:
            t11 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t11 & 1) == 0) goto L_218847C;
            if (this.Previewer == 0) {
                x0 = this.Previewer;
                goto L_2188588;
            }
            x0 = this.Previewer;
            x1 = 0;
            goto L_2188474;
            L_21883B8:
            if (MEM64(x0 + 0xC8) == 0) goto L_2188588;
            if (x20 == 0) goto L_2188588;
            t12 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, MEM64(MEM64(x0 + 0xC8) + 0x28), MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            L_21883DC:
            t13 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.get_UnitClass(this);
            if (t13 == 0) {
                x0 = t13;
                goto L_2188588;
            }
            t14 = System.String.IsNullOrEmpty(MEM64(t13 + 0x80));
            Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.UpdateManufacturerLabel(this);
            Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.UpdateDescription(this, ((-t14) & 1));
            t15 = Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetUnitClassification(this.Unit);
            if (this.ClassLabel == 0) {
                x0 = t15;
                goto L_2188588;
            }
            t16 = INDIRECT_CALL(MEM64(MEM64(this.ClassLabel) + 0x5E8))(this.ClassLabel, t15, MEM64(MEM64(this.ClassLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.Previewer;
                goto L_218844C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.Previewer;
            L_218844C:
            t17 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t17 & 1) == 0) goto L_218847C;
            if (this.Unit == 0) {
                x0 = t17;
                goto L_2188588;
            }
            if (this.Previewer == 0) {
                x0 = this.Previewer;
                goto L_2188588;
            }
            x0 = this.Previewer;
            x1 = MEM64(this.Unit + 0xE0);
            L_2188474:
            Pixelfactor.IP.UI.ActiveUnitPreviewerUI.ChangeUnitClass(x0, x1);
            L_218847C:
            Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.UpdateShipSprite(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_2188498;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.Unit;
            L_2188498:
            t18 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t18 & 1) == 0) goto L_2188578;
            Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.RefreshComponentBaysList(this);
            if (this.HangarButton == 0) {
                x0 = this.HangarButton;
                goto L_2188588;
            }
            t19 = UnityEngine.Component.get_gameObject(this.HangarButton);
            if (this.Unit == 0) {
                x0 = t19;
                goto L_2188588;
            }
            t20 = UnityEngine.Component.GetComponent<object>(this.Unit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t19;
                x21 = t20;
                goto L_21884FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t19;
            x21 = t20;
            L_21884FC:
            t21 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t21;
                goto L_2188588;
            }
            UnityEngine.GameObject.SetActive(x20, (t21 & 1));
            if (this.FactoryToggle == 0) {
                x0 = this.FactoryToggle;
                goto L_2188588;
            }
            t22 = UnityEngine.Component.get_gameObject(this.FactoryToggle);
            t23 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.GetValidCargoFactoryProfile(this);
            t24 = UnityEngine.Object.op_Inequality(t23, 0);
            if (t22 == 0) {
                x0 = t24;
                goto L_2188588;
            }
            UnityEngine.GameObject.SetActive(t22, (t24 & 1));
            Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.RefreshHangarBayList(this);
            Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.RefreshCargoFactoryList(this); // tail call
            return;
            L_2188578:
            return;
            L_2188588:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2188B60 Offset: 0x2188B60
        private CargoFactoryProfile GetValidCargoFactoryProfile()
        {
            if ((*(0x3B0C19D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2188BAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitCargoFactory>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C19D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2188BAC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_2188BC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Unit;
            L_2188BC0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_2188C4C;
            }
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_2188C58;
            }
            t2 = UnityEngine.Component.GetComponent<object>(this.Unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t2;
                goto L_2188C0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t2;
            L_2188C0C:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = 0;
                goto L_2188C4C;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_2188C58;
            }
            if (MEM64(x19 + 0x48) == 0) {
                x0 = 0;
                goto L_2188C58;
            }
            if (MEM32(MEM64(x19 + 0x48) + 0x18) < 1) goto L_2188C48;
            x0 = MEM64(x19 + 0x28);
            goto L_2188C4C;
            L_2188C48:
            x0 = 0;
            L_2188C4C:
            return x0;
            L_2188C58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2188E4C Offset: 0x2188E4C
        private ComponentBay[] GetUnitComponentBays(Unit unit)
        {
            if ((*(0x3B0C19E) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                goto L_2188E9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ComponentBay[]));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.ToArray()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C19E) = 1;
            L_2188E9C:
            if (unit == 0) goto L_2188F64;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0xA0);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2188EBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0xA0);
            x21 = &slot(typeof(UnityEngine.Object));
            L_2188EBC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2188F20;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                goto L_2188EE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(unit + 0x88);
            L_2188EE4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2188F48;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t2;
                goto L_2188F64;
            }
            if (MEM64(MEM64(unit + 0x88) + 0xB8) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0xB8);
                goto L_2188F64;
            }
            return System.Collections.Generic.List<object>.ToArray(MEM64(MEM64(unit + 0x88) + 0xB8)); // tail call
            L_2188F20:
            t3 = UnityEngine.Component.get_transform(unit);
            if (t3 == 0) {
                x0 = t3;
                goto L_2188F64;
            }
            return UnityEngine.Component.GetComponentsInChildren<object>(t3); // tail call
            L_2188F48:
            il2cpp_helper_0xB0E9F0(typeof(Pixelfactor.IP.Engine.UnitComponents.ComponentBay[])); // tail call
            return x0;
            L_2188F64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2188F68 Offset: 0x2188F68
        public IEnumerable<UnitHangarBay> GetUnitHangarBays(Unit unit)
        {
            if ((*(0x3B0C19F) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x21 = &slot(typeof(System.Collections.Generic.List<UnitHangarBay>));
                goto L_2188FB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitHangarBay>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.TransformExtensions.AddComponentsInChildrenToList<UnitHangarBay>()));
            *(0x3B0C19F) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<UnitHangarBay>));
            L_2188FB4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2189008;
            System.Collections.Generic.List<object>.ctor(x0);
            if (unit == 0) goto L_2189008;
            t1 = UnityEngine.Component.get_transform(unit);
            Pixelfactor.IP.TransformExtensions.AddComponentsInChildrenToList<object>(t1, x0);
            return x0;
            L_2189008:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2188D8C Offset: 0x2188D8C
        private void RefreshCargoFactoryList()
        {
            if ((*(0x3B0C1A0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2188DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoFactoryProfileItem>.ClearActiveItems()));
            *(0x3B0C1A0) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2188DCC:
            t1 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.GetValidCargoFactoryProfile(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_2188DEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_2188DEC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x8 = this.CargoFactoryProfileList;
                goto L_2188E28;
            }
            if (x20 == 0) {
                x0 = t2;
                goto L_2188E48;
            }
            if (this.CargoFactoryProfileList == 0) {
                x0 = t2;
                goto L_2188E48;
            }
            goto MEM64(MEM64(this.CargoFactoryProfileList) + 0x1E8); // indirect jump / switch
            L_2188E28:
            if (x8 == 0) goto L_2188E48;
            Pixelfactor.IP.UI.ScrollList<object>.ClearActiveItems(x8); // tail call
            return;
            L_2188E48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218888C Offset: 0x218888C
        private void RefreshComponentBaysList()
        {
            if ((*(0x3B0C1A1) & 1) != 0) {
                x0 = this;
                x19 = this;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.<>c));
                goto L_218893C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<ComponentBay, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<ComponentBay, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentBay, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentBay, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentBay, string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.<>c.<RefreshComponentBaysList>b__36_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.<>c.<RefreshComponentBaysList>b__36_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.<>c.<RefreshComponentBaysList>b__36_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.<>c));
            *(0x3B0C1A1) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.<>c));
            L_218893C:
            t1 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.GetUnitComponentBays(x0, this.Unit);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                x8 = MEM64(x23);
                goto L_2188960;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            x8 = MEM64(x23);
            L_2188960:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_21889CC;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ComponentBay, bool>));
                goto L_2188988;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<ComponentBay, bool>));
            x8 = MEM64(x23);
            L_2188988:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2188B5C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.<>c.<RefreshComponentBaysList>b__36_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_21889CC:
            t2 = System.Linq.Enumerable.Where<object>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t2;
                x8 = MEM64(x23);
                goto L_2188A00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t2;
            x8 = MEM64(x23);
            L_2188A00:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_2188A6C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ComponentBay, int>));
                goto L_2188A28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<ComponentBay, int>));
            x8 = MEM64(x23);
            L_2188A28:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2188B5C;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.<>c.<RefreshComponentBaysList>b__36_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_2188A6C:
            t3 = System.Linq.Enumerable.OrderBy<object, int>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                x8 = MEM64(x23);
                goto L_2188AA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            x8 = MEM64(x23);
            L_2188AA0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_2188B0C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ComponentBay, string>));
                goto L_2188AC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<ComponentBay, string>));
            x8 = MEM64(x23);
            L_2188AC8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2188B5C;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.<>c.<RefreshComponentBaysList>b__36_2()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_2188B0C:
            t4 = System.Linq.Enumerable.ThenBy<object, object>(x20, x21);
            t5 = System.Linq.Enumerable.ToArray<object>(t4);
            if (this.BaysListUI == 0) {
                x0 = t5;
                goto L_2188B5C;
            }
            goto MEM64(MEM64(this.BaysListUI) + 0x1E8); // indirect jump / switch
            L_2188B5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2188C5C Offset: 0x2188C5C
        private void RefreshHangarBayList()
        {
            if ((*(0x3B0C1A2) & 1) != 0) {
                x0 = this;
                x19 = this;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.<>c));
                goto L_2188CB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<UnitHangarBay, ShipHullType>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitHangarBay, ShipHullType>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.<>c.<RefreshHangarBayList>b__37_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.<>c));
            *(0x3B0C1A2) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.<>c));
            L_2188CB8:
            t1 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.GetUnitHangarBays(x0, this.Unit);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                x8 = MEM64(x23);
                goto L_2188CDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            x8 = MEM64(x23);
            L_2188CDC:
            if (MEM64(MEM64(x8 + 0xB8) + 0x20) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x20);
                goto L_2188D48;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<UnitHangarBay, ShipHullType>));
                goto L_2188D04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<UnitHangarBay, ShipHullType>));
            x8 = MEM64(x23);
            L_2188D04:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2188D88;
            System.Func<object, Int32Enum>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.<>c.<RefreshHangarBayList>b__37_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x20), x0);
            x21 = x0;
            L_2188D48:
            t2 = System.Linq.Enumerable.OrderByDescending<object, Int32Enum>(x20, x21);
            if (this.HangarBaysList == 0) {
                x0 = t2;
                goto L_2188D88;
            }
            goto MEM64(MEM64(this.HangarBaysList) + 0x1E8); // indirect jump / switch
            L_2188D88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218900C Offset: 0x218900C
        protected override void onEnable()
        {
            if ((*(0x3B0C1A3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2189040;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C1A3) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2189040:
            Pixelfactor.IP.UI.Screens.ScreenBase.onEnable(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Previewer;
                goto L_2189060;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Previewer;
            L_2189060:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_218909C;
            t2 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.get_UnitClass(this);
            if (this.Previewer == 0) {
                x0 = t2;
                goto L_21890A8;
            }
            Pixelfactor.IP.UI.ActiveUnitPreviewerUI.ChangeUnitClass(this.Previewer, t2); // tail call
            return;
            L_218909C:
            return;
            L_21890A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21890AC Offset: 0x21890AC
        protected override void onDisable()
        {
            if ((*(0x3B0C1A4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21890E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C1A4) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21890E0:
            Pixelfactor.IP.UI.Screens.ScreenBase.onDisable(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Previewer;
                goto L_2189100;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Previewer;
            L_2189100:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2189130;
            if (this.Previewer == 0) {
                x0 = this.Previewer;
                goto L_218913C;
            }
            Pixelfactor.IP.UI.ActiveUnitPreviewerUI.ChangeUnitClass(this.Previewer, 0); // tail call
            return;
            L_2189130:
            return;
            L_218913C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2189140 Offset: 0x2189140
        private void ShowCargoButtonToggleChanged(bool value)
        {
            if ((value & 1) == 0) goto L_2189150;
            this.panelMode = 3;
            Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.UpdatePanelVisibility(this); // tail call
            return;
            L_2189150:
            return;
        }

        // RVA: 0x2189154 Offset: 0x2189154
        private void ShowStatsToggleChanged(bool value)
        {
            if ((value & 1) == 0) goto L_2189164;
            this.panelMode = 2;
            Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.UpdatePanelVisibility(this); // tail call
            return;
            L_2189164:
            return;
        }

        // RVA: 0x2189168 Offset: 0x2189168
        private void FactoryToggleValueChanged(bool value)
        {
            if ((value & 1) == 0) goto L_2189178;
            this.panelMode = 5;
            Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.UpdatePanelVisibility(this); // tail call
            return;
            L_2189178:
            return;
        }

        // RVA: 0x218917C Offset: 0x218917C
        private void ShowHangarBaysToggleChanged(bool value)
        {
            if ((value & 1) == 0) goto L_218918C;
            this.panelMode = 4;
            Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.UpdatePanelVisibility(this); // tail call
            return;
            L_218918C:
            return;
        }

        // RVA: 0x2189190 Offset: 0x2189190
        private void ShowDescriptionToggleChanged(bool value)
        {
            if ((value & 1) == 0) goto L_218919C;
            this.panelMode = 0;
            Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.UpdatePanelVisibility(this); // tail call
            return;
            L_218919C:
            return;
        }

        // RVA: 0x21891A0 Offset: 0x21891A0
        private void ShowBaysToggleChanged(bool value)
        {
            if ((value & 1) == 0) goto L_21891B0;
            this.panelMode = 1;
            Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.UpdatePanelVisibility(this); // tail call
            return;
            L_21891B0:
            return;
        }

        // RVA: 0x218813C Offset: 0x218813C
        private void UpdatePanelVisibility()
        {
            if (this.StatsRoot == 0) {
                x0 = this.StatsRoot;
                goto L_21881F0;
            }
            UnityEngine.GameObject.SetActive(this.StatsRoot, (this.panelMode == 2 ? 1 : 0));
            if (this.DescriptionRoot == 0) {
                x0 = this.DescriptionRoot;
                goto L_21881F0;
            }
            UnityEngine.GameObject.SetActive(this.DescriptionRoot, (this.panelMode == 0 ? 1 : 0));
            if (this.ComponentBaysRoot == 0) {
                x0 = this.ComponentBaysRoot;
                goto L_21881F0;
            }
            UnityEngine.GameObject.SetActive(this.ComponentBaysRoot, (this.panelMode == 1 ? 1 : 0));
            if (this.CargoRoot == 0) {
                x0 = this.CargoRoot;
                goto L_21881F0;
            }
            UnityEngine.GameObject.SetActive(this.CargoRoot, (this.panelMode == 3 ? 1 : 0));
            if (this.HangarBaysRoot == 0) {
                x0 = this.HangarBaysRoot;
                goto L_21881F0;
            }
            UnityEngine.GameObject.SetActive(this.HangarBaysRoot, (this.panelMode == 4 ? 1 : 0));
            if (this.FactoryRoot == 0) {
                x0 = this.FactoryRoot;
                goto L_21881F0;
            }
            UnityEngine.GameObject.SetActive(this.FactoryRoot, (this.panelMode == 5 ? 1 : 0)); // tail call
            return;
            L_21881F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218858C Offset: 0x218858C
        private void RefreshStats()
        {
            if ((*(0x3B0C1A5) & 1) != 0) {
                x19 = this;
                goto L_21885B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<UnitClass>.Refresh()));
            *(0x3B0C1A5) = 1;
            L_21885B8:
            t1 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.get_UnitClass(this);
            if (this.ShipStatsGenerator == 0) {
                x0 = t1;
                goto L_21885F8;
            }
            MEM64(this.ShipStatsGenerator + 0x20) = t1;
            IL2CPP_WRITE_BARRIER((this.ShipStatsGenerator + 0x20), t1);
            if (this.ShipStatsGenerator == 0) {
                x0 = this.ShipStatsGenerator;
                goto L_21885F8;
            }
            Pixelfactor.IP.UI.StatGeneratorUI<object>.Refresh(this.ShipStatsGenerator); // tail call
            return;
            L_21885F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21891B4 Offset: 0x21891B4
        private string GetDescription(bool showRevision)
        {
            if ((*(0x3B0C1A6) & 1) != 0) {
                x1 = showRevision;
                x19 = this;
                x21 = showRevision;
                goto L_2189200;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT("No information available" /* string literal */);
            *(0x3B0C1A6) = 1;
            L_2189200:
            t1 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.get_UnitClass(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_218936C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0xD8);
                goto L_218922C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t1 + 0xD8);
            L_218922C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            t3 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.get_UnitClass(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_218936C;
            }
            if ((t2 & 1) == 0) {
                x0 = t3;
                x23 = &slot("No information available" /* string literal */);
                goto L_2189334;
            }
            if (MEM64(t3 + 0xD8) == 0) {
                x0 = t3;
                goto L_218936C;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Text.StringBuilder));
            if (x0 == 0) goto L_218936C;
            System.Text.StringBuilder.ctor(x0, MEM64(MEM64(t3 + 0xD8) + 0x18));
            if ((showRevision & 1) == 0) {
                x20 = x0;
                x23 = &slot("No information available" /* string literal */);
                goto L_21892FC;
            }
            System.Text.StringBuilder.AppendLine(x0);
            System.Text.StringBuilder.AppendLine(x0);
            Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.get_UnitClass(this);
            t4 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.GetUnitModelName(this, x1);
            System.Text.StringBuilder.AppendLine(x0, t4);
            t5 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.get_UnitClass(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_218936C;
            }
            t6 = System.String.IsNullOrEmpty(MEM64(t5 + 0x80));
            if ((t6 & 1) != 0) {
                x20 = x0;
                x23 = &slot("No information available" /* string literal */);
                goto L_21892FC;
            }
            t7 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.get_UnitClass(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_218936C;
            }
            System.Text.StringBuilder.AppendLine(x0, MEM64(t7 + 0x80));
            x20 = x0;
            x23 = &slot("No information available" /* string literal */);
            L_21892FC:
            t8 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x168))(x20, MEM64(MEM64(x20) + 0x170), x2, x3, x4, x5, x6, x7);
            t9 = System.String.IsNullOrEmpty(t8);
            if ((t9 & 1) != 0) goto L_2189344;
            goto MEM64(MEM64(x20) + 0x168); // indirect jump / switch
            L_2189334:
            t10 = System.String.IsNullOrEmpty(MEM64(x0 + 0x80));
            if ((t10 & 1) == 0) goto L_218934C;
            L_2189344:
            x0 = MEM64(x23);
            goto L_218935C;
            L_218934C:
            t11 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.get_UnitClass(this);
            if (t11 == 0) {
                x0 = t11;
                goto L_218936C;
            }
            x0 = MEM64(t11 + 0x80);
            L_218935C:
            return x0;
            L_218936C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2189370 Offset: 0x2189370
        private string GetUnitModelName(UnitClass unitClass)
        {
            if ((*(0x3B0C1A7) & 1) != 0) {
                x1 = unitClass;
                x19 = this;
                goto L_21893B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT("Type-" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Type-Unknown" /* string literal */);
            *(0x3B0C1A7) = 1;
            L_21893B4:
            t1 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.get_UnitClass(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2189500;
            }
            if (MEM64(t1 + 0xC8) == 0) {
                x0 = t1;
                goto L_2189500;
            }
            t2 = System.String.IsNullOrEmpty(MEM64(MEM64(t1 + 0xC8) + 0x28));
            if ((t2 & 1) == 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_218944C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21893F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21893F0:
            if (*(0x3B067FB) != 0) goto L_2189410;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2189410:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2189424;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2189424:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2189500;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_2189500;
            }
            x0 = t3;
            x19 = "Type-Unknown" /* string literal */;
            goto L_21894DC;
            L_218944C:
            t4 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.get_UnitClass(x19);
            if (t4 == 0) {
                x0 = t4;
                goto L_2189500;
            }
            if (MEM64(t4 + 0xC8) == 0) {
                x0 = t4;
                goto L_2189500;
            }
            t5 = System.String.Concat("Type-" /* string literal */, MEM64(MEM64(t4 + 0xC8) + 0x28));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t5;
                goto L_2189490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t5;
            L_2189490:
            if (*(0x3B067FB) != 0) goto L_21894B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21894B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21894C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21894C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2189500;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t6 == 0) {
                x0 = t6;
                goto L_2189500;
            }
            x0 = t6;
            L_21894DC:
            return Pixelfactor.IP.UnityRichTextHelper.Color(x19, 0); // tail call
            L_2189500:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2188708 Offset: 0x2188708
        private void UpdateDescription(bool showRevision)
        {
            t1 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.GetDescription(this, (showRevision & 1));
            if (this.DescriptionLabel == 0) {
                x0 = t1;
                goto L_2188738;
            }
            goto MEM64(MEM64(this.DescriptionLabel) + 0x5E8); // indirect jump / switch
            L_2188738:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21885FC Offset: 0x21885FC
        private void UpdateManufacturerLabel()
        {
            if ((*(0x3B0C1A8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_218863C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown" /* string literal */);
            *(0x3B0C1A8) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_218863C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.ManufacturerLabel;
                goto L_2188650;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.ManufacturerLabel;
            L_2188650:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21886CC;
            t2 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.get_UnitClass(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_2188704;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(t2 + 0xB0);
                goto L_2188688;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(t2 + 0xB0);
            L_2188688:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                x20 = this.ManufacturerLabel;
                goto L_21886D8;
            }
            t4 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.get_UnitClass(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_2188704;
            }
            if (MEM64(t4 + 0xB0) == 0) {
                x0 = MEM64(t4 + 0xB0);
                goto L_2188704;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(t4 + 0xB0));
            if (this.ManufacturerLabel == 0) {
                x0 = t5;
                goto L_2188704;
            }
            x20 = this.ManufacturerLabel;
            x8 = MEM64(this.ManufacturerLabel);
            goto L_21886EC;
            L_21886CC:
            return;
            L_21886D8:
            if (x20 == 0) goto L_2188704;
            x8 = MEM64(x20);
            L_21886EC:
            goto MEM64(x8 + 0x5E8); // indirect jump / switch
            L_2188704:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218873C Offset: 0x218873C
        private void UpdateShipSprite()
        {
            if ((*(0x3B0C1A9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2188780;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C1A9) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2188780:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.ShipImage;
                goto L_2188794;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.ShipImage;
            L_2188794:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2188878;
            t2 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.get_UnitClass(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_21887C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_21887C8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2188878;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.ShipImage;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21887F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.ShipImage;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21887F8:
            if (*(0x3B067FB) != 0) goto L_2188818;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2188818:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_218882C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_218882C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2188888;
            t4 = Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.get_UnitClass(this);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = t4;
                goto L_2188888;
            }
            t5 = Pixelfactor.IP.Engine.EngineResources.GetUnitClassRenderSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), t4);
            if (x20 == 0) {
                x0 = t5;
                goto L_2188888;
            }
            UnityEngine.UI.Image.set_sprite(x20, t5); // tail call
            return;
            L_2188878:
            return;
            L_2188888:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2189504 Offset: 0x2189504
        public PanelMode get_PanelMode()
        {
            return this.panelMode;
        }

        // RVA: 0x218950C Offset: 0x218950C
        public void set_PanelMode(PanelMode value)
        {
            if (this.panelMode != value) {
                x0 = this;
                x1 = value;
                goto L_2189524;
            }
            return;
            L_2189524:
            this.panelMode = value;
            if (value > 5) {
                x19 = this;
                goto L_2189570;
            }
            goto (0x2189550 + MEM8(0x2b453e0[value])); // indirect jump / switch
            L_2189570:
            Pixelfactor.IP.UI.Screens.UnitInfo.UnitInfoScreen.UpdatePanelVisibility(this); // tail call
            return;
        }

        // RVA: 0x21895A0 Offset: 0x21895A0
        public void .ctor()
        {
            this.ShowingStats = 1;
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
