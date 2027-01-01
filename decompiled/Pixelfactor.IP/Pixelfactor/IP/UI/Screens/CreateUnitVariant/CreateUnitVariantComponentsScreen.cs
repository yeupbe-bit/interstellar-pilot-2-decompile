// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CreateUnitVariant
// TypeDefIndex: 790
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CreateUnitVariant
{
    public class CreateUnitVariantComponentsScreen : EngineScreen
    {
        // ---- Fields ----
        public GameObject BayDetailsRoot; // 0xB8
        private CustomUnitVariant unitVariant; // 0xC0
        public CreateUnitVariantComponentBayList BayList; // 0xC8
        private UnitComponentTrader componentTrader; // 0xD0
        public Button SwapComponentButton; // 0xD8
        public Text SelectedComponentCostLabel; // 0xE0
        public GameObject SwapRoot; // 0xE8
        public Text SwapButtonText; // 0xF0
        public Text ComponentBayLabel; // 0xF8
        private ComponentBay currentBay; // 0x100
        public string IncompatibleLimitReachedText; // 0x108
        public string IncompatibleRatingText; // 0x110
        public Button InstalledItemInfoButton; // 0x118
        public Text InstalledLabel; // 0x120
        public CreateUnitVariantComponentList AvailableComponentsList; // 0x128
        public GameObject SelectedComponentRoot; // 0x130
        public Button SelectedItemInfoButton; // 0x138
        public Text SelectedComponentLabel; // 0x140
        public Button RemoveButton; // 0x148
        public Text InstalledComponentValueLabel; // 0x150
        public GameObject RemoveComponentRoot; // 0x158
        public Text Title; // 0x160
        public Transform InstalledComponentRoot; // 0x168

        // ---- Methods ----

        // RVA: 0x1E8E6AC Offset: 0x1E8E6AC
        public UnitComponentTrader get_ComponentTrader()
        {
            return this.componentTrader;
        }

        // RVA: 0x1E8E6B4 Offset: 0x1E8E6B4
        public void set_ComponentTrader(UnitComponentTrader value)
        {
            if ((*(0x3B0A5DA) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E8E6F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A5DA) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E8E6F0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0xD0);
                x21 = this.componentTrader;
                goto L_1E8E704;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0xD0);
            x21 = this.componentTrader;
            L_1E8E704:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1E8E734;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value); // tail call
            return;
            L_1E8E734:
            return;
        }

        // RVA: 0x1E8E744 Offset: 0x1E8E744
        public ComponentBay get_CurrentBay()
        {
            return this.currentBay;
        }

        // RVA: 0x1E8E74C Offset: 0x1E8E74C
        public void set_CurrentBay(ComponentBay value)
        {
            if ((*(0x3B0A5DB) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E8E788;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A5DB) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E8E788:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.currentBay;
                goto L_1E8E79C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.currentBay;
            L_1E8E79C:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1E8E7D8;
            this.currentBay = value;
            IL2CPP_WRITE_BARRIER((this + 0x100), value);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.set_CurrentComponentClass(this, 0); // tail call
            return;
            L_1E8E7D8:
            return;
        }

        // RVA: 0x1E8E840 Offset: 0x1E8E840
        public ComponentClass get_CurrentComponentClass()
        {
            if ((*(0x3B0A5DC) & 1) != 0) {
                x19 = this;
                goto L_1E8E86C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
            *(0x3B0A5DC) = 1;
            L_1E8E86C:
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E8E88C;
            }
            return Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList); // tail call
            L_1E8E88C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8E7E8 Offset: 0x1E8E7E8
        public void set_CurrentComponentClass(ComponentClass value)
        {
            if ((*(0x3B0A5DD) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                goto L_1E8E818;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.set_FirstSelectedItem()));
            *(0x3B0A5DD) = 1;
            L_1E8E818:
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E8E83C;
            }
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(this.AvailableComponentsList, value); // tail call
            return;
            L_1E8E83C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8E63C Offset: 0x1E8E63C
        public int GetBuyPrice(ComponentClass componentClass)
        {
            Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            return Pixelfactor.IP.Engine.ComponentTradeHelper.GetComponentClassSaleCost(x0, componentClass, 0, 0); // tail call
        }

        // RVA: 0x1E8E890 Offset: 0x1E8E890
        public int GetSellPrice(ComponentClass componentClass)
        {
            Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            return Pixelfactor.IP.Engine.ComponentTradeHelper.GetComponentClassBuyCost(x0, componentClass, 0, 0); // tail call
        }

        // RVA: 0x1E8E8B8 Offset: 0x1E8E8B8
        public void SwapComponent()
        {
            if ((*(0x3B0A5DE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E8E8FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
            *(0x3B0A5DE) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E8E8FC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentBay;
                goto L_1E8E910;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentBay;
            L_1E8E910:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E8E9A4;
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E8E9B4;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
                goto L_1E8E954;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
            L_1E8E954:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1E8E9A4;
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E8E9B4;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.SwapComponent(this, this.currentBay, t4);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E8E9A4:
            return;
            L_1E8E9B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8E9B8 Offset: 0x1E8E9B8
        public void SwapComponent(ComponentBay bay, ComponentClass componentClass)
        {
            if ((*(0x3B0A5DF) & 1) != 0) {
                x19 = componentClass;
                x20 = bay;
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Debug));
                x24 = &slot("Swapping component: {0} for bay {1}" /* string literal */);
                goto L_1E8EA10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("Swapping component: {0} for bay {1}" /* string literal */);
            *(0x3B0A5DF) = 1;
            x22 = &slot(typeof(UnityEngine.Debug));
            x24 = &slot("Swapping component: {0} for bay {1}" /* string literal */);
            L_1E8EA10:
            t1 = System.String.Format(MEM64(x24), componentClass, bay);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t1;
                goto L_1E8EA3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t1;
            L_1E8EA3C:
            UnityEngine.Debug.Log(x22, this);
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.SetComponentClass(this.unitVariant, bay, componentClass); // tail call
            return;
        }

        // RVA: 0x1E8EA70 Offset: 0x1E8EA70
        public bool RemoveInstalledComponent(ComponentBay bay)
        {
            if ((*(0x3B0A5E0) & 1) != 0) {
                x1 = bay;
                x19 = bay;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E8EAAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A5E0) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E8EAAC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E8EABC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E8EABC:
            t1 = UnityEngine.Object.op_Inequality(bay, 0);
            if ((t1 & 1) == 0) goto L_1E8EB24;
            t2 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.GetBayComponentClass(this.unitVariant, bay);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t2;
                goto L_1E8EAF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t2;
            L_1E8EAF8:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1E8EB24;
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.RemoveComponentClass(this.unitVariant, bay);
            x0 = 1;
            goto L_1E8EB28;
            L_1E8EB24:
            x0 = 0;
            L_1E8EB28:
            return x0;
        }

        // RVA: 0x1E8EB38 Offset: 0x1E8EB38
        public void RemoveInstalled()
        {
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.RemoveInstalledComponent(this, this.currentBay);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1E8EB58 Offset: 0x1E8EB58
        public ComponentBay[] GetSelectableBays()
        {
            if ((*(0x3B0A5E1) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E8EC18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ComponentBay[]));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<ComponentBay, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<ComponentBay, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentBay, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentBay, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentBay, string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.<>c.<GetSelectableBays>b__38_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.<>c.<GetSelectableBays>b__38_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.<>c.<GetSelectableBays>b__38_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.<>c));
            *(0x3B0A5E1) = 1;
            L_1E8EC18:
            if (this.unitVariant == 0) goto L_1E8EE44;
            if (MEM64(this.unitVariant + 0x20) == 0) goto L_1E8EE64;
            if (MEM64(MEM64(this.unitVariant + 0x20) + 0xC8) == 0) {
                x0 = MEM64(MEM64(this.unitVariant + 0x20) + 0xC8);
                goto L_1E8EE64;
            }
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(MEM64(MEM64(this.unitVariant + 0x20) + 0xC8));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.<>c) + 0xE0) != 0) {
                x19 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.<>c));
                x8 = typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.<>c);
                goto L_1E8EC64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.<>c));
            x19 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.<>c));
            x8 = typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.<>c);
            L_1E8EC64:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1E8ECD0;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<ComponentBay, bool>));
                goto L_1E8EC8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<ComponentBay, bool>));
            x8 = MEM64(x22);
            L_1E8EC8C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E8EE64;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.<>c.<GetSelectableBays>b__38_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1E8ECD0:
            t2 = System.Linq.Enumerable.Where<object>(x19, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t2;
                x8 = MEM64(x22);
                goto L_1E8ED04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t2;
            x8 = MEM64(x22);
            L_1E8ED04:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1E8ED70;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<ComponentBay, int>));
                goto L_1E8ED2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<ComponentBay, int>));
            x8 = MEM64(x22);
            L_1E8ED2C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E8EE64;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.<>c.<GetSelectableBays>b__38_1()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_1E8ED70:
            t3 = System.Linq.Enumerable.OrderBy<object, int>(x19, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t3;
                x8 = MEM64(x22);
                goto L_1E8EDA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t3;
            x8 = MEM64(x22);
            L_1E8EDA4:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_1E8EE10;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<ComponentBay, string>));
                goto L_1E8EDCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<ComponentBay, string>));
            x8 = MEM64(x22);
            L_1E8EDCC:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E8EE64;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.<>c.<GetSelectableBays>b__38_2()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x18), x0);
            x20 = x0;
            L_1E8EE10:
            System.Linq.Enumerable.ThenBy<object, object>(x19, x20);
            return System.Linq.Enumerable.ToArray<object>(x0); // tail call
            L_1E8EE44:
            il2cpp_helper_0xB0E9F0(typeof(Pixelfactor.IP.Engine.UnitComponents.ComponentBay[])); // tail call
            return x0;
            L_1E8EE64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8EE68 Offset: 0x1E8EE68
        public void ChangeComponentBay(int change)
        {
            if ((*(0x3B0A5E2) & 1) != 0) {
                x1 = change;
                x19 = this;
                x21 = change;
                goto L_1E8EE98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<ComponentBay>()));
            *(0x3B0A5E2) = 1;
            L_1E8EE98:
            t1 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.GetSelectableBays(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E8EF14;
            }
            if (MEM64(t1 + 0x18) == 0) goto L_1E8EF08;
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<object>(t1, this.currentBay);
            t3 = Pixelfactor.Maths.WrapValue((t2 + change), 0, MEM32(t1 + 0x18));
            if (((t3 >> 31) & 1) != 0) goto L_1E8EF08;
            if (t3 >= MEM32(t1 + 0x18)) goto L_1E8EF08;
            if (t3 >= MEM32(t1 + 0x18)) {
                x0 = t3;
                goto L_1E8EF18;
            }
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.set_CurrentBay(this, MEM64((t1 + t3) + 0x20)); // tail call
            return;
            L_1E8EF08:
            return;
            L_1E8EF14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E8EF18:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1E8EF1C Offset: 0x1E8EF1C
        public ComponentClass SwitchItem(int movement)
        {
            if ((*(0x3B0A5E3) & 1) != 0) {
                x1 = movement;
                x19 = movement;
                x20 = this;
                goto L_1E8EF4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
            *(0x3B0A5E3) = 1;
            L_1E8EF4C:
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E8EF7C;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            return Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.SwitchItem(this, movement, t1); // tail call
            L_1E8EF7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8EF80 Offset: 0x1E8EF80
        public ComponentClass SwitchItem(int movement, ComponentClass curComponentClass)
        {
            if ((*(0x3B0A5E4) & 1) != 0) {
                x0 = this;
                x1 = movement;
                x19 = this;
                x2 = curComponentClass;
                x21 = curComponentClass;
                goto L_1E8EFDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_ActiveItems()));
            *(0x3B0A5E4) = 1;
            L_1E8EFDC:
            if (this.AvailableComponentsList == 0) goto L_1E8F074;
            if (MEM64(this.AvailableComponentsList + 0x40) == 0) {
                x0 = MEM64(this.AvailableComponentsList + 0x40);
                goto L_1E8F074;
            }
            if (MEM32(MEM64(this.AvailableComponentsList + 0x40) + 0x18) < 1) goto L_1E8F060;
            il2cpp_helper_0x1E91DA4(MEM64(this.AvailableComponentsList + 0x40)); // tail call
            return x0;
            L_1E8F060:
            return 0;
            L_1E8F074:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8E110 Offset: 0x1E8E110
        public bool IsComponentCompatible(ComponentBay componentBay, ComponentClass componentClass)
        {
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.IsComponentCompatible(this.unitVariant, componentBay, componentClass, (sp + 8));
            return (t1 & 1);
        }

        // RVA: 0x1E8F078 Offset: 0x1E8F078
        protected override void awake()
        {
            if ((*(0x3B0A5E5) & 1) != 0) {
                x19 = this;
                goto L_1E8F120;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.AvailableComponentsListSelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.BayList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.InstalledItemInfoButtonActivated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.RemoveButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.SelectedItemInfoButtonActivated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.SwapComponentButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<ComponentBay>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<ComponentClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A5E5) = 1;
            L_1E8F120:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.RemoveButton == 0) goto L_1E8F300;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E8F300;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.RemoveButton_Activated()));
            if (MEM64(this.RemoveButton + 0xF8) == 0) goto L_1E8F300;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RemoveButton + 0xF8), x0);
            if (this.SwapComponentButton == 0) goto L_1E8F300;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E8F300;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.SwapComponentButtonClick()));
            if (MEM64(this.SwapComponentButton + 0xF8) == 0) goto L_1E8F300;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SwapComponentButton + 0xF8), x0);
            if (this.SelectedItemInfoButton == 0) goto L_1E8F300;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E8F300;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.SelectedItemInfoButtonActivated()));
            if (MEM64(this.SelectedItemInfoButton + 0xF8) == 0) goto L_1E8F300;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SelectedItemInfoButton + 0xF8), x0);
            if (this.InstalledItemInfoButton == 0) goto L_1E8F300;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E8F300;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.InstalledItemInfoButtonActivated()));
            if (MEM64(this.InstalledItemInfoButton + 0xF8) == 0) goto L_1E8F300;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.InstalledItemInfoButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<ComponentClass>));
            if (x0 == 0) goto L_1E8F300;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.AvailableComponentsListSelectedItemChanged()));
            if (this.AvailableComponentsList == 0) goto L_1E8F300;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.AvailableComponentsList, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<ComponentBay>));
            if (x0 == 0) goto L_1E8F300;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.BayList_SelectedItemChanged()));
            if (this.BayList == 0) goto L_1E8F300;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.BayList, x0); // tail call
            return;
            L_1E8F300:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8F304 Offset: 0x1E8F304
        private void BayList_SelectedItemChanged(ScrollList<ComponentBay> sender, ComponentBay oldItem, ComponentBay newItem)
        {
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.set_CurrentBay(this, newItem);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.RefreshCurrentBayInfo(this);
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E8F338;
            }
            goto MEM64(MEM64(this.AvailableComponentsList) + 0x208); // indirect jump / switch
            L_1E8F338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8F800 Offset: 0x1E8F800
        protected override void update()
        {
            if ((*(0x3B0A5E6) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E8F834;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A5E6) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E8F834:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentBay;
                goto L_1E8F854;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentBay;
            L_1E8F854:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E8F878;
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.RefreshCurrentBayInfo(this); // tail call
            return;
            L_1E8F878:
            return;
        }

        // RVA: 0x1E8F884 Offset: 0x1E8F884
        protected override void refresh()
        {
            if ((*(0x3B0A5E7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E8F8B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A5E7) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E8F8B8:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.RefreshBayList(this);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.RefreshTitle(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.componentTrader;
                goto L_1E8F8E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.componentTrader;
            L_1E8F8E8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E8F914;
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.AutoSelectBayIfNull(this);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.RefreshCurrentBayInfo(this); // tail call
            return;
            L_1E8F914:
            return;
        }

        // RVA: 0x1E8F950 Offset: 0x1E8F950
        private void RefreshTitle()
        {
            if ((*(0x3B0A5E8) & 1) != 0) {
                x19 = this;
                goto L_1E8F988;
            }
            IL2CPP_RUNTIME_CLASS_INIT(" components" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Customize " /* string literal */);
            *(0x3B0A5E8) = 1;
            L_1E8F988:
            if (this.unitVariant == 0) {
                x0 = this.unitVariant;
                goto L_1E8F9E8;
            }
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.get_FullName(this.unitVariant);
            t2 = System.String.Concat("Customize " /* string literal */, t1, " components" /* string literal */);
            if (this.Title == 0) {
                x0 = t2;
                goto L_1E8F9E8;
            }
            goto MEM64(MEM64(this.Title) + 0x5E8); // indirect jump / switch
            L_1E8F9E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8F9EC Offset: 0x1E8F9EC
        private void AutoSelectBayIfNull()
        {
            if ((*(0x3B0A5E9) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E8FA20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A5E9) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E8FA20:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentBay;
                goto L_1E8FA34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentBay;
            L_1E8FA34:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E8FA58;
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.AutoSelectNextBay(this); // tail call
            return;
            L_1E8FA58:
            return;
        }

        // RVA: 0x1E8F920 Offset: 0x1E8F920
        private void RefreshBayList()
        {
            t1 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.GetSelectableBays(this);
            if (this.BayList == 0) {
                x0 = t1;
                goto L_1E8F94C;
            }
            goto MEM64(MEM64(this.BayList) + 0x1E8); // indirect jump / switch
            L_1E8F94C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8FB08 Offset: 0x1E8FB08
        public ComponentClass get_CurrentBayComponentClass()
        {
            if ((*(0x3B0A5EA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E8FB3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A5EA) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E8FB3C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentBay;
                goto L_1E8FB50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentBay;
            L_1E8FB50:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E8FB7C;
            return Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.GetBayComponentClass(this.unitVariant, this.currentBay); // tail call
            L_1E8FB7C:
            return 0;
        }

        // RVA: 0x1E8F33C Offset: 0x1E8F33C
        private void RefreshCurrentBayInfo()
        {
            if ((*(0x3B0A5EB) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E8F3B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Add" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Swap" /* string literal */);
            *(0x3B0A5EB) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E8F3B4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.BayDetailsRoot;
                x21 = this.currentBay;
                goto L_1E8F3CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.BayDetailsRoot;
            x21 = this.currentBay;
            L_1E8F3CC:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t1;
                goto L_1E8F7FC;
            }
            UnityEngine.GameObject.SetActive(x20, (t1 & 1));
            t2 = UnityEngine.Object.op_Inequality(this.currentBay, 0);
            if ((t2 & 1) == 0) goto L_1E8F7D0;
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.RefreshBayNameLabel(this, this.currentBay);
            t3 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.get_CurrentBayComponentClass(this);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.RefreshInstalledComponentInfo(this, t3);
            if (this.InstalledComponentRoot == 0) {
                x0 = this.InstalledComponentRoot;
                goto L_1E8F7FC;
            }
            t4 = UnityEngine.Component.get_gameObject(this.InstalledComponentRoot);
            t5 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.get_CurrentBayComponentClass(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t4;
                x21 = t5;
                goto L_1E8F458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t4;
            x21 = t5;
            L_1E8F458:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t6;
                goto L_1E8F7FC;
            }
            UnityEngine.GameObject.SetActive(x20, (t6 & 1));
            if (this.RemoveComponentRoot == 0) {
                x0 = this.RemoveComponentRoot;
                goto L_1E8F7FC;
            }
            t7 = UnityEngine.GameObject.get_gameObject(this.RemoveComponentRoot);
            t8 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.get_CurrentBayComponentClass(this);
            t9 = UnityEngine.Object.op_Inequality(t8, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                x20 = t7;
                goto L_1E8F4D0;
            }
            t10 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.get_CurrentBayComponentClass(this);
            if (t10 == 0) {
                x0 = t10;
                goto L_1E8F7FC;
            }
            if (MEM64(t10 + 0x48) == 0) {
                x0 = t10;
                goto L_1E8F7FC;
            }
            if (t7 != 0) {
                x1 = (MEM8(MEM64(t10 + 0x48) + 0x18) != 0 ? 1 : 0);
                x20 = t7;
                goto L_1E8F4D8;
            }
            x0 = t10;
            x1 = (MEM8(MEM64(t10 + 0x48) + 0x18) != 0 ? 1 : 0);
            goto L_1E8F7FC;
            L_1E8F4D0:
            if (x20 == 0) {
                x1 = 0;
                goto L_1E8F7FC;
            }
            x1 = 0;
            L_1E8F4D8:
            UnityEngine.GameObject.SetActive(x20, x1);
            if (this.SelectedComponentRoot == 0) {
                x0 = this.SelectedComponentRoot;
                goto L_1E8F7FC;
            }
            t11 = UnityEngine.GameObject.get_gameObject(this.SelectedComponentRoot);
            if (this.AvailableComponentsList == 0) {
                x0 = t11;
                goto L_1E8F7FC;
            }
            t12 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t11;
                x21 = t12;
                x23 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
                goto L_1E8F52C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t11;
            x21 = t12;
            x23 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
            L_1E8F52C:
            t13 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t13;
                goto L_1E8F7FC;
            }
            UnityEngine.GameObject.SetActive(x20, (t13 & 1));
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E8F7FC;
            }
            t14 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            t15 = UnityEngine.Object.op_Inequality(t14, 0);
            if ((t15 & 1) == 0) goto L_1E8F7D0;
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E8F7FC;
            }
            t16 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t16;
                goto L_1E8F598;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t16;
            L_1E8F598:
            t17 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t17 & 1) == 0) goto L_1E8F5E8;
            t18 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.get_CurrentBayComponentClass(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t18;
                goto L_1E8F5CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t18;
            L_1E8F5CC:
            t19 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t19 & 1) == 0) goto L_1E8F5F0;
            x20 = 1;
            goto L_1E8F638;
            L_1E8F5E8:
            x20 = 0;
            goto L_1E8F638;
            L_1E8F5F0:
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E8F7FC;
            }
            t20 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            t21 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.get_CurrentBayComponentClass(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t20;
                x21 = t21;
                goto L_1E8F624;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t20;
            x21 = t21;
            L_1E8F624:
            t22 = UnityEngine.Object.op_Inequality(x20, x21);
            x20 = t22;
            L_1E8F638:
            if (this.SwapRoot == 0) {
                x0 = this.SwapRoot;
                goto L_1E8F7FC;
            }
            t23 = UnityEngine.GameObject.get_gameObject(this.SwapRoot);
            if (t23 == 0) {
                x0 = t23;
                goto L_1E8F7FC;
            }
            UnityEngine.GameObject.SetActive(t23, (x20 & 1));
            if ((x20 & 1) == 0) goto L_1E8F790;
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E8F7FC;
            }
            t24 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            t25 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            t26 = Pixelfactor.IP.Engine.ComponentTradeHelper.GetComponentClassSaleCost(t25, t24, 0, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = this.SelectedComponentCostLabel;
                x21 = t26;
                goto L_1E8F6B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = this.SelectedComponentCostLabel;
            x21 = t26;
            L_1E8F6B4:
            t27 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x21, 1);
            if (x20 == 0) {
                x0 = t27;
                goto L_1E8F7FC;
            }
            t28 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t27, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E8F7FC;
            }
            t29 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            local_8 = 0;
            t30 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.IsComponentCompatible(this.unitVariant, this.currentBay, t29, (sp + 8));
            if (this.SwapComponentButton == 0) {
                x0 = t30;
                goto L_1E8F7FC;
            }
            UnityEngine.UI.Selectable.set_interactable(this.SwapComponentButton, (t30 & 1));
            t31 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.get_CurrentBayComponentClass(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.SwapButtonText;
                x21 = t31;
                goto L_1E8F74C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.SwapButtonText;
            x21 = t31;
            L_1E8F74C:
            t32 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t32;
                goto L_1E8F7FC;
            }
            t33 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, MEM64(((t32 & 1) != 0 ? &slot("Swap" /* string literal */) : &slot("Add" /* string literal */))), MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            L_1E8F790:
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E8F7FC;
            }
            t34 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            if (t34 == 0) {
                x0 = t34;
                goto L_1E8F7FC;
            }
            t35 = INDIRECT_CALL(MEM64(MEM64(t34) + 0x178))(t34, MEM64(MEM64(t34) + 0x180), x2, x3, x4, x5, x6, x7);
            if (this.SelectedComponentLabel == 0) {
                x0 = t35;
                goto L_1E8F7FC;
            }
            t36 = INDIRECT_CALL(MEM64(MEM64(this.SelectedComponentLabel) + 0x5E8))(this.SelectedComponentLabel, t35, MEM64(MEM64(this.SelectedComponentLabel) + 0x5F0), x3, x4, x5, x6, x7);
            L_1E8F7D0:
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E8F7FC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.AvailableComponentsList);
            return;
            L_1E8F7FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8FE30 Offset: 0x1E8FE30
        private void AvailableComponentsListSelectedItemChanged(ScrollList<ComponentClass> sender, ComponentClass oldItem, ComponentClass newItem)
        {
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.RefreshCurrentBayInfo(this); // tail call
            return;
        }

        // RVA: 0x1E8FE34 Offset: 0x1E8FE34
        private void SelectedItemInfoButtonActivated()
        {
            if ((*(0x3B0A5EC) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E8FE60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.get_FirstSelectedItem()));
            *(0x3B0A5EC) = 1;
            L_1E8FE60:
            if (*(0x3B067FC) != 0) goto L_1E8FE80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E8FE80:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E8FECC;
            if (this.AvailableComponentsList == 0) {
                x0 = this.AvailableComponentsList;
                goto L_1E8FECC;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.AvailableComponentsList);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowComponentInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t1); // tail call
            return;
            L_1E8FECC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8FED0 Offset: 0x1E8FED0
        private void InstalledItemInfoButtonActivated()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E8FEFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E8FEFC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E8FF4C;
            if (this.currentBay == 0) goto L_1E8FF4C;
            if (MEM64(this.currentBay + 0x38) == 0) {
                x0 = MEM64(this.currentBay + 0x38);
                goto L_1E8FF4C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.currentBay + 0x38)) + 0x178))(MEM64(this.currentBay + 0x38), MEM64(MEM64(MEM64(this.currentBay + 0x38)) + 0x180), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowComponentInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t1); // tail call
            return;
            L_1E8FF4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8FF50 Offset: 0x1E8FF50
        private void SwapComponentButtonClick()
        {
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.SwapComponent(this); // tail call
            return;
        }

        // RVA: 0x1E8FF54 Offset: 0x1E8FF54
        private void RemoveButton_Activated()
        {
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.RemoveInstalledComponent(this, this.currentBay);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1E8FE00 Offset: 0x1E8FE00
        private bool CanSwapComponent(ComponentClass componentClass)
        {
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.IsComponentCompatible(this.unitVariant, this.currentBay, componentClass, (sp + 8));
            return (t1 & 1);
        }

        // RVA: 0x1E8FA64 Offset: 0x1E8FA64
        private void AutoSelectNextBay()
        {
            if ((*(0x3B0A5ED) & 1) != 0) {
                x19 = this;
                goto L_1E8FA90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A5ED) = 1;
            L_1E8FA90:
            if (this.unitVariant == 0) goto L_1E8FAE8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.currentBay;
                goto L_1E8FAB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.currentBay;
            L_1E8FAB4:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E8FAFC;
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.set_CurrentBay(this, 0);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.ChangeComponentBay(this, 1); // tail call
            return;
            L_1E8FAE8:
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.set_CurrentBay(this, 0); // tail call
            return;
            L_1E8FAFC:
            return;
        }

        // RVA: 0x1E8FF74 Offset: 0x1E8FF74
        public void NextBay()
        {
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.ChangeComponentBay(this, 1); // tail call
            return;
        }

        // RVA: 0x1E8FF7C Offset: 0x1E8FF7C
        public void PreviousBay()
        {
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentsScreen.ChangeComponentBay(this, -1); // tail call
            return;
        }

        // RVA: 0x1E8FB8C Offset: 0x1E8FB8C
        private void RefreshBayNameLabel(ComponentBay componentBay)
        {
            if ((*(0x3B0A5EE) & 1) != 0) {
                x1 = componentBay;
                x19 = componentBay;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E8FBC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A5EE) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E8FBC8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E8FBD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E8FBD8:
            t1 = UnityEngine.Object.op_Inequality(componentBay, 0);
            if ((t1 & 1) == 0) goto L_1E8FC28;
            if (componentBay == 0) {
                x0 = t1;
                goto L_1E8FC38;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.GetFriendlyName(componentBay);
            if (this.ComponentBayLabel == 0) {
                x0 = t2;
                goto L_1E8FC38;
            }
            goto MEM64(MEM64(this.ComponentBayLabel) + 0x5E8); // indirect jump / switch
            L_1E8FC28:
            return;
            L_1E8FC38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8FC3C Offset: 0x1E8FC3C
        private void RefreshInstalledComponentInfo(ComponentClass componentClass)
        {
            if ((*(0x3B0A5EF) & 1) != 0) {
                x1 = componentClass;
                x19 = this;
                x20 = componentClass;
                goto L_1E8FC94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("None" /* string literal */);
            *(0x3B0A5EF) = 1;
            L_1E8FC94:
            if (this.InstalledItemInfoButton == 0) {
                x0 = this.InstalledItemInfoButton;
                goto L_1E8FDFC;
            }
            t1 = UnityEngine.Component.get_gameObject(this.InstalledItemInfoButton);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                goto L_1E8FCC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            L_1E8FCC4:
            t2 = UnityEngine.Object.op_Inequality(componentClass, 0);
            if (x21 == 0) {
                x0 = t2;
                goto L_1E8FDFC;
            }
            UnityEngine.GameObject.SetActive(x21, (t2 & 1));
            t3 = UnityEngine.Object.op_Inequality(componentClass, 0);
            if ((t3 & 1) == 0) goto L_1E8FDA0;
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            t5 = Pixelfactor.IP.Engine.ComponentTradeHelper.GetComponentClassBuyCost(t4, componentClass, 0, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x21 = this.InstalledComponentValueLabel;
                x22 = t5;
                goto L_1E8FD40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x21 = this.InstalledComponentValueLabel;
            x22 = t5;
            L_1E8FD40:
            t6 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x22, 1);
            if (x21 == 0) {
                x0 = t6;
                goto L_1E8FDFC;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x5E8))(x21, t6, MEM64(MEM64(x21) + 0x5F0), x3, x4, x5, x6, x7);
            if (componentClass == 0) {
                x0 = t7;
                goto L_1E8FDFC;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(componentClass) + 0x178))(componentClass, MEM64(MEM64(componentClass) + 0x180), x2, x3, x4, x5, x6, x7);
            if (this.InstalledLabel == 0) {
                x0 = t8;
                goto L_1E8FDFC;
            }
            goto L_1E8FDEC;
            L_1E8FDA0:
            if (MEM64(x19 + 0x120) == 0) {
                x0 = MEM64(x19 + 0x120);
                goto L_1E8FDFC;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x120)) + 0x5E8))(MEM64(x19 + 0x120), "None" /* string literal */, MEM64(MEM64(MEM64(x19 + 0x120)) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM64(x19 + 0x150) == 0) {
                x0 = MEM64(x19 + 0x150);
                goto L_1E8FDFC;
            }
            L_1E8FDEC:
            goto MEM64(MEM64(MEM64(x19 + 0x150)) + 0x5E8); // indirect jump / switch
            L_1E8FDFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8FF84 Offset: 0x1E8FF84
        public CustomUnitVariant get_UnitVariant()
        {
            return this.unitVariant;
        }

        // RVA: 0x1E8FF8C Offset: 0x1E8FF8C
        public void set_UnitVariant(CustomUnitVariant value)
        {
            if (this.unitVariant == value) goto L_1E8FFA0;
            MEM64((this + 0xC0)) = value;
            IL2CPP_WRITE_BARRIER((this + 0xC0), value); // tail call
            return;
            L_1E8FFA0:
            return;
        }

        // RVA: 0x1E8FFA4 Offset: 0x1E8FFA4
        public void .ctor()
        {
            if ((*(0x3B0A5F0) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = &slot("This component is not compatible with the current bay" /* string literal */);
                x22 = &slot("An additional component of this type cannot be installed" /* string literal */);
                goto L_1E8FFF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT("An additional component of this type cannot be installed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("This component is not compatible with the current bay" /* string literal */);
            *(0x3B0A5F0) = 1;
            x20 = &slot("This component is not compatible with the current bay" /* string literal */);
            x22 = &slot("An additional component of this type cannot be installed" /* string literal */);
            L_1E8FFF0:
            this.IncompatibleLimitReachedText = MEM64(x22);
            IL2CPP_WRITE_BARRIER((this + 0x108), MEM64(x22));
            this.IncompatibleRatingText = MEM64(x20);
            IL2CPP_WRITE_BARRIER((this + 0x110), MEM64(x20));
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
