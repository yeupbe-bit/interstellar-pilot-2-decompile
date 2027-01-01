// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 652
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class TowUnitOrderButton : OrderButton
    {
        // ---- Fields ----
        private Unit towTargetUnit; // 0x48
        private SectorTarget destination; // 0x50

        // ---- Methods ----

        // RVA: 0x21E2510 Offset: 0x21E2510
        protected override bool ShouldBeInteractable()
        {
            if ((*(0x3B0C547) & 1) != 0) {
                x19 = this;
                goto L_21E253C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C547) = 1;
            L_21E253C:
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21E2578;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = MEM64(this + 0x28);
                goto L_21E2564;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = MEM64(this + 0x28);
            L_21E2564:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.CanFleetTow(x19); // tail call
            L_21E2578:
            return 0;
        }

        // RVA: 0x21E2588 Offset: 0x21E2588
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C548) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
                goto L_21E25D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.TowUnitSectorPicked()));
            IL2CPP_RUNTIME_CLASS_INIT("Select target to tow..." /* string literal */);
            *(0x3B0C548) = 1;
            x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
            L_21E25D4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21E261C;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.TowUnitSectorPicked()));
            Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.ShowUniverseMap(this, "Select target to tow..." /* string literal */, x0); // tail call
            return;
            L_21E261C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E2620 Offset: 0x21E2620
        private void ShowUniverseMap(string title, Action<UniverseMapScreen, Sector> callback)
        {
            if ((*(0x3B0C549) & 1) != 0) {
                x1 = title;
                x2 = callback;
                x20 = this;
                x21 = callback;
                x22 = title;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.<>c__DisplayClass4_0));
                goto L_21E2678;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.<>c__DisplayClass4_0.<ShowUniverseMap>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.<>c__DisplayClass4_0));
            *(0x3B0C549) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.<>c__DisplayClass4_0));
            L_21E2678:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_21E274C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = title;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), title);
            MEM64(x0 + 0x18) = callback;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), callback);
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            if (*(0x3B067FC) != 0) {
                x19 = x0;
                goto L_21E26E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = x0;
            L_21E26E0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21E274C;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_21E274C;
            System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.<>c__DisplayClass4_0.<ShowUniverseMap>b__0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0, 0); // tail call
            return;
            L_21E274C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E2758 Offset: 0x21E2758
        private bool CanTowSelectedUnit(Unit unit)
        {
            if ((*(0x3B0C54A) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_21E2788;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C54A) = 1;
            L_21E2788:
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21E27F8;
            }
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsUnitOrdered(MEM64(this + 0x28), unit);
            if ((t1 & 1) != 0) goto L_21E27E8;
            t2 = Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass.IsUnitTractorableType(unit);
            if ((t2 & 1) == 0) goto L_21E27E8;
            if (unit == 0) {
                x0 = t2;
                goto L_21E27F8;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(unit + 0xD0);
                goto L_21E27D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(unit + 0xD0);
            L_21E27D0:
            return UnityEngine.Object.op_Equality(x19, 0); // tail call
            L_21E27E8:
            return 0;
            L_21E27F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E27FC Offset: 0x21E27FC
        private void TowUnitSectorPicked(UniverseMapScreen sender, Sector selectedSector)
        {
            if ((*(0x3B0C54B) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selectedSector;
                x20 = selectedSector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21E2890;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorMapSelectionItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.TowTargetSectorMapItemPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.<TowUnitSectorPicked>b__6_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.<TowUnitSectorPicked>b__6_1()));
            IL2CPP_RUNTIME_CLASS_INIT("Select target to tow..." /* string literal */);
            *(0x3B0C54B) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21E2890:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21E28A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21E28A0:
            t1 = UnityEngine.Object.op_Inequality(selectedSector, 0);
            if ((t1 & 1) == 0) goto L_21E297C;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            if (x0 == 0) goto L_21E29BC;
            System.Action<object, SectorMapSelectionItem>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.TowTargetSectorMapItemPicked()));
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_21E29BC;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.<TowUnitSectorPicked>b__6_0()));
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorMapSelectionItem, bool>));
            if (x0 == 0) goto L_21E29BC;
            System.Func<SectorMapSelectionItem, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.<TowUnitSectorPicked>b__6_1()));
            Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.ShowSectorMap(this, selectedSector, "Select target to tow..." /* string literal */, x0, x0, x0, 0); // tail call
            return;
            L_21E297C:
            if (MEM64(this + 0x30) == 0) goto L_21E29A8;
            goto MEM64(MEM64(this + 0x30) + 0x18); // indirect jump / switch
            L_21E29A8:
            return;
            L_21E29BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E29C0 Offset: 0x21E29C0
        private void ShowSectorMap(Sector selectedSector, string title, Action<SectorMapForm, SectorMapSelectionItem> callback, Func<Unit, bool> displayPredicate, Func<SectorMapSelectionItem, bool> selectionPredicate, Func<Unit, bool> importantPredicate)
        {
            if ((*(0x3B0C54C) & 1) != 0) {
                x1 = selectedSector;
                x19 = selectedSector;
                x2 = title;
                x21 = this;
                x22 = importantPredicate;
                x23 = callback;
                x24 = selectionPredicate;
                x25 = displayPredicate;
                x26 = title;
                x27 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.<>c__DisplayClass7_0));
                x3 = callback;
                x4 = displayPredicate;
                x5 = selectionPredicate;
                x6 = importantPredicate;
                goto L_21E2A30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.<>c__DisplayClass7_0.<ShowSectorMap>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.<>c__DisplayClass7_0));
            *(0x3B0C54C) = 1;
            x27 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.<>c__DisplayClass7_0));
            L_21E2A30:
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_21E2B3C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = title;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), title);
            MEM64(x0 + 0x18) = displayPredicate;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), displayPredicate);
            MEM64(x0 + 0x20) = selectionPredicate;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), selectionPredicate);
            MEM64(x0 + 0x28) = callback;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), callback);
            MEM64(x0 + 0x30) = importantPredicate;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), importantPredicate);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            if (*(0x3B067FC) != 0) {
                x20 = x0;
                goto L_21E2AC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = x0;
            L_21E2AC8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21E2B3C;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapScreen>));
            if (x0 == 0) goto L_21E2B3C;
            System.Action<object>.ctor(x0, x20, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.<>c__DisplayClass7_0.<ShowSectorMap>b__0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), selectedSector, x0); // tail call
            return;
            L_21E2B3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E2B48 Offset: 0x21E2B48
        private void TowTargetSectorMapItemPicked(SectorMapForm sender, SectorMapSelectionItem selected)
        {
            if ((*(0x3B0C54D) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selected;
                x20 = selected;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21E2BA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.DestinationSectorPicked()));
            IL2CPP_RUNTIME_CLASS_INIT("Select destination..." /* string literal */);
            *(0x3B0C54D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21E2BA8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(selected);
                goto L_21E2BBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(selected);
            L_21E2BBC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21E2C34;
            this.towTargetUnit = x20;
            IL2CPP_WRITE_BARRIER((this + 0x48), x20);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen, Sector>));
            if (x0 == 0) goto L_21E2C6C;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.DestinationSectorPicked()));
            Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.ShowUniverseMap(this, "Select destination..." /* string literal */, x0); // tail call
            return;
            L_21E2C34:
            if (MEM64(this + 0x30) == 0) goto L_21E2C5C;
            goto MEM64(MEM64(this + 0x30) + 0x18); // indirect jump / switch
            L_21E2C5C:
            return;
            L_21E2C6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E2C70 Offset: 0x21E2C70
        private void DestinationSectorPicked(UniverseMapScreen sender, Sector selectedSector)
        {
            if ((*(0x3B0C54E) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selectedSector;
                x20 = selectedSector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21E2CE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorMapSelectionItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.DestinationSectorMapItemPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.<DestinationSectorPicked>b__9_0()));
            IL2CPP_RUNTIME_CLASS_INIT("Select destination..." /* string literal */);
            *(0x3B0C54E) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21E2CE8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21E2CF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21E2CF8:
            t1 = UnityEngine.Object.op_Inequality(selectedSector, 0);
            if ((t1 & 1) == 0) goto L_21E2DA0;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            if (x0 == 0) goto L_21E2DD8;
            System.Action<object, SectorMapSelectionItem>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.DestinationSectorMapItemPicked()));
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorMapSelectionItem, bool>));
            if (x0 == 0) goto L_21E2DD8;
            System.Func<SectorMapSelectionItem, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.<DestinationSectorPicked>b__9_0()));
            Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.ShowSectorMap(this, selectedSector, "Select destination..." /* string literal */, x0, 0, x0, 0); // tail call
            return;
            L_21E2DA0:
            if (MEM64(this + 0x30) == 0) goto L_21E2DC8;
            goto MEM64(MEM64(this + 0x30) + 0x18); // indirect jump / switch
            L_21E2DC8:
            return;
            L_21E2DD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E2DDC Offset: 0x21E2DDC
        private void DestinationSectorMapItemPicked(SectorMapForm sender, SectorMapSelectionItem selected)
        {
            if ((*(0x3B0C54F) & 1) != 0) {
                x19 = this;
                x2 = selected;
                x20 = selected;
                goto L_21E2E14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C54F) = 1;
            L_21E2E14:
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSelectionItem.ToSectorTarget(selected);
            this.destination = t1;
            IL2CPP_WRITE_BARRIER((this + 0x50), t1);
            local_c = 1;
            if (MEM64((this + 0x50) - 0x18) == 0) {
                x20 = 1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21E2E70;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64((this + 0x50) - 0x18) + 0x18))(MEM64(MEM64((this + 0x50) - 0x18) + 0x40), this, (sp + 12), MEM64(MEM64((this + 0x50) - 0x18) + 0x28), x4, x5, x6, x7);
            x20 = (1 != 0 ? 1 : 0);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21E2E70:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.destination;
                x22 = this.towTargetUnit;
                x23 = MEM64(this + 0x28);
                goto L_21E2E88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.destination;
            x22 = this.towTargetUnit;
            x23 = MEM64(this + 0x28);
            L_21E2E88:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderTowUnit(x23, x22, x21, x20);
            if (MEM64(this + 0x30) == 0) goto L_21E2EBC;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21E2EBC:
            return;
        }

        // RVA: 0x21E2ED0 Offset: 0x21E2ED0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21E2ED8 Offset: 0x21E2ED8
        private bool <TowUnitSectorPicked>b__6_0(Unit unit)
        {
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.AlwaysShowUnitOnMap(unit);
            if ((t1 & 1) != 0) goto L_21E2F10;
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21E2F34;
            }
            t2 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsUnitOrdered(MEM64(this + 0x28), unit);
            if ((t2 & 1) == 0) {
                x19 = unit;
                x20 = this;
                goto L_21E2F20;
            }
            L_21E2F10:
            return 1;
            L_21E2F20:
            return Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.CanTowSelectedUnit(this, unit); // tail call
            L_21E2F34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E2F38 Offset: 0x21E2F38
        private bool <TowUnitSectorPicked>b__6_1(SectorMapSelectionItem item)
        {
            if ((*(0x3B0C550) & 1) != 0) {
                x1 = item;
                x19 = this;
                x20 = item;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21E2F74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C550) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21E2F74:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(item);
                goto L_21E2F88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(item);
            L_21E2F88:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_21E2FB4;
            return Pixelfactor.IP.UI.Screens.Orders.Buttons.TowUnitOrderButton.CanTowSelectedUnit(this, MEM64(item)); // tail call
            L_21E2FB4:
            return 0;
        }

        // RVA: 0x21E2FC8 Offset: 0x21E2FC8
        private bool <DestinationSectorPicked>b__9_0(SectorMapSelectionItem item)
        {
            if ((*(0x3B0C551) & 1) != 0) {
                x1 = item;
                x19 = item;
                x20 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21E3004;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C551) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_21E3004:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(item);
                x22 = this.towTargetUnit;
                goto L_21E301C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(item);
            x22 = this.towTargetUnit;
            L_21E301C:
            t1 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21E3060;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(item);
                goto L_21E3044;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(item);
            L_21E3044:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) goto L_21E3068;
            x0 = t2;
            x8 = 1;
            goto L_21E3080;
            L_21E3060:
            x8 = 0;
            goto L_21E3080;
            L_21E3068:
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21E3094;
            }
            t3 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsUnitOrdered(MEM64(this + 0x28), MEM64(item));
            x0 = t3;
            x8 = (t3 ^ 1);
            L_21E3080:
            return (x8 & 1);
            L_21E3094:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
