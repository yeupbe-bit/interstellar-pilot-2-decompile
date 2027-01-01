// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 601
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class EnterWormholeOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21D8FDC Offset: 0x21D8FDC
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21D9018;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21D9024;
            }
            if (MEM8(MEM64(this + 0x28) + 0x48) == 0) goto L_21D9018;
            if (MEM64(MEM64(this + 0x28) + 0x50) == 0) {
                x0 = t1;
                goto L_21D9024;
            }
            if (MEM64(MEM64(MEM64(this + 0x28) + 0x50) + 0xA0) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x28) + 0x50) + 0xA0);
                goto L_21D9024;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.HasDiscoveredAnyWormholes(MEM64(MEM64(MEM64(this + 0x28) + 0x50) + 0xA0)); // tail call
            L_21D9018:
            return 0;
            L_21D9024:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D9028 Offset: 0x21D9028
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C4BC) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21D9060;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.<OnButtonClick>b__1_0()));
            *(0x3B0C4BC) = 1;
            L_21D9060:
            if (*(0x3B067FC) != 0) goto L_21D9080;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21D9080:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21D90E8;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_21D90E8;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.<OnButtonClick>b__1_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0, 0); // tail call
            return;
            L_21D90E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D90EC Offset: 0x21D90EC
        private void SectorPicked(UniverseMapScreen sender, Sector selectedSector)
        {
            if ((*(0x3B0C4BD) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selectedSector;
                x20 = selectedSector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21D9140;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.<SectorPicked>b__2_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C4BD) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21D9140:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21D9150;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21D9150:
            t1 = UnityEngine.Object.op_Inequality(selectedSector, 0);
            if ((t1 & 1) == 0) goto L_21D91F0;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_21D9184;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21D9184:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21D9228;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapScreen>));
            if (x0 == 0) goto L_21D9228;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.<SectorPicked>b__2_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), selectedSector, x0); // tail call
            return;
            L_21D91F0:
            if (MEM64(this + 0x30) == 0) goto L_21D9218;
            goto MEM64(MEM64(this + 0x30) + 0x18); // indirect jump / switch
            L_21D9218:
            return;
            L_21D9228:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D922C Offset: 0x21D922C
        private void SectorMapWormholePicked(SectorMapForm sender, SectorMapSelectionItem selected)
        {
            if ((*(0x3B0C4BE) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selected;
                x20 = selected;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21D9274;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4BE) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21D9274:
            local_c = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(selected);
                goto L_21D928C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(selected);
            L_21D928C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21D9308;
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_21D92C8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x0 = t2;
            L_21D92C8:
            if (x20 == 0) goto L_21D9334;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = MEM64(x20 + 0xB8);
                x21 = MEM64(this + 0x28);
                x22 = 0x3b0c000;
                goto L_21D92F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = MEM64(x20 + 0xB8);
            x21 = MEM64(this + 0x28);
            x22 = 0x3b0c000;
            L_21D92F0:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderEnterWormhole(x21, x20, (x22 != 0 ? 1 : 0));
            L_21D9308:
            if (MEM64(this + 0x30) == 0) goto L_21D9324;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21D9324:
            return;
            L_21D9334:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D9338 Offset: 0x21D9338
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21D9340 Offset: 0x21D9340
        private void <OnButtonClick>b__1_0(UniverseMapScreen universeMap)
        {
            if ((*(0x3B0C4BF) & 1) != 0) {
                x0 = this;
                x1 = universeMap;
                x19 = universeMap;
                x20 = this;
                goto L_21D9398;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.SectorPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Select Sector" /* string literal */);
            *(0x3B0C4BF) = 1;
            L_21D9398:
            if (universeMap == 0) goto L_21D9458;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(universeMap, "Select Sector" /* string literal */);
            MEM8(universeMap + 0x158) = 1;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
                goto L_21D93DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
            L_21D93DC:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetPlayerUniverseMapPickableSectors();
            MEM64(universeMap + 0x108) = t1;
            IL2CPP_WRITE_BARRIER((universeMap + 0x108), t1);
            MEM8(universeMap + 0x118) = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21D9458;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.SectorPicked()));
            MEM64(universeMap + 0x120) = x0;
            IL2CPP_WRITE_BARRIER((universeMap + 0x120), x0);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SetSectorFromOrderTarget(universeMap, MEM64(this + 0x28));
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictNavigationAway(universeMap); // tail call
            return;
            L_21D9458:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D945C Offset: 0x21D945C
        private void <SectorPicked>b__2_0(SectorMapScreen sectorMap)
        {
            if ((*(0x3B0C4C0) & 1) != 0) {
                x0 = this;
                x1 = sectorMap;
                x19 = sectorMap;
                x20 = this;
                goto L_21D94E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.SectorMapWormholePicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.<SectorPicked>b__2_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorMapSelectionItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.<>c.<SectorPicked>b__2_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Select Wormhole" /* string literal */);
            *(0x3B0C4C0) = 1;
            L_21D94E8:
            if (sectorMap == 0) goto L_21D9668;
            if (MEM64(sectorMap + 0xB8) == 0) {
                x0 = MEM64(sectorMap + 0xB8);
                goto L_21D9668;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.set_Title(MEM64(sectorMap + 0xB8), "Select Wormhole" /* string literal */);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21D9668;
            MEM8(MEM64(sectorMap + 0xB8) + 0x68) = 1;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_21D9668;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.<SectorPicked>b__2_1()));
            if (MEM64(MEM64(sectorMap + 0xB8) + 0x58) == 0) goto L_21D9668;
            MEM64(MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xD0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xD0), x0);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21D9668;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.<>c);
                x21 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.<>c));
                goto L_21D9588;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.<>c);
            x21 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.<>c));
            L_21D9588:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21D95F0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
                goto L_21D95AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
            L_21D95AC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21D9668;
            System.Func<SectorMapSelectionItem, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.<>c.<SectorPicked>b__2_2()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_21D95F0:
            if (x21 == 0) goto L_21D9668;
            MEM64(x21 + 0xE0) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0xE0), x22);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            if (x0 == 0) goto L_21D9668;
            System.Action<object, SectorMapSelectionItem>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.EnterWormholeOrderButton.SectorMapWormholePicked()));
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21D9668;
            MEM64(MEM64(sectorMap + 0xB8) + 0x70) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(sectorMap + 0xB8) + 0x70), x0);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.RestrictNavigationAway(sectorMap); // tail call
            return;
            L_21D9668:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D966C Offset: 0x21D966C
        private bool <SectorPicked>b__2_1(Unit unit)
        {
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.PreferToShowUnitOnMap(unit, MEM64(this + 0x28));
            if ((t1 & 1) != 0) goto L_21D96AC;
            if (unit == 0) {
                x0 = t1;
                goto L_21D96D8;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t2 != 8) {
                x19 = unit;
                x20 = this;
                goto L_21D96BC;
            }
            L_21D96AC:
            return 1;
            L_21D96BC:
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21D96D8;
            }
            return Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsUnitOrdered(MEM64(this + 0x28), unit); // tail call
            L_21D96D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
