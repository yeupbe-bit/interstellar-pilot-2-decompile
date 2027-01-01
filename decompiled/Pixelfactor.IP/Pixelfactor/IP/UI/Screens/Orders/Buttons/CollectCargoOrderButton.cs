// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 591
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class CollectCargoOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21D719C Offset: 0x21D719C
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21D71CC;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21D71D8;
            }
            if (MEM8(MEM64(this + 0x28) + 0x48) == 0) goto L_21D71CC;
            x0 = (MEM8(MEM64(this + 0x28) + 0x4D) != 0 ? 1 : 0);
            goto L_21D71D0;
            L_21D71CC:
            x0 = 0;
            L_21D71D0:
            return x0;
            L_21D71D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D7568 Offset: 0x21D7568
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C4A4) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21D75A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.CollectCargoOrderButton.<OnButtonClick>b__1_0()));
            *(0x3B0C4A4) = 1;
            L_21D75A0:
            if (*(0x3B067FC) != 0) goto L_21D75C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21D75C0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21D7628;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_21D7628;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.CollectCargoOrderButton.<OnButtonClick>b__1_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0, 0); // tail call
            return;
            L_21D7628:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D7980 Offset: 0x21D7980
        private void SectorPicked(UniverseMapScreen sender, Sector selectedSector)
        {
            if ((*(0x3B0C4A5) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selectedSector;
                x20 = selectedSector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21D79BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C4A5) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21D79BC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21D79CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21D79CC:
            t1 = UnityEngine.Object.op_Inequality(selectedSector, 0);
            if ((t1 & 1) == 0) goto L_21D79F8;
            Pixelfactor.IP.UI.Screens.Orders.Buttons.CollectCargoOrderButton.ShowSectorMap(this, selectedSector); // tail call
            return;
            L_21D79F8:
            if (MEM64(this + 0x30) == 0) goto L_21D7A20;
            goto MEM64(MEM64(this + 0x30) + 0x18); // indirect jump / switch
            L_21D7A20:
            return;
        }

        // RVA: 0x21D7A30 Offset: 0x21D7A30
        private void ShowSectorMap(Sector selectedSector)
        {
            if ((*(0x3B0C4A6) & 1) != 0) {
                x0 = this;
                x1 = selectedSector;
                x19 = selectedSector;
                x20 = this;
                goto L_21D7A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.CollectCargoOrderButton.<ShowSectorMap>b__3_0()));
            *(0x3B0C4A6) = 1;
            L_21D7A70:
            if (*(0x3B067FC) != 0) goto L_21D7A90;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21D7A90:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21D7AFC;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapScreen>));
            if (x0 == 0) goto L_21D7AFC;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.CollectCargoOrderButton.<ShowSectorMap>b__3_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), selectedSector, x0); // tail call
            return;
            L_21D7AFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D7B00 Offset: 0x21D7B00
        private void SectorMapItemPicked(SectorMapForm sender, SectorMapSelectionItem selected)
        {
            if ((*(0x3B0C4A7) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selected;
                x20 = selected;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21D7B48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4A7) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21D7B48:
            local_c = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(selected);
                goto L_21D7B60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(selected);
            L_21D7B60:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_21D7BDC;
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x21 = 1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21D7BB0;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x21 = (1 != 0 ? 1 : 0);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21D7BB0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(selected);
                x22 = MEM64(this + 0x28);
                goto L_21D7BC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(selected);
            x22 = MEM64(this + 0x28);
            L_21D7BC8:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderCollectCargo(x22, x20, x21);
            L_21D7BDC:
            if (MEM64(this + 0x30) == 0) goto L_21D7BF8;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21D7BF8:
            return;
        }

        // RVA: 0x21D7634 Offset: 0x21D7634
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21D7C08 Offset: 0x21D7C08
        private void <OnButtonClick>b__1_0(UniverseMapScreen universeMap)
        {
            if ((*(0x3B0C4A8) & 1) != 0) {
                x0 = this;
                x1 = universeMap;
                x19 = universeMap;
                x20 = this;
                goto L_21D7C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.CollectCargoOrderButton.SectorPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Select Sector" /* string literal */);
            *(0x3B0C4A8) = 1;
            L_21D7C60:
            if (universeMap == 0) goto L_21D7D20;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(universeMap, "Select Sector" /* string literal */);
            MEM8(universeMap + 0x158) = 1;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
                goto L_21D7CA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
            L_21D7CA4:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetPlayerUniverseMapPickableSectors();
            MEM64(universeMap + 0x108) = t1;
            IL2CPP_WRITE_BARRIER((universeMap + 0x108), t1);
            MEM8(universeMap + 0x118) = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21D7D20;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.CollectCargoOrderButton.SectorPicked()));
            MEM64(universeMap + 0x120) = x0;
            IL2CPP_WRITE_BARRIER((universeMap + 0x120), x0);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SetSectorFromOrderTarget(universeMap, MEM64(this + 0x28));
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictNavigationAway(universeMap); // tail call
            return;
            L_21D7D20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D7D24 Offset: 0x21D7D24
        private void <ShowSectorMap>b__3_0(SectorMapScreen sectorMap)
        {
            if ((*(0x3B0C4A9) & 1) != 0) {
                x0 = this;
                x1 = sectorMap;
                x19 = sectorMap;
                x20 = this;
                goto L_21D7DA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.CollectCargoOrderButton.SectorMapItemPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.CollectCargoOrderButton.<ShowSectorMap>b__3_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.CollectCargoOrderButton.<ShowSectorMap>b__3_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorMapSelectionItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT("Select cargo to collect" /* string literal */);
            *(0x3B0C4A9) = 1;
            L_21D7DA0:
            if (sectorMap == 0) goto L_21D7EE0;
            if (MEM64(sectorMap + 0xB8) == 0) {
                x0 = MEM64(sectorMap + 0xB8);
                goto L_21D7EE0;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.set_Title(MEM64(sectorMap + 0xB8), "Select cargo to collect" /* string literal */);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21D7EE0;
            MEM8(MEM64(sectorMap + 0xB8) + 0x68) = 1;
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.get_SectorMap(sectorMap);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_21D7EE0;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.CollectCargoOrderButton.<ShowSectorMap>b__3_1()));
            if (t1 == 0) goto L_21D7EE0;
            MEM64(t1 + 0xD0) = x0;
            IL2CPP_WRITE_BARRIER((t1 + 0xD0), x0);
            t2 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.get_SectorMap(sectorMap);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorMapSelectionItem, bool>));
            if (x0 == 0) goto L_21D7EE0;
            System.Func<SectorMapSelectionItem, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.CollectCargoOrderButton.<ShowSectorMap>b__3_2()));
            if (t2 == 0) goto L_21D7EE0;
            MEM64(t2 + 0xE0) = x0;
            IL2CPP_WRITE_BARRIER((t2 + 0xE0), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            if (x0 == 0) goto L_21D7EE0;
            System.Action<object, SectorMapSelectionItem>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.CollectCargoOrderButton.SectorMapItemPicked()));
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21D7EE0;
            MEM64(MEM64(sectorMap + 0xB8) + 0x70) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(sectorMap + 0xB8) + 0x70), x0);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.RestrictNavigationAway(sectorMap); // tail call
            return;
            L_21D7EE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D7EE4 Offset: 0x21D7EE4
        private bool <ShowSectorMap>b__3_1(Unit unit)
        {
            if ((*(0x3B0C4AA) & 1) != 0) {
                x19 = unit;
                x20 = this;
                goto L_21D7F14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4AA) = 1;
            L_21D7F14:
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.PreferToShowUnitOnMap(unit, MEM64(this + 0x28));
            if ((t1 & 1) != 0) goto L_21D7F58;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = MEM64(this + 0x28);
                goto L_21D7F44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = MEM64(this + 0x28);
            L_21D7F44:
            t2 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderCollectTarget(x21, unit);
            if ((t2 & 1) == 0) goto L_21D7F68;
            L_21D7F58:
            return 1;
            L_21D7F68:
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21D7F84;
            }
            return Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsUnitOrdered(MEM64(this + 0x28), unit); // tail call
            L_21D7F84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D7F88 Offset: 0x21D7F88
        private bool <ShowSectorMap>b__3_2(SectorMapSelectionItem item)
        {
            if ((*(0x3B0C4AB) & 1) != 0) {
                x1 = item;
                x19 = item;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21D7FC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4AB) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21D7FC4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(item);
                x20 = MEM64(this + 0x28);
                goto L_21D7FDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(item);
            x20 = MEM64(this + 0x28);
            L_21D7FDC:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderCollectTarget(x20, x19); // tail call
        }
    }
}
