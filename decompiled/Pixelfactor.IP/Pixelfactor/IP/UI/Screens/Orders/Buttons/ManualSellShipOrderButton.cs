// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 609
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class ManualSellShipOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21DA620 Offset: 0x21DA620
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21DA648;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21DA654;
            }
            x0 = (MEM8(MEM64(this + 0x28) + 0x48) != 0 ? 1 : 0);
            goto L_21DA64C;
            L_21DA648:
            x0 = 0;
            L_21DA64C:
            return x0;
            L_21DA654:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DA658 Offset: 0x21DA658
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C4D2) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21DA690;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualSellShipOrderButton.<OnButtonClick>b__1_0()));
            *(0x3B0C4D2) = 1;
            L_21DA690:
            if (*(0x3B067FC) != 0) goto L_21DA6B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21DA6B0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21DA718;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_21DA718;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualSellShipOrderButton.<OnButtonClick>b__1_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0, 0); // tail call
            return;
            L_21DA718:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DA71C Offset: 0x21DA71C
        private void SectorPicked(UniverseMapScreen sender, Sector selectedSector)
        {
            if ((*(0x3B0C4D3) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selectedSector;
                x20 = selectedSector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21DA770;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualSellShipOrderButton.<SectorPicked>b__2_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C4D3) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21DA770:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21DA780;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21DA780:
            t1 = UnityEngine.Object.op_Inequality(selectedSector, 0);
            if ((t1 & 1) == 0) goto L_21DA820;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_21DA7B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21DA7B4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21DA858;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapScreen>));
            if (x0 == 0) goto L_21DA858;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualSellShipOrderButton.<SectorPicked>b__2_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), selectedSector, x0); // tail call
            return;
            L_21DA820:
            if (MEM64(this + 0x30) == 0) goto L_21DA848;
            goto MEM64(MEM64(this + 0x30) + 0x18); // indirect jump / switch
            L_21DA848:
            return;
            L_21DA858:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DA85C Offset: 0x21DA85C
        private void SectorMapUnitPicked(SectorMapForm sender, SectorMapSelectionItem selected)
        {
            if ((*(0x3B0C4D4) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selected;
                x20 = selected;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21DA8A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4D4) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21DA8A4:
            local_c = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(selected);
                goto L_21DA8BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(selected);
            L_21DA8BC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21DA934;
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x21 = 1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21DA90C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x21 = (1 != 0 ? 1 : 0);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21DA90C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(this + 0x28);
                goto L_21DA920;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(this + 0x28);
            L_21DA920:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderManualSellShip(x22, x20, x21);
            L_21DA934:
            if (MEM64(this + 0x30) == 0) goto L_21DA950;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21DA950:
            return;
        }

        // RVA: 0x21DA960 Offset: 0x21DA960
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21DA968 Offset: 0x21DA968
        private void <OnButtonClick>b__1_0(UniverseMapScreen universeMap)
        {
            if ((*(0x3B0C4D5) & 1) != 0) {
                x0 = this;
                x1 = universeMap;
                x19 = universeMap;
                x20 = this;
                goto L_21DA9C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualSellShipOrderButton.SectorPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Select Sector" /* string literal */);
            *(0x3B0C4D5) = 1;
            L_21DA9C0:
            if (universeMap == 0) goto L_21DAA80;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(universeMap, "Select Sector" /* string literal */);
            MEM8(universeMap + 0x158) = 1;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
                goto L_21DAA04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
            L_21DAA04:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetPlayerUniverseMapPickableSectors();
            MEM64(universeMap + 0x108) = t1;
            IL2CPP_WRITE_BARRIER((universeMap + 0x108), t1);
            MEM8(universeMap + 0x118) = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21DAA80;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualSellShipOrderButton.SectorPicked()));
            MEM64(universeMap + 0x120) = x0;
            IL2CPP_WRITE_BARRIER((universeMap + 0x120), x0);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SetSectorFromOrderTarget(universeMap, MEM64(this + 0x28));
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictNavigationAway(universeMap); // tail call
            return;
            L_21DAA80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DAA84 Offset: 0x21DAA84
        private void <SectorPicked>b__2_0(SectorMapScreen sectorMap)
        {
            if ((*(0x3B0C4D6) & 1) != 0) {
                x0 = this;
                x1 = sectorMap;
                x19 = sectorMap;
                x20 = this;
                goto L_21DAB00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorMapSelectionItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualSellShipOrderButton.SectorMapUnitPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualSellShipOrderButton.<SectorPicked>b__2_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualSellShipOrderButton.<SectorPicked>b__2_2()));
            IL2CPP_RUNTIME_CLASS_INIT("Select ship trader..." /* string literal */);
            *(0x3B0C4D6) = 1;
            L_21DAB00:
            if (sectorMap == 0) goto L_21DAC28;
            if (MEM64(sectorMap + 0xB8) == 0) {
                x0 = MEM64(sectorMap + 0xB8);
                goto L_21DAC28;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.set_Title(MEM64(sectorMap + 0xB8), "Select ship trader..." /* string literal */);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21DAC28;
            MEM8(MEM64(sectorMap + 0xB8) + 0x68) = 1;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_21DAC28;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualSellShipOrderButton.<SectorPicked>b__2_1()));
            if (MEM64(MEM64(sectorMap + 0xB8) + 0x58) == 0) goto L_21DAC28;
            MEM64(MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xD0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xD0), x0);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21DAC28;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorMapSelectionItem, bool>));
            if (x0 == 0) goto L_21DAC28;
            System.Func<SectorMapSelectionItem, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualSellShipOrderButton.<SectorPicked>b__2_2()));
            if (MEM64(MEM64(sectorMap + 0xB8) + 0x58) == 0) goto L_21DAC28;
            MEM64(MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xE0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xE0), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            if (x0 == 0) goto L_21DAC28;
            System.Action<object, SectorMapSelectionItem>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualSellShipOrderButton.SectorMapUnitPicked()));
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21DAC28;
            MEM64(MEM64(sectorMap + 0xB8) + 0x70) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(sectorMap + 0xB8) + 0x70), x0);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.RestrictNavigationAway(sectorMap); // tail call
            return;
            L_21DAC28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DAC2C Offset: 0x21DAC2C
        private bool <SectorPicked>b__2_1(Unit unit)
        {
            if ((*(0x3B0C4D7) & 1) != 0) {
                x19 = unit;
                x20 = this;
                goto L_21DAC6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4D7) = 1;
            L_21DAC6C:
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.AlwaysShowUnitOnMap(unit);
            if ((t1 & 1) != 0) goto L_21DAC94;
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21DAD64;
            }
            t2 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsUnitOrdered(MEM64(this + 0x28), unit);
            if ((t2 & 1) == 0) goto L_21DACA8;
            L_21DAC94:
            x0 = 1;
            L_21DAC98:
            return x0;
            L_21DACA8:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21DACC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21DACC0:
            if (*(0x3B067FB) != 0) goto L_21DACE0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21DACE0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21DACF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21DACF4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21DAD64;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t4 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveSellShipOrder.IsShipTraderValid(unit, 0, 0, t3);
            if ((t4 & 1) == 0) goto L_21DAD5C;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = MEM64(this + 0x28);
                goto L_21DAD40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = MEM64(this + 0x28);
            L_21DAD40:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderDockAtTarget(x20, unit); // tail call
            L_21DAD5C:
            x0 = 0;
            goto L_21DAC98;
            L_21DAD64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DAD68 Offset: 0x21DAD68
        private bool <SectorPicked>b__2_2(SectorMapSelectionItem item)
        {
            if ((*(0x3B0C4D8) & 1) != 0) {
                x1 = item;
                x19 = item;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21DADBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4D8) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21DADBC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(item);
                goto L_21DADD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(item);
            L_21DADD0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_21DAEA0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = MEM64(item);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21DAE00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = MEM64(item);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21DAE00:
            if (*(0x3B067FB) != 0) goto L_21DAE20;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21DAE20:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21DAE34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21DAE34:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21DAEB4;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t3 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveSellShipOrder.IsShipTraderValid(x21, 0, 0, t2);
            if ((t3 & 1) == 0) goto L_21DAEA0;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = MEM64(item);
                x20 = MEM64(this + 0x28);
                goto L_21DAE84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = MEM64(item);
            x20 = MEM64(this + 0x28);
            L_21DAE84:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderDockAtTarget(x20, x19); // tail call
            L_21DAEA0:
            return 0;
            L_21DAEB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
