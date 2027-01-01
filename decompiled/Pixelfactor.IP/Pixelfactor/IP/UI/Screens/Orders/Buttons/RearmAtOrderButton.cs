// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 637
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class RearmAtOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21E051C Offset: 0x21E051C
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21E0544;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21E0550;
            }
            x0 = (MEM8(MEM64(this + 0x28) + 0x49) != 0 ? 1 : 0);
            goto L_21E0548;
            L_21E0544:
            x0 = 0;
            L_21E0548:
            return x0;
            L_21E0550:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E0554 Offset: 0x21E0554
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C527) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21E058C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtOrderButton.<OnButtonClick>b__1_0()));
            *(0x3B0C527) = 1;
            L_21E058C:
            if (*(0x3B067FC) != 0) goto L_21E05AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21E05AC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21E0614;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_21E0614;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtOrderButton.<OnButtonClick>b__1_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0, 0); // tail call
            return;
            L_21E0614:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E0618 Offset: 0x21E0618
        private void SectorPicked(UniverseMapScreen sender, Sector selectedSector)
        {
            if ((*(0x3B0C528) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selectedSector;
                x20 = selectedSector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21E0654;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C528) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21E0654:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21E0664;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21E0664:
            t1 = UnityEngine.Object.op_Inequality(selectedSector, 0);
            if ((t1 & 1) == 0) goto L_21E0690;
            Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtOrderButton.ShowSectorMap(this, selectedSector); // tail call
            return;
            L_21E0690:
            if (MEM64(this + 0x30) == 0) goto L_21E06B8;
            goto MEM64(MEM64(this + 0x30) + 0x18); // indirect jump / switch
            L_21E06B8:
            return;
        }

        // RVA: 0x21E06C8 Offset: 0x21E06C8
        private void ShowSectorMap(Sector selectedSector)
        {
            if ((*(0x3B0C529) & 1) != 0) {
                x0 = this;
                x1 = selectedSector;
                x19 = selectedSector;
                x20 = this;
                goto L_21E0708;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtOrderButton.<ShowSectorMap>b__3_0()));
            *(0x3B0C529) = 1;
            L_21E0708:
            if (*(0x3B067FC) != 0) goto L_21E0728;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21E0728:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21E0794;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapScreen>));
            if (x0 == 0) goto L_21E0794;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtOrderButton.<ShowSectorMap>b__3_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), selectedSector, x0); // tail call
            return;
            L_21E0794:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E0798 Offset: 0x21E0798
        private void SectorMapItemPicked(SectorMapForm sender, SectorMapSelectionItem selected)
        {
            if ((*(0x3B0C52A) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selected;
                x21 = selected;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtOrderButton.<>c__DisplayClass4_0));
                goto L_21E07F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.EnterSliderConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtOrderButton.<>c__DisplayClass4_0.<SectorMapItemPicked>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtOrderButton.<>c__DisplayClass4_0));
            *(0x3B0C52A) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtOrderButton.<>c__DisplayClass4_0));
            L_21E07F8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21E08E0;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this);
            MEM64(x0 + 0x18) = MEM64(selected);
            IL2CPP_WRITE_BARRIER((x0 + 0x18), MEM64(selected));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = x0;
                x21 = MEM64((x0 + 0x18));
                goto L_21E0850;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = x0;
            x21 = MEM64((x0 + 0x18));
            L_21E0850:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_21E08A8;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.EnterSliderConfirmedHandler));
            if (x0 == 0) goto L_21E08E0;
            Pixelfactor.IP.UI.Screens.EnterSlider.EnterSliderIngameScreen.EnterSliderConfirmedHandler.ctor(x0, x20, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtOrderButton.<>c__DisplayClass4_0.<SectorMapItemPicked>b__0()));
            Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmOrderHelper.ShowEquipmentUsagePrompt(x0); // tail call
            return;
            L_21E08A8:
            if (MEM64(x19 + 0x30) == 0) goto L_21E08D0;
            goto MEM64(MEM64(x19 + 0x30) + 0x18); // indirect jump / switch
            L_21E08D0:
            return;
            L_21E08E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E08EC Offset: 0x21E08EC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21E08F4 Offset: 0x21E08F4
        private void <OnButtonClick>b__1_0(UniverseMapScreen universeMap)
        {
            if ((*(0x3B0C52B) & 1) != 0) {
                x0 = this;
                x1 = universeMap;
                x19 = universeMap;
                x20 = this;
                goto L_21E0964;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtOrderButton.SectorPicked()));
            IL2CPP_RUNTIME_CLASS_INIT("Select Sector" /* string literal */);
            *(0x3B0C52B) = 1;
            L_21E0964:
            if (universeMap == 0) goto L_21E0A84;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(universeMap, "Select Sector" /* string literal */);
            MEM8(universeMap + 0x158) = 1;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
                goto L_21E09A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
            L_21E09A8:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetPlayerUniverseMapPickableSectors();
            MEM64(universeMap + 0x108) = t1;
            IL2CPP_WRITE_BARRIER((universeMap + 0x108), t1);
            MEM8(universeMap + 0x118) = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21E0A84;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtOrderButton.SectorPicked()));
            MEM64(universeMap + 0x120) = x0;
            IL2CPP_WRITE_BARRIER((universeMap + 0x120), x0);
            if (MEM64(this + 0x28) == 0) goto L_21E0A84;
            t2 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(MEM64(this + 0x28) + 0x40));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_21E0A38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_21E0A38:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21E0A6C;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SelectSector(universeMap, x20);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CenterOnSector(universeMap, x20);
            L_21E0A6C:
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictNavigationAway(universeMap); // tail call
            return;
            L_21E0A84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E0A88 Offset: 0x21E0A88
        private void <ShowSectorMap>b__3_0(SectorMapScreen sectorMap)
        {
            if ((*(0x3B0C52C) & 1) != 0) {
                x0 = this;
                x1 = sectorMap;
                x19 = sectorMap;
                x20 = this;
                goto L_21E0B04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorMapSelectionItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtOrderButton.SectorMapItemPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtOrderButton.<ShowSectorMap>b__3_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtOrderButton.<ShowSectorMap>b__3_2()));
            IL2CPP_RUNTIME_CLASS_INIT("Select rearm location" /* string literal */);
            *(0x3B0C52C) = 1;
            L_21E0B04:
            if (sectorMap == 0) goto L_21E0C2C;
            if (MEM64(sectorMap + 0xB8) == 0) {
                x0 = MEM64(sectorMap + 0xB8);
                goto L_21E0C2C;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.set_Title(MEM64(sectorMap + 0xB8), "Select rearm location" /* string literal */);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21E0C2C;
            MEM8(MEM64(sectorMap + 0xB8) + 0x68) = 1;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_21E0C2C;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtOrderButton.<ShowSectorMap>b__3_1()));
            if (MEM64(MEM64(sectorMap + 0xB8) + 0x58) == 0) goto L_21E0C2C;
            MEM64(MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xD0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xD0), x0);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21E0C2C;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorMapSelectionItem, bool>));
            if (x0 == 0) goto L_21E0C2C;
            System.Func<SectorMapSelectionItem, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtOrderButton.<ShowSectorMap>b__3_2()));
            if (MEM64(MEM64(sectorMap + 0xB8) + 0x58) == 0) goto L_21E0C2C;
            MEM64(MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xE0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xE0), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            if (x0 == 0) goto L_21E0C2C;
            System.Action<object, SectorMapSelectionItem>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.RearmAtOrderButton.SectorMapItemPicked()));
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21E0C2C;
            MEM64(MEM64(sectorMap + 0xB8) + 0x70) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(sectorMap + 0xB8) + 0x70), x0);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.RestrictNavigationAway(sectorMap); // tail call
            return;
            L_21E0C2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E0C30 Offset: 0x21E0C30
        private bool <ShowSectorMap>b__3_1(Unit unit)
        {
            if ((*(0x3B0C52D) & 1) != 0) {
                x19 = unit;
                x20 = this;
                goto L_21E0C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C52D) = 1;
            L_21E0C60:
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.AlwaysShowUnitOnMap(unit);
            if ((t1 & 1) != 0) goto L_21E0CA0;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = MEM64(this + 0x28);
                goto L_21E0C8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = MEM64(this + 0x28);
            L_21E0C8C:
            t2 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderRearmAtTarget(x21, unit);
            if ((t2 & 1) == 0) goto L_21E0CB0;
            L_21E0CA0:
            return 1;
            L_21E0CB0:
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21E0CCC;
            }
            return Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsUnitOrdered(MEM64(this + 0x28), unit); // tail call
            L_21E0CCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E0CD0 Offset: 0x21E0CD0
        private bool <ShowSectorMap>b__3_2(SectorMapSelectionItem item)
        {
            if ((*(0x3B0C52E) & 1) != 0) {
                x1 = item;
                x19 = item;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21E0D18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C52E) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21E0D18:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(item);
                goto L_21E0D2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(item);
            L_21E0D2C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_21E0D7C;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = MEM64(item);
                x20 = MEM64(this + 0x28);
                goto L_21E0D60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = MEM64(item);
            x20 = MEM64(this + 0x28);
            L_21E0D60:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderRearmAtTarget(x20, x19); // tail call
            L_21E0D7C:
            return 0;
        }
    }
}
