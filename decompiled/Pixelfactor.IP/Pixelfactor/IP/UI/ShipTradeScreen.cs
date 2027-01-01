// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 260
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ShipTradeScreen : EngineScreen
    {
        // ---- Fields ----
        public Toggle ShowCustomVariantsToggle; // 0xB8
        public Button CreateNewVariantButton; // 0xC0
        private ShipTraderItemWrapper buyingItem; // 0xC8
        public ShipTradeItemListUI ItemList; // 0xD0
        public ShipBuyScreen.OnShipBoughtHandler OnShipBoughtHandler; // 0xD8
        public Button ManageVariantsButton; // 0xE0
        private Unit <ShipTraderUnit>k__BackingField; // 0xE8

        // ---- Methods ----

        // RVA: 0x20AC6D4 Offset: 0x20AC6D4
        public UnitShipTrader get_ShipTrader()
        {
            if ((*(0x3B0B970) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20AC708;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B970) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20AC708:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<ShipTraderUnit>k__BackingField;
                goto L_20AC71C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<ShipTraderUnit>k__BackingField;
            L_20AC71C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20AC748;
            if (this.<ShipTraderUnit>k__BackingField == 0) {
                x0 = this.<ShipTraderUnit>k__BackingField;
                goto L_20AC758;
            }
            return Pixelfactor.IP.Engine.Unit.get_ShipTrader(this.<ShipTraderUnit>k__BackingField); // tail call
            L_20AC748:
            return 0;
            L_20AC758:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AC438 Offset: 0x20AC438
        public Faction get_ShipTraderFaction()
        {
            if ((*(0x3B0B971) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20AC46C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B971) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20AC46C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.<ShipTraderUnit>k__BackingField;
                goto L_20AC480;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.<ShipTraderUnit>k__BackingField;
            L_20AC480:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_20AC4A4;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_20AC4B0;
            }
            x0 = MEM64(x19 + 0xA8);
            L_20AC4A4:
            return x0;
            L_20AC4B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AC75C Offset: 0x20AC75C
        public Unit get_ShipTraderUnit()
        {
            return this.<ShipTraderUnit>k__BackingField;
        }

        // RVA: 0x20AC764 Offset: 0x20AC764
        public void set_ShipTraderUnit(Unit value)
        {
            this.<ShipTraderUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xE8), value); // tail call
            return;
        }

        // RVA: 0x20AC76C Offset: 0x20AC76C
        protected override void awake()
        {
            if ((*(0x3B0B972) & 1) != 0) {
                x19 = this;
                goto L_20AC7D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ShipTradeScreen.CreateNewVariantButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ShipTradeScreen.ManageVariantsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ShipTradeScreen.<awake>b__14_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0B972) = 1;
            L_20AC7D8:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.CreateNewVariantButton == 0) goto L_20AC8E0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_20AC8E0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.ShipTradeScreen.CreateNewVariantButtonClick()));
            if (MEM64(this.CreateNewVariantButton + 0xF8) == 0) goto L_20AC8E0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CreateNewVariantButton + 0xF8), x0);
            if (this.ManageVariantsButton == 0) goto L_20AC8E0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_20AC8E0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.ShipTradeScreen.ManageVariantsButtonClick()));
            if (MEM64(this.ManageVariantsButton + 0xF8) == 0) goto L_20AC8E0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ManageVariantsButton + 0xF8), x0);
            if (this.ShowCustomVariantsToggle == 0) goto L_20AC8E0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_20AC8E0;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.ShipTradeScreen.<awake>b__14_0()));
            if (MEM64(this.ShowCustomVariantsToggle + 0x110) == 0) goto L_20AC8E0;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowCustomVariantsToggle + 0x110), x0); // tail call
            return;
            L_20AC8E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AC8E4 Offset: 0x20AC8E4
        private void ManageVariantsButtonClick()
        {
            if ((*(0x3B0B973) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_20AC94C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<CustomUnitVariant>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ShipTradeScreen.<ManageVariantsButtonClick>b__15_0()));
            IL2CPP_RUNTIME_CLASS_INIT("You have not created any variants. Create one now?" /* string literal */);
            *(0x3B0B973) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_20AC94C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = &slot(methodof(System.Linq.Enumerable.Any<CustomUnitVariant>()));
                goto L_20AC964;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = &slot(methodof(System.Linq.Enumerable.Any<CustomUnitVariant>()));
            L_20AC964:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.LoadCustomVariantShips(1);
            t2 = System.Linq.Enumerable.Any<object>(t1);
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                x21 = t2;
                goto L_20AC99C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = t2;
            L_20AC99C:
            if ((x21 & 1) == 0) {
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_20AC9D4;
            }
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_20ACA3C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowManageCustomUnitVariantsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 0); // tail call
            return;
            L_20AC9D4:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            if (x0 == 0) goto L_20ACA3C;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.ShipTradeScreen.<ManageVariantsButtonClick>b__15_0()));
            if (x20 == 0) goto L_20ACA3C;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(x20, "You have not created any variants. Create one now?" /* string literal */, 2, x0, 4, 0, 0x202); // tail call
            return;
            L_20ACA3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20ACA40 Offset: 0x20ACA40
        private void CreateNewVariantButtonClick()
        {
        }

        // RVA: 0x20ACA44 Offset: 0x20ACA44
        private void CreateNewVariant()
        {
            if ((*(0x3B0B974) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20ACAD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<ShipTraderItemWrapper, UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ShipTraderItemWrapper>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ShipTraderItemWrapper, UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ShipTraderItemWrapper, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ShipTraderItemWrapper>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ShipTradeScreen.<>c.<CreateNewVariant>b__17_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ShipTradeScreen.<>c.<CreateNewVariant>b__17_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ShipTradeScreen.<>c));
            *(0x3B0B974) = 1;
            L_20ACAD4:
            if (*(0x3B067FC) != 0) goto L_20ACAF4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_20ACAF4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_20ACC88;
            if (this.ItemList == 0) goto L_20ACC88;
            if (MEM32(typeof(Pixelfactor.IP.UI.ShipTradeScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.ShipTradeScreen.<>c);
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x20 = MEM64(this.ItemList + 0x40);
                x23 = &slot(typeof(Pixelfactor.IP.UI.ShipTradeScreen.<>c));
                goto L_20ACB38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.ShipTradeScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.ShipTradeScreen.<>c);
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x20 = MEM64(this.ItemList + 0x40);
            x23 = &slot(typeof(Pixelfactor.IP.UI.ShipTradeScreen.<>c));
            L_20ACB38:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20ACBA0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ShipTraderItemWrapper, bool>));
                goto L_20ACB5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ShipTraderItemWrapper, bool>));
            L_20ACB5C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20ACC88;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.ShipTradeScreen.<>c.<CreateNewVariant>b__17_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_20ACBA0:
            t1 = System.Linq.Enumerable.Where<object>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                x8 = MEM64(x23);
                goto L_20ACBD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            x8 = MEM64(x23);
            L_20ACBD4:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_20ACC40;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ShipTraderItemWrapper, UnitClass>));
                goto L_20ACBFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<ShipTraderItemWrapper, UnitClass>));
            x8 = MEM64(x23);
            L_20ACBFC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20ACC88;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.ShipTradeScreen.<>c.<CreateNewVariant>b__17_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_20ACC40:
            t2 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            t3 = System.Linq.Enumerable.ToList<object>(t2);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCreateCustomUnitVariantWizard(x19, t3, 0); // tail call
            return;
            L_20ACC88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20ACC8C Offset: 0x20ACC8C
        public ShipTraderItemWrapper ChangeShip(ShipTraderItemWrapper currentShipItem, int change)
        {
            if ((*(0x3B0B975) & 1) != 0) {
                x0 = this;
                x1 = currentShipItem;
                x19 = this;
                x2 = change;
                x20 = change;
                x21 = currentShipItem;
                goto L_20ACCE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipTraderItemWrapper>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipTraderItemWrapper>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipTraderItemWrapper>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ShipTraderItemWrapper>.get_ActiveItems()));
            *(0x3B0B975) = 1;
            L_20ACCE8:
            if (this.ItemList == 0) goto L_20ACD80;
            if (MEM64(this.ItemList + 0x40) == 0) {
                x0 = MEM64(this.ItemList + 0x40);
                goto L_20ACD80;
            }
            if (MEM32(MEM64(this.ItemList + 0x40) + 0x18) < 1) goto L_20ACD6C;
            t1 = System.Collections.Generic.List<object>.IndexOf(MEM64(this.ItemList + 0x40), currentShipItem);
            if (this.ItemList == 0) {
                x0 = t1;
                goto L_20ACD80;
            }
            if (MEM64(this.ItemList + 0x40) == 0) {
                x0 = t1;
                goto L_20ACD80;
            }
            t2 = Pixelfactor.Maths.WrapValue((t1 + change), 0, MEM32(MEM64(this.ItemList + 0x40) + 0x18));
            if (this.ItemList == 0) {
                x0 = t2;
                goto L_20ACD80;
            }
            if (MEM64(this.ItemList + 0x40) == 0) {
                x0 = MEM64(this.ItemList + 0x40);
                x1 = t2;
                goto L_20ACD80;
            }
            return System.Collections.Generic.List<object>.get_Item(MEM64(this.ItemList + 0x40), t2); // tail call
            L_20ACD6C:
            return 0;
            L_20ACD80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20ACD84 Offset: 0x20ACD84
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1));
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x20ACDA8 Offset: 0x20ACDA8
        protected override void refresh()
        {
            if ((*(0x3B0B976) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20ACDDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B976) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20ACDDC:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            t1 = Pixelfactor.IP.UI.ShipTradeScreen.get_ShipTrader(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_20ACE08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_20ACE08:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20ACE2C;
            Pixelfactor.IP.UI.ShipTradeScreen.SetItems(this); // tail call
            return;
            L_20ACE2C:
            return;
        }

        // RVA: 0x20AC5FC Offset: 0x20AC5FC
        public void AttemptToBuyShip(ShipTraderItemWrapper item)
        {
            this.buyingItem = item;
            IL2CPP_WRITE_BARRIER((this + 0xC8), item);
            if (item == 0) goto L_20AC688;
            if (MEM64(item + 0x28) == 0) goto L_20AC688;
            t1 = Pixelfactor.IP.UI.Screens.ShipTrader.ShipTraderItemWrapper.get_RequiresIap(item);
            if ((t1 & 1) == 0) {
                x20 = this;
                goto L_20AC644;
            }
            t2 = Pixelfactor.IP.billing.Products.HasProduct(MEM64(MEM64(item + 0x28) + 0x58));
            if ((t2 & 1) == 0) {
                x19 = item;
                goto L_20AC654;
            }
            L_20AC644:
            Pixelfactor.IP.UI.ShipTradeScreen.NavigateToBuyShip(this); // tail call
            return;
            L_20AC654:
            t3 = Pixelfactor.IP.UI.Screens.ShipTrader.ShipTraderItemWrapper.get_RequiresIap(item);
            if ((t3 & 1) == 0) goto L_20AC67C;
            if (MEM64(item + 0x28) == 0) {
                x0 = t3;
                goto L_20AC688;
            }
            Pixelfactor.IP.UI.ShipTradeScreen.NavigateToPurchaseGameScreen(t3, MEM64(MEM64(item + 0x28) + 0x58)); // tail call
            return;
            L_20AC67C:
            return;
            L_20AC688:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20ACE70 Offset: 0x20ACE70
        private void NavigateToBuyShip()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_20ACE9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_20ACE9C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_20ACEE4;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowBuyShipScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64((this + 0xC8) + 0x20), this.buyingItem, MEM64((this + 0xC8) + 0x10));
            MEM64((this + 0xC8)) = 0;
            IL2CPP_WRITE_BARRIER((this + 0xC8), 0); // tail call
            return;
            L_20ACEE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20ACEE8 Offset: 0x20ACEE8
        private void NavigateToPurchaseGameScreen(IPProduct requestedProduct)
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x1 = requestedProduct;
                x19 = requestedProduct;
                goto L_20ACF14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_20ACF14:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_20ACF44;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowStoreScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), requestedProduct); // tail call
            return;
            L_20ACF44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20ACF48 Offset: 0x20ACF48
        private List<ShipTraderItemWrapper> GetItems(bool showCustomVariants)
        {
            if ((*(0x3B0B977) & 1) != 0) {
                x1 = showCustomVariants;
                x19 = &slot(typeof(System.Collections.Generic.List<ShipTraderItemWrapper>));
                x20 = 0x3b0b000;
                x21 = showCustomVariants;
                x25 = this;
                goto L_20AD0C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<ShipTraderItemWrapper>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<ShipTraderItemWrapper, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<ShipTraderItemWrapper, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ShipTraderItemWrapper>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitShipTraderItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitShipTraderItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitShipTraderItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ShipTraderItemWrapper, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ShipTraderItemWrapper, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<CustomUnitVariant>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<CustomUnitVariant>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipTraderItemWrapper>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitShipTraderItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipTraderItemWrapper>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ShipTraderItemWrapper>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ShipTradeScreen.<GetItems>b__24_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ShipTradeScreen.<>c.<GetItems>b__24_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ShipTradeScreen.<>c__DisplayClass24_0.<GetItems>b__2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ShipTradeScreen.<>c__DisplayClass24_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ShipTradeScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("UnitShipTraderItem has no UnitClass: {0}" /* string literal */);
            *(0x3B0B977) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<ShipTraderItemWrapper>));
            x20 = 0x3b0b000;
            L_20AD0C0:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_20AD8B8;
            System.Collections.Generic.List<object>.ctor(x0);
            t1 = Pixelfactor.IP.UI.ShipTradeScreen.get_ShipTrader(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = &slot(typeof(UnityEngine.Object));
                x20 = x0;
                x22 = t1;
                goto L_20AD110;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = &slot(typeof(UnityEngine.Object));
            x20 = x0;
            x22 = t1;
            L_20AD110:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_20AD590;
            t3 = Pixelfactor.IP.UI.ShipTradeScreen.get_ShipTrader(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_20AD8B8;
            }
            Pixelfactor.IP.Engine.UnitShipTrader.TrimDuplicates(t3);
            t4 = Pixelfactor.IP.UI.ShipTradeScreen.get_ShipTrader(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_20AD8B8;
            }
            local_10 = this;
            t5 = Pixelfactor.IP.Engine.UnitShipTrader.GetShipItems(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_20AD8B8;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(t5);
            local_30 = local_18;
            local_40 = local_28;
            x0 = t6;
            x24 = &slot(typeof(System.Collections.Generic.IEnumerable<CustomUnitVariant>));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitShipTraderItem>.MoveNext()));
            x26 = &slot("UnitShipTraderItem has no UnitClass: {0}" /* string literal */);
            x27 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitShipTraderItem>.Dispose()));
            L_20AD1A8:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20AD2BC;
            }
            if (x22 == 0) {
                x0 = t7;
                goto L_20AD6A4;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0x18);
                goto L_20AD1D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x23 = MEM64(x22 + 0x18);
            L_20AD1D4:
            t8 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t8 & 1) == 0) goto L_20AD260;
            if (MEM64(x22 + 0x18) == 0) {
                x0 = t8;
                goto L_20AD6A8;
            }
            if (MEM8(MEM64(x22 + 0x18) + 0xA8) == 0) {
                x0 = t8;
                goto L_20AD1A8;
            }
            t9 = Pixelfactor.IP.Engine.UnitClass.get_IsBarebonesShip(MEM64(x22 + 0x18));
            if ((t9 & 1) != 0) {
                x0 = t9;
                goto L_20AD1A8;
            }
            t10 = Pixelfactor.IP.UI.Screens.ShipTrader.ShipTraderItemWrapper.FromShipTraderItem(x22);
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t10;
                x1 = t10;
                goto L_20AD6B8;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x1 = t10;
                x9 = methodof(System.Collections.Generic.List<ShipTraderItemWrapper>.Add());
                goto L_20AD2A4;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = t10;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), t10);
            goto L_20AD1A8;
            L_20AD260:
            t11 = System.String.Format(MEM64(x26), x22);
            t12 = Pixelfactor.IP.UI.ShipTradeScreen.get_ShipTrader(this);
            if (MEM32(local_b0 + 0xE0) != 0) {
                x22 = t11;
                x23 = t12;
                goto L_20AD290;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x22 = t11;
            x23 = t12;
            L_20AD290:
            UnityEngine.Debug.LogError(x22, x23);
            goto L_20AD1A8;
            L_20AD2A4:
            System.Collections.Generic.List<object>.AddWithResize(x20, x1);
            goto L_20AD1A8;
            L_20AD2BC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if ((showCustomVariants & 1) == 0) goto L_20AD590;
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_20AD2E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_20AD2E0:
            t13 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.LoadCustomVariantShips(1);
            if (t13 == 0) {
                x0 = t13;
                x21 = t13;
                goto L_20AD6BC;
            }
            if (MEM16(MEM64(t13) + 0x12A) == 0) {
                x1 = MEM64(x24);
                x21 = t13;
                goto L_20AD324;
            }
            x0 = t13;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(t13) + 0xB0) + 8);
            x21 = t13;
            x8 = MEM64(t13);
            x9 = MEM16(MEM64(t13) + 0x12A);
            L_20AD30C:
            if (MEM64(x10 - 0x8) == x1) goto L_20AD334;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20AD30C;
            }
            L_20AD324:
            il2cpp_helper_0xB00148(x21);
            goto L_20AD340;
            L_20AD334:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20AD340:
            t14 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t14 == 0) {
                x0 = t14;
                x21 = t14;
                goto L_20AD6C0;
            }
            x0 = t14;
            x19 = &slot(methodof(System.Linq.Enumerable.Any<ShipTraderItemWrapper>()));
            x21 = t14;
            x25 = &slot(typeof(System.Func<ShipTraderItemWrapper, bool>));
            x26 = &slot(methodof(Pixelfactor.IP.UI.ShipTradeScreen.<>c__DisplayClass24_0.<GetItems>b__2()));
            x27 = &slot(typeof(System.Collections.IEnumerator));
            x28 = &slot(typeof(Pixelfactor.IP.UI.ShipTradeScreen.<>c__DisplayClass24_0));
            L_20AD384:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_20AD3B4;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_20AD39C:
            if (MEM64(x10 - 0x8) == x1) goto L_20AD3C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20AD39C;
            }
            L_20AD3B4:
            il2cpp_helper_0xB00148(x21);
            goto L_20AD3D0;
            L_20AD3C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20AD3D0:
            t15 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_20AD510;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) {
                x22 = x0;
                goto L_20AD6AC;
            }
            System.Object.ctor(x0);
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = local_b0;
                x22 = x0;
                goto L_20AD42C;
            }
            x1 = local_b0;
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x22 = x0;
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_20AD414:
            if (MEM64(x10 - 0x8) == x1) goto L_20AD43C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20AD414;
            }
            L_20AD42C:
            il2cpp_helper_0xB00148(x21);
            goto L_20AD448;
            L_20AD43C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20AD448:
            t16 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            MEM64(x22 + 0x10) = t16;
            IL2CPP_WRITE_BARRIER((x22 + 0x10), t16);
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_20AD6B0;
            System.Func<object, bool>.ctor(x0, x22, MEM64(x26));
            t17 = System.Linq.Enumerable.Any<object>(x20, x0);
            if ((t17 & 1) == 0) {
                x0 = t17;
                goto L_20AD384;
            }
            t18 = Pixelfactor.IP.UI.Screens.ShipTrader.ShipTraderItemWrapper.FromCustomVariant(MEM64((x22 + 0x10)));
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t18;
                x1 = t18;
                goto L_20AD6B4;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x1 = t18;
                x9 = methodof(System.Collections.Generic.List<ShipTraderItemWrapper>.Add());
                goto L_20AD4F8;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = t18;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), t18);
            goto L_20AD384;
            L_20AD4F8:
            System.Collections.Generic.List<object>.AddWithResize(x20, x1);
            goto L_20AD384;
            L_20AD510:
            x19 = 9;
            x22 = 0;
            L_20AD518:
            if (x21 == 0) goto L_20AD580;
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_20AD558;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_20AD540:
            if (MEM64(x10 - 0x8) == x1) goto L_20AD568;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20AD540;
            }
            L_20AD558:
            il2cpp_helper_0xB00148(x21);
            goto L_20AD574;
            L_20AD568:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20AD574:
            t19 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t19;
            L_20AD580:
            if (x22 != 0) goto L_20AD6C4;
            if (x19 == 0) goto L_20AD590;
            if (x19 != 9) goto L_20AD684;
            L_20AD590:
            if (MEM32(typeof(Pixelfactor.IP.UI.ShipTradeScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.ShipTradeScreen.<>c);
                x23 = &slot(typeof(Pixelfactor.IP.UI.ShipTradeScreen.<>c));
                goto L_20AD5AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.ShipTradeScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.ShipTradeScreen.<>c);
            x23 = &slot(typeof(Pixelfactor.IP.UI.ShipTradeScreen.<>c));
            L_20AD5AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x19 = &slot(typeof(System.Func<ShipTraderItemWrapper, int>));
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_20AD614;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = &slot(typeof(System.Func<ShipTraderItemWrapper, int>));
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_20AD5D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x19 = &slot(typeof(System.Func<ShipTraderItemWrapper, int>));
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x18);
            L_20AD5D0:
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_20AD8B8;
            }
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.ShipTradeScreen.<>c.<GetItems>b__24_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x21 = x0;
            x22 = MEM64(MEM64(x0 + 0xB8));
            L_20AD614:
            t20 = System.Linq.Enumerable.OrderBy<object, int>(x20, x21);
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) {
                x20 = t20;
                goto L_20AD8B8;
            }
            System.Func<object, int>.ctor(x0, x25, methodof(Pixelfactor.IP.UI.ShipTradeScreen.<GetItems>b__24_1()));
            t21 = System.Linq.Enumerable.ThenBy<object, int>(t20, x0);
            t22 = System.Linq.Enumerable.ToList<object>(t21);
            x0 = t22;
            L_20AD684:
            return x0;
            L_20AD6A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20AD6A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20AD6AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20AD6B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20AD6B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20AD6B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20AD6BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20AD6C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20AD6C4:
            il2cpp_helper_0xAF5570(x22);
            goto L_20AD788;
            L_20AD788:
            local_8 = x1;
            if (x1 != 1) {
                x23 = x0;
                goto L_20AD7B0;
            }
            t23 = __cxa_begin_catch(x0);
            t24 = __cxa_end_catch(t23);
            x0 = t24;
            x19 = 0;
            x22 = MEM64(t23);
            goto L_20AD518;
            L_20AD7B0:
            if (x21 == 0) {
                x22 = 0;
                goto L_20AD818;
            }
            x22 = 0;
            L_20AD7B8:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_20AD7F0;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_20AD7D8:
            if (MEM64(x10 - 0x8) == x1) goto L_20AD800;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20AD7D8;
            }
            L_20AD7F0:
            il2cpp_helper_0xB00148(x21);
            goto L_20AD80C;
            L_20AD800:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20AD80C:
            t25 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20AD818:
            if (x22 != 0) goto L_20AD8DC;
            if (x1 != 1) goto L_20AD8FC;
            t26 = __cxa_begin_catch(x23);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x21 = t26;
                goto L_20AD8BC;
            }
            t27 = __cxa_end_catch(x0);
            if (MEM64(t26) == 0) {
                x0 = t27;
                x21 = MEM64(t26);
                goto L_20AD8B8;
            }
            t28 = INDIRECT_CALL(MEM64(MEM64(MEM64(t26)) + 0x188))(MEM64(t26), MEM64(MEM64(MEM64(t26)) + 0x190), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0E95C("Failed to load custom unit variants: " /* string literal */);
            t29 = System.String.Concat(x0, t28);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = t29;
                goto L_20AD8A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x21 = t29;
            L_20AD8A4:
            UnityEngine.Debug.LogError(x21);
            goto L_20AD590;
            L_20AD8B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20AD8BC:
            t30 = __cxa_allocate_exception(8);
            MEM64(t30) = MEM64(x21);
            __cxa_throw(t30);
            L_20AD8DC:
            il2cpp_helper_0xAF5570(x22);
            local_8 = x1;
            if (x21 != 0) {
                x23 = x0;
                goto L_20AD7B8;
            }
            x23 = x0;
            goto L_20AD818;
            L_20AD8FC:
            t31 = _Unwind_Resume(x23);
            il2cpp_helper_0x8B290C(t31);
        }

        // RVA: 0x20ACE38 Offset: 0x20ACE38
        private void SetItems()
        {
            if (this.ShowCustomVariantsToggle == 0) {
                x0 = this;
                goto L_20ACE6C;
            }
            t1 = Pixelfactor.IP.UI.ShipTradeScreen.GetItems(this, MEM8(this.ShowCustomVariantsToggle + 0x118));
            if (this.ItemList == 0) {
                x0 = t1;
                goto L_20ACE6C;
            }
            goto MEM64(MEM64(this.ItemList) + 0x1E8); // indirect jump / switch
            L_20ACE6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AD910 Offset: 0x20AD910
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }

        // RVA: 0x20AD918 Offset: 0x20AD918
        private void <awake>b__14_0(bool value)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x20AD920 Offset: 0x20AD920
        private void <ManageVariantsButtonClick>b__15_0(MessageBoxScreen sender, MessageBoxResult result)
        {
            if (result != 1) goto L_20AD92C;
            Pixelfactor.IP.UI.ShipTradeScreen.CreateNewVariant(this); // tail call
            return;
            L_20AD92C:
            return;
        }

        // RVA: 0x20AD930 Offset: 0x20AD930
        private int <GetItems>b__24_1(ShipTraderItemWrapper e)
        {
            if ((*(0x3B0B978) & 1) != 0) {
                x0 = this;
                x1 = e;
                x19 = e;
                x20 = this;
                goto L_20AD964;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B978) = 1;
            L_20AD964:
            if (this.<ShipTraderUnit>k__BackingField == 0) goto L_20AD9F4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(this.<ShipTraderUnit>k__BackingField + 0xA8);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20AD988;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(this.<ShipTraderUnit>k__BackingField + 0xA8);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20AD988:
            if (*(0x3B067FB) != 0) goto L_20AD9A8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20AD9A8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20AD9BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20AD9BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20AD9F4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (e == 0) {
                x0 = t1;
                goto L_20AD9F4;
            }
            return Pixelfactor.IP.UI.Screens.ShipTrader.ShipTraderItemWrapper.GetCost(e, x20, t1); // tail call
            L_20AD9F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
