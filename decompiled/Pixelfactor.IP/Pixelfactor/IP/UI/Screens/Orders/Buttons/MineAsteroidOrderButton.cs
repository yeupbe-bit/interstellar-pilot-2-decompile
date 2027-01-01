// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 616
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class MineAsteroidOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21DC9E8 Offset: 0x21DC9E8
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21DCA18;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21DCA24;
            }
            if (MEM8(MEM64(this + 0x28) + 0x48) == 0) goto L_21DCA18;
            x0 = (MEM8(MEM64(this + 0x28) + 0x10) != 0 ? 1 : 0);
            goto L_21DCA1C;
            L_21DCA18:
            x0 = 0;
            L_21DCA1C:
            return x0;
            L_21DCA24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DCA28 Offset: 0x21DCA28
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C4EE) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21DCA60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.<OnButtonClick>b__1_0()));
            *(0x3B0C4EE) = 1;
            L_21DCA60:
            if (*(0x3B067FC) != 0) goto L_21DCA80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21DCA80:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21DCAE8;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_21DCAE8;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.<OnButtonClick>b__1_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0, 0); // tail call
            return;
            L_21DCAE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DCAEC Offset: 0x21DCAEC
        private void SectorPicked(UniverseMapScreen sender, Sector selectedSector)
        {
            if ((*(0x3B0C4EF) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selectedSector;
                x20 = selectedSector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21DCB28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C4EF) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21DCB28:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21DCB38;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21DCB38:
            t1 = UnityEngine.Object.op_Inequality(selectedSector, 0);
            if ((t1 & 1) == 0) goto L_21DCB64;
            Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.ShowSectorMap(this, selectedSector); // tail call
            return;
            L_21DCB64:
            if (MEM64(this + 0x30) == 0) goto L_21DCB8C;
            goto MEM64(MEM64(this + 0x30) + 0x18); // indirect jump / switch
            L_21DCB8C:
            return;
        }

        // RVA: 0x21DCB9C Offset: 0x21DCB9C
        private void ShowSectorMap(Sector selectedSector)
        {
            if ((*(0x3B0C4F0) & 1) != 0) {
                x0 = this;
                x1 = selectedSector;
                x19 = selectedSector;
                x20 = this;
                goto L_21DCBDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.<ShowSectorMap>b__3_0()));
            *(0x3B0C4F0) = 1;
            L_21DCBDC:
            if (*(0x3B067FC) != 0) goto L_21DCBFC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21DCBFC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21DCC68;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapScreen>));
            if (x0 == 0) goto L_21DCC68;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.<ShowSectorMap>b__3_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), selectedSector, x0); // tail call
            return;
            L_21DCC68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DCC6C Offset: 0x21DCC6C
        private void SectorMapItemPicked(SectorMapForm sender, SectorMapSelectionItem selected)
        {
            if ((*(0x3B0C4F1) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selected;
                x20 = selected;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21DCCB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4F1) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21DCCB4:
            local_c = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(selected);
                goto L_21DCCCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(selected);
            L_21DCCCC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21DCD70;
            if (x20 == 0) {
                x0 = t1;
                goto L_21DCD9C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x78);
                goto L_21DCCF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0x78);
            L_21DCCF8:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_21DCD70;
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x21 = 1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21DCD48;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x21 = (1 != 0 ? 1 : 0);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21DCD48:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(this + 0x28);
                goto L_21DCD5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(this + 0x28);
            L_21DCD5C:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderMineAsteroid(x22, x20, x21);
            L_21DCD70:
            if (MEM64(this + 0x30) == 0) goto L_21DCD8C;
            t4 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21DCD8C:
            return;
            L_21DCD9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DCDA0 Offset: 0x21DCDA0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21DCDA8 Offset: 0x21DCDA8
        private void <OnButtonClick>b__1_0(UniverseMapScreen universeMap)
        {
            if ((*(0x3B0C4F2) & 1) != 0) {
                x0 = this;
                x1 = universeMap;
                x19 = universeMap;
                x20 = this;
                goto L_21DCE18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.SectorPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Select Sector" /* string literal */);
            *(0x3B0C4F2) = 1;
            L_21DCE18:
            if (universeMap == 0) goto L_21DCF38;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(universeMap, "Select Sector" /* string literal */);
            MEM8(universeMap + 0x158) = 1;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
                goto L_21DCE5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
            L_21DCE5C:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetPlayerUniverseMapPickableSectors();
            MEM64(universeMap + 0x108) = t1;
            IL2CPP_WRITE_BARRIER((universeMap + 0x108), t1);
            MEM8(universeMap + 0x118) = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21DCF38;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.SectorPicked()));
            MEM64(universeMap + 0x120) = x0;
            IL2CPP_WRITE_BARRIER((universeMap + 0x120), x0);
            if (MEM64(this + 0x28) == 0) goto L_21DCF38;
            t2 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(MEM64(this + 0x28) + 0x40));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_21DCEEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_21DCEEC:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21DCF20;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SelectSector(universeMap, x20);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CenterOnSector(universeMap, x20);
            L_21DCF20:
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictNavigationAway(universeMap); // tail call
            return;
            L_21DCF38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DCF3C Offset: 0x21DCF3C
        private void <ShowSectorMap>b__3_0(SectorMapScreen sectorMap)
        {
            if ((*(0x3B0C4F3) & 1) != 0) {
                x0 = this;
                x1 = sectorMap;
                x19 = sectorMap;
                x20 = this;
                goto L_21DCFC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorMapSelectionItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.SectorMapItemPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.<ShowSectorMap>b__3_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.<>c.<ShowSectorMap>b__3_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Select mine target" /* string literal */);
            *(0x3B0C4F3) = 1;
            L_21DCFC8:
            if (sectorMap == 0) goto L_21DD148;
            if (MEM64(sectorMap + 0xB8) == 0) {
                x0 = MEM64(sectorMap + 0xB8);
                goto L_21DD148;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.set_Title(MEM64(sectorMap + 0xB8), "Select mine target" /* string literal */);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21DD148;
            MEM8(MEM64(sectorMap + 0xB8) + 0x68) = 1;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_21DD148;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.<ShowSectorMap>b__3_1()));
            if (MEM64(MEM64(sectorMap + 0xB8) + 0x58) == 0) goto L_21DD148;
            MEM64(MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xD0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xD0), x0);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21DD148;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.<>c);
                x21 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.<>c));
                goto L_21DD068;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.<>c);
            x21 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.<>c));
            L_21DD068:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21DD0D0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
                goto L_21DD08C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
            L_21DD08C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21DD148;
            System.Func<SectorMapSelectionItem, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.<>c.<ShowSectorMap>b__3_2()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_21DD0D0:
            if (x21 == 0) goto L_21DD148;
            MEM64(x21 + 0xE0) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0xE0), x22);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            if (x0 == 0) goto L_21DD148;
            System.Action<object, SectorMapSelectionItem>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MineAsteroidOrderButton.SectorMapItemPicked()));
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21DD148;
            MEM64(MEM64(sectorMap + 0xB8) + 0x70) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(sectorMap + 0xB8) + 0x70), x0);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.RestrictNavigationAway(sectorMap); // tail call
            return;
            L_21DD148:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DD14C Offset: 0x21DD14C
        private bool <ShowSectorMap>b__3_1(Unit unit)
        {
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.AlwaysShowUnitOnMap(unit);
            if ((t1 & 1) != 0) goto L_21DD184;
            if (unit == 0) {
                x0 = t1;
                goto L_21DD1B0;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t2 != 0x10) {
                x19 = unit;
                x20 = this;
                goto L_21DD194;
            }
            L_21DD184:
            return 1;
            L_21DD194:
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21DD1B0;
            }
            return Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsUnitOrdered(MEM64(this + 0x28), unit); // tail call
            L_21DD1B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
