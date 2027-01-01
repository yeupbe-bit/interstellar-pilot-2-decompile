// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 604
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class FollowCustomOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21D9C6C Offset: 0x21D9C6C
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C4C7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21D9CA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.FollowCustomOrderButton.<OnButtonClick>b__0_0()));
            *(0x3B0C4C7) = 1;
            L_21D9CA4:
            if (*(0x3B067FC) != 0) goto L_21D9CC4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21D9CC4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21D9D2C;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_21D9D2C;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.FollowCustomOrderButton.<OnButtonClick>b__0_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0, 0); // tail call
            return;
            L_21D9D2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D9D30 Offset: 0x21D9D30
        private void SectorPicked(UniverseMapScreen sender, Sector selectedSector)
        {
            if ((*(0x3B0C4C8) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selectedSector;
                x20 = selectedSector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21D9D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C4C8) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21D9D6C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21D9D7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21D9D7C:
            t1 = UnityEngine.Object.op_Inequality(selectedSector, 0);
            if ((t1 & 1) == 0) goto L_21D9DA8;
            Pixelfactor.IP.UI.Screens.Orders.Buttons.FollowCustomOrderButton.ShowSectorMap(this, selectedSector); // tail call
            return;
            L_21D9DA8:
            if (MEM64(this + 0x30) == 0) goto L_21D9DD0;
            goto MEM64(MEM64(this + 0x30) + 0x18); // indirect jump / switch
            L_21D9DD0:
            return;
        }

        // RVA: 0x21D9DE0 Offset: 0x21D9DE0
        private void ShowSectorMap(Sector selectedSector)
        {
            if ((*(0x3B0C4C9) & 1) != 0) {
                x0 = this;
                x1 = selectedSector;
                x19 = selectedSector;
                x20 = this;
                goto L_21D9E20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.FollowCustomOrderButton.<ShowSectorMap>b__2_0()));
            *(0x3B0C4C9) = 1;
            L_21D9E20:
            if (*(0x3B067FC) != 0) goto L_21D9E40;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21D9E40:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21D9EAC;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapScreen>));
            if (x0 == 0) goto L_21D9EAC;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.FollowCustomOrderButton.<ShowSectorMap>b__2_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), selectedSector, x0); // tail call
            return;
            L_21D9EAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D9EB0 Offset: 0x21D9EB0
        private void SectorMapItemPicked(SectorMapForm sender, SectorMapSelectionItem selected)
        {
            if ((*(0x3B0C4CA) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selected;
                x20 = selected;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21D9EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4CA) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21D9EF8:
            local_c = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(selected);
                goto L_21D9F10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(selected);
            L_21D9F10:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21D9F88;
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x21 = 1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21D9F60;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x21 = (1 != 0 ? 1 : 0);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21D9F60:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(this + 0x28);
                goto L_21D9F74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(this + 0x28);
            L_21D9F74:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderFollowTarget(x22, x20, x21);
            L_21D9F88:
            if (MEM64(this + 0x30) == 0) goto L_21D9FA4;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21D9FA4:
            return;
        }

        // RVA: 0x21D9FB4 Offset: 0x21D9FB4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21D9FBC Offset: 0x21D9FBC
        private void <OnButtonClick>b__0_0(UniverseMapScreen universeMap)
        {
            if ((*(0x3B0C4CB) & 1) != 0) {
                x0 = this;
                x1 = universeMap;
                x19 = universeMap;
                x20 = this;
                goto L_21DA020;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.FollowCustomOrderButton.SectorPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Select Sector" /* string literal */);
            *(0x3B0C4CB) = 1;
            L_21DA020:
            if (universeMap == 0) goto L_21DA154;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(universeMap, "Select Sector" /* string literal */);
            MEM8(universeMap + 0x158) = 1;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
                goto L_21DA064;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
            L_21DA064:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetPlayerUniverseMapPickableSectors();
            MEM64(universeMap + 0x108) = t1;
            IL2CPP_WRITE_BARRIER((universeMap + 0x108), t1);
            MEM8(universeMap + 0x118) = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21DA154;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.FollowCustomOrderButton.SectorPicked()));
            MEM64(universeMap + 0x120) = x0;
            IL2CPP_WRITE_BARRIER((universeMap + 0x120), x0);
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21DA154;
            }
            t2 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.get_SingleSector(MEM64(this + 0x28));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t2;
                goto L_21DA0E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t2;
            L_21DA0E8:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_21DA13C;
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21DA154;
            }
            t4 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.get_SingleSector(MEM64(this + 0x28));
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SelectSector(universeMap, t4);
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21DA154;
            }
            t5 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.get_SingleSector(MEM64(this + 0x28));
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CenterOnSector(universeMap, t5);
            L_21DA13C:
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictNavigationAway(universeMap); // tail call
            return;
            L_21DA154:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DA158 Offset: 0x21DA158
        private void <ShowSectorMap>b__2_0(SectorMapScreen sectorMap)
        {
            if ((*(0x3B0C4CC) & 1) != 0) {
                x0 = this;
                x1 = sectorMap;
                x19 = sectorMap;
                x20 = this;
                goto L_21DA1D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.FollowCustomOrderButton.SectorMapItemPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.FollowCustomOrderButton.<ShowSectorMap>b__2_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.FollowCustomOrderButton.<ShowSectorMap>b__2_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorMapSelectionItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT("Select target to follow" /* string literal */);
            *(0x3B0C4CC) = 1;
            L_21DA1D4:
            if (sectorMap == 0) goto L_21DA2FC;
            if (MEM64(sectorMap + 0xB8) == 0) {
                x0 = MEM64(sectorMap + 0xB8);
                goto L_21DA2FC;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.set_Title(MEM64(sectorMap + 0xB8), "Select target to follow" /* string literal */);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21DA2FC;
            MEM8(MEM64(sectorMap + 0xB8) + 0x68) = 1;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_21DA2FC;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.FollowCustomOrderButton.<ShowSectorMap>b__2_1()));
            if (MEM64(MEM64(sectorMap + 0xB8) + 0x58) == 0) goto L_21DA2FC;
            MEM64(MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xD0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xD0), x0);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21DA2FC;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorMapSelectionItem, bool>));
            if (x0 == 0) goto L_21DA2FC;
            System.Func<SectorMapSelectionItem, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.FollowCustomOrderButton.<ShowSectorMap>b__2_2()));
            if (MEM64(MEM64(sectorMap + 0xB8) + 0x58) == 0) goto L_21DA2FC;
            MEM64(MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xE0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xE0), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            if (x0 == 0) goto L_21DA2FC;
            System.Action<object, SectorMapSelectionItem>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.FollowCustomOrderButton.SectorMapItemPicked()));
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21DA2FC;
            MEM64(MEM64(sectorMap + 0xB8) + 0x70) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(sectorMap + 0xB8) + 0x70), x0);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.RestrictNavigationAway(sectorMap); // tail call
            return;
            L_21DA2FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DA300 Offset: 0x21DA300
        private bool <ShowSectorMap>b__2_1(Unit unit)
        {
            if ((*(0x3B0C4CD) & 1) != 0) {
                x19 = unit;
                x20 = this;
                goto L_21DA330;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4CD) = 1;
            L_21DA330:
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.PreferToShowUnitOnMap(unit, MEM64(this + 0x28));
            if ((t1 & 1) == 0) goto L_21DA354;
            return 1;
            L_21DA354:
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = MEM64(this + 0x28);
                goto L_21DA370;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = MEM64(this + 0x28);
            L_21DA370:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.CanFleetFollowTarget(x20, unit); // tail call
        }

        // RVA: 0x21DA388 Offset: 0x21DA388
        private bool <ShowSectorMap>b__2_2(SectorMapSelectionItem item)
        {
            if ((*(0x3B0C4CE) & 1) != 0) {
                x1 = item;
                x19 = item;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21DA3C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4CE) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21DA3C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(item);
                x20 = MEM64(this + 0x28);
                goto L_21DA3DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(item);
            x20 = MEM64(this + 0x28);
            L_21DA3DC:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.CanFleetFollowTarget(x20, x19); // tail call
        }
    }
}
