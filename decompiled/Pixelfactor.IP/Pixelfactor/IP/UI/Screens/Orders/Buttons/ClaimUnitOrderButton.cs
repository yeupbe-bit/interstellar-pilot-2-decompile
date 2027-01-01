// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 588
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class ClaimUnitOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21D676C Offset: 0x21D676C
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21D6794;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21D67A0;
            }
            x0 = (MEM8(MEM64(this + 0x28) + 0x48) != 0 ? 1 : 0);
            goto L_21D6798;
            L_21D6794:
            x0 = 0;
            L_21D6798:
            return x0;
            L_21D67A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D67A4 Offset: 0x21D67A4
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C498) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21D67DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<OnButtonClick>b__1_0()));
            *(0x3B0C498) = 1;
            L_21D67DC:
            if (*(0x3B067FC) != 0) goto L_21D67FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21D67FC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21D6864;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_21D6864;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<OnButtonClick>b__1_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0, 0); // tail call
            return;
            L_21D6864:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D6868 Offset: 0x21D6868
        private void SectorPicked(UniverseMapScreen sender, Sector selectedSector)
        {
            if ((*(0x3B0C499) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selectedSector;
                x20 = selectedSector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21D68A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C499) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21D68A4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21D68B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21D68B4:
            t1 = UnityEngine.Object.op_Inequality(selectedSector, 0);
            if ((t1 & 1) == 0) goto L_21D68E0;
            Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.ShowSectorMap(this, selectedSector); // tail call
            return;
            L_21D68E0:
            if (MEM64(this + 0x30) == 0) goto L_21D6908;
            goto MEM64(MEM64(this + 0x30) + 0x18); // indirect jump / switch
            L_21D6908:
            return;
        }

        // RVA: 0x21D6918 Offset: 0x21D6918
        private void ShowSectorMap(Sector selectedSector)
        {
            if ((*(0x3B0C49A) & 1) != 0) {
                x0 = this;
                x1 = selectedSector;
                x19 = selectedSector;
                x20 = this;
                goto L_21D6958;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<ShowSectorMap>b__3_0()));
            *(0x3B0C49A) = 1;
            L_21D6958:
            if (*(0x3B067FC) != 0) goto L_21D6978;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21D6978:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21D69E4;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapScreen>));
            if (x0 == 0) goto L_21D69E4;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<ShowSectorMap>b__3_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), selectedSector, x0); // tail call
            return;
            L_21D69E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D69E8 Offset: 0x21D69E8
        private void SectorMapItemPicked(SectorMapForm sender, SectorMapSelectionItem selected)
        {
            if ((*(0x3B0C49B) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selected;
                x20 = selected;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21D6A30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C49B) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21D6A30:
            local_c = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(selected);
                goto L_21D6A48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(selected);
            L_21D6A48:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21D6AC0;
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x21 = 1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21D6A98;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x21 = (1 != 0 ? 1 : 0);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21D6A98:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(this + 0x28);
                goto L_21D6AAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(this + 0x28);
            L_21D6AAC:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderClaimUnit(x22, x20, x21);
            L_21D6AC0:
            if (MEM64(this + 0x30) == 0) goto L_21D6ADC;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21D6ADC:
            return;
        }

        // RVA: 0x21D6AEC Offset: 0x21D6AEC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21D6AF4 Offset: 0x21D6AF4
        private void <OnButtonClick>b__1_0(UniverseMapScreen universeMap)
        {
            if ((*(0x3B0C49C) & 1) != 0) {
                x0 = this;
                x1 = universeMap;
                x19 = universeMap;
                x20 = this;
                goto L_21D6B4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.SectorPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Select Sector" /* string literal */);
            *(0x3B0C49C) = 1;
            L_21D6B4C:
            if (universeMap == 0) goto L_21D6C0C;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(universeMap, "Select Sector" /* string literal */);
            MEM8(universeMap + 0x158) = 1;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
                goto L_21D6B90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
            L_21D6B90:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetPlayerUniverseMapPickableSectors();
            MEM64(universeMap + 0x108) = t1;
            IL2CPP_WRITE_BARRIER((universeMap + 0x108), t1);
            MEM8(universeMap + 0x118) = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21D6C0C;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.SectorPicked()));
            MEM64(universeMap + 0x120) = x0;
            IL2CPP_WRITE_BARRIER((universeMap + 0x120), x0);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SetSectorFromOrderTarget(universeMap, MEM64(this + 0x28));
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictNavigationAway(universeMap); // tail call
            return;
            L_21D6C0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D6C10 Offset: 0x21D6C10
        private void <ShowSectorMap>b__3_0(SectorMapScreen sectorMapScreen)
        {
            if ((*(0x3B0C49D) & 1) != 0) {
                x0 = this;
                x1 = sectorMapScreen;
                x19 = sectorMapScreen;
                x20 = this;
                goto L_21D6CA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.SectorMapItemPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<ShowSectorMap>b__3_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorMapSelectionItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<>c.<ShowSectorMap>b__3_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<>c.<ShowSectorMap>b__3_3()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Select target to claim" /* string literal */);
            *(0x3B0C49D) = 1;
            L_21D6CA8:
            if (sectorMapScreen == 0) goto L_21D6EE4;
            if (MEM64(sectorMapScreen + 0xB8) == 0) {
                x0 = MEM64(sectorMapScreen + 0xB8);
                goto L_21D6EE4;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.set_Title(MEM64(sectorMapScreen + 0xB8), "Select target to claim" /* string literal */);
            if (MEM64(sectorMapScreen + 0xB8) == 0) goto L_21D6EE4;
            MEM8(MEM64(sectorMapScreen + 0xB8) + 0x68) = 1;
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.get_SectorMap(sectorMapScreen);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_21D6EE4;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<ShowSectorMap>b__3_1()));
            if (t1 == 0) goto L_21D6EE4;
            MEM64(t1 + 0xD0) = x0;
            IL2CPP_WRITE_BARRIER((t1 + 0xD0), x0);
            t2 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.get_SectorMap(sectorMapScreen);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<>c) + 0xE0) != 0) {
                x0 = t2;
                x21 = t2;
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<>c));
                x25 = &slot(typeof(System.Func<Unit, bool>));
                x8 = typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<>c);
                goto L_21D6D60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<>c));
            x21 = t2;
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<>c));
            x25 = &slot(typeof(System.Func<Unit, bool>));
            x8 = typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<>c);
            L_21D6D60:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_21D6DC4;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_21D6D80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x24);
            L_21D6D80:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_21D6EE4;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<>c.<ShowSectorMap>b__3_2()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_21D6DC4:
            if (x21 == 0) goto L_21D6EE4;
            MEM64(x21 + 0xC8) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0xC8), x22);
            if (MEM64(sectorMapScreen + 0xB8) == 0) goto L_21D6EE4;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x21 = MEM64(MEM64(sectorMapScreen + 0xB8) + 0x58);
                goto L_21D6DF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            x21 = MEM64(MEM64(sectorMapScreen + 0xB8) + 0x58);
            L_21D6DF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21D6E60;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
                goto L_21D6E1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
            L_21D6E1C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21D6EE4;
            System.Func<SectorMapSelectionItem, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.<>c.<ShowSectorMap>b__3_3()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x10), x0);
            x22 = x0;
            L_21D6E60:
            if (x21 == 0) goto L_21D6EE4;
            MEM64(x21 + 0xE0) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0xE0), x22);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            if (x0 == 0) goto L_21D6EE4;
            System.Action<object, SectorMapSelectionItem>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ClaimUnitOrderButton.SectorMapItemPicked()));
            if (MEM64(sectorMapScreen + 0xB8) == 0) goto L_21D6EE4;
            MEM64(MEM64(sectorMapScreen + 0xB8) + 0x70) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(sectorMapScreen + 0xB8) + 0x70), x0);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.RestrictNavigationAway(sectorMapScreen);
            Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButtonHelper.OnShowedSectorMapForOrderTarget(MEM64(this + 0x28), sectorMapScreen); // tail call
            return;
            L_21D6EE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D6FF8 Offset: 0x21D6FF8
        private bool <ShowSectorMap>b__3_1(Unit unit)
        {
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.AlwaysShowUnitOnMap(unit);
            if ((t1 & 1) != 0) goto L_21D7030;
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21D7054;
            }
            t2 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsUnitOrdered(MEM64(this + 0x28), unit);
            if ((t2 & 1) == 0) {
                x19 = unit;
                goto L_21D7040;
            }
            L_21D7030:
            return 1;
            L_21D7040:
            return Pixelfactor.IP.Engine.Claiming.ClaimUnitHelper.CanClaimUnit(unit); // tail call
            L_21D7054:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
