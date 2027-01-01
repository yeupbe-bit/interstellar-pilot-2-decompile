// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 586
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class BuildStationOrderButton : OrderButton
    {
        // ---- Fields ----
        private BuildModeItemWrapper itemToBuild; // 0x48

        // ---- Methods ----

        // RVA: 0x21D5BEC Offset: 0x21D5BEC
        protected override bool ShouldBeInteractable()
        {
            if ((*(0x3B0C48E) & 1) != 0) {
                x19 = this;
                goto L_21D5C18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C48E) = 1;
            L_21D5C18:
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21D5C78;
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21D5CA0;
            }
            if (MEM8(MEM64(this + 0x28) + 0x48) == 0) goto L_21D5C78;
            t2 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.get_SingleFleet(MEM64(this + 0x28));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_21D5C5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_21D5C5C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21D5C88;
            x0 = 1;
            goto L_21D5C7C;
            L_21D5C78:
            x0 = 0;
            L_21D5C7C:
            return x0;
            L_21D5C88:
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21D5CA0;
            }
            return Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.get_IsSingleUnitWithoutFleet(MEM64(this + 0x28)); // tail call
            L_21D5CA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D5CC0 Offset: 0x21D5CC0
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C48F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21D5CF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.BuildModeItemSelectedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.BuildModeScreenItemSelected()));
            *(0x3B0C48F) = 1;
            L_21D5CF8:
            if (*(0x3B067FC) != 0) goto L_21D5D18;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21D5D18:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21D5D7C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.BuildModeItemSelectedHandler));
            if (x0 == 0) goto L_21D5D7C;
            Pixelfactor.IP.UI.Screens.BuildMode.BuildModeScreen.BuildModeItemSelectedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.BuildModeScreenItemSelected()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomBuildModeScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0); // tail call
            return;
            L_21D5D7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D5D80 Offset: 0x21D5D80
        private void BuildModeScreenItemSelected(BuildModeScreen buildModeScreen, BuildModeItemWrapper buildModeItemWrapper)
        {
            if ((*(0x3B0C490) & 1) != 0) {
                x19 = this;
                x2 = buildModeItemWrapper;
                x20 = buildModeItemWrapper;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21D5DD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.<BuildModeScreenItemSelected>b__3_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C490) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21D5DD4:
            this.itemToBuild = buildModeItemWrapper;
            IL2CPP_WRITE_BARRIER((this + 0x48), buildModeItemWrapper);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21D5DF4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21D5DF4:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_21D5E14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_21D5E14:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21D5E28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21D5E28:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21D5FBC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_21D5FBC;
            }
            if (MEM8(x22 + 0x7FB) != 0) {
                x23 = MEM32(t1 + 0x160);
                goto L_21D5E60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            x23 = MEM32(t1 + 0x160);
            L_21D5E60:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21D5E74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21D5E74:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21D5FBC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (buildModeItemWrapper == 0) {
                x0 = t2;
                goto L_21D5FBC;
            }
            t3 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper.GetCost(buildModeItemWrapper, 0, t2);
            if (x23 >= t3) goto L_21D5F10;
            if (*(0x3B067FC) != 0) goto L_21D5EC8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21D5EC8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_21D5FBC;
            }
            Pixelfactor.IP.UI.UIController.ShowInsufficientCreditsMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)));
            if (MEM64(this + 0x30) == 0) goto L_21D5F20;
            goto MEM64(MEM64(this + 0x30) + 0x18); // indirect jump / switch
            L_21D5F10:
            t4 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.ShowStoreScreenIfRequiresIAP(MEM64(x20 + 0x18));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21D5F30;
            }
            L_21D5F20:
            return;
            L_21D5F30:
            if (*(0x3B067FC) != 0) goto L_21D5F50;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21D5F50:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21D5FBC;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_21D5FBC;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.<BuildModeScreenItemSelected>b__3_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0, 0); // tail call
            return;
            L_21D5FBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D5FC0 Offset: 0x21D5FC0
        private void SectorPicked(UniverseMapScreen sender, Sector selectedSector)
        {
            if ((*(0x3B0C491) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selectedSector;
                x20 = selectedSector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21D5FFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C491) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21D5FFC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21D600C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21D600C:
            t1 = UnityEngine.Object.op_Inequality(selectedSector, 0);
            if ((t1 & 1) == 0) goto L_21D6038;
            Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.ShowSectorMap(this, selectedSector); // tail call
            return;
            L_21D6038:
            if (MEM64(this + 0x30) == 0) goto L_21D6060;
            goto MEM64(MEM64(this + 0x30) + 0x18); // indirect jump / switch
            L_21D6060:
            return;
        }

        // RVA: 0x21D6070 Offset: 0x21D6070
        private void ShowSectorMap(Sector selectedSector)
        {
            if ((*(0x3B0C492) & 1) != 0) {
                x0 = this;
                x1 = selectedSector;
                x19 = selectedSector;
                x20 = this;
                goto L_21D60B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.<ShowSectorMap>b__5_0()));
            *(0x3B0C492) = 1;
            L_21D60B0:
            if (*(0x3B067FC) != 0) goto L_21D60D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21D60D0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21D613C;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapScreen>));
            if (x0 == 0) goto L_21D613C;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.<ShowSectorMap>b__5_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), selectedSector, x0); // tail call
            return;
            L_21D613C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D6140 Offset: 0x21D6140
        private void SectorMapItemPicked(SectorMapForm sender, SectorMapSelectionItem selected)
        {
            if ((*(0x3B0C493) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                x2 = selected;
                x20 = selected;
                goto L_21D61A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C493) = 1;
            L_21D61A8:
            local_8 = 0;
            local_4 = 0;
            if (this.itemToBuild == 0) goto L_21D63C4;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator) + 0xE0) != 0) {
                f10 = MEM32(selected + 0x18);
                f8 = MEM32(selected + 0x10);
                f9 = MEM32(selected + 0x14);
                x21 = MEM64(this.itemToBuild + 0x18);
                x22 = MEM64(selected + 0x8);
                goto L_21D61E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            f10 = MEM32(selected + 0x18);
            f8 = MEM32(selected + 0x10);
            f9 = MEM32(selected + 0x14);
            x21 = MEM64(this.itemToBuild + 0x18);
            x22 = MEM64(selected + 0x8);
            L_21D61E0:
            t1 = Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator.CanBuild(x21, x22, (sp + 8), 0);
            if ((t1 & 1) == 0) goto L_21D634C;
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21D63C4;
            }
            t2 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.get_SingleFleet(MEM64(this + 0x28));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t2;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21D6234;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t2;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21D6234:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) == 0) goto L_21D6280;
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21D63C4;
            }
            t4 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.get_SingleUnitWithoutFleet(MEM64(this + 0x28));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t4;
                goto L_21D6270;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t4;
            L_21D6270:
            t5 = UnityEngine.Object.op_Implicit(x21);
            if ((t5 & 1) == 0) goto L_21D632C;
            L_21D6280:
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21D63C4;
            }
            t6 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(MEM64(this + 0x28));
            t7 = System.Linq.Enumerable.First<object>(t6);
            local_4 = 1;
            if (MEM64(this + 0x38) == 0) {
                x0 = t7;
                x21 = t7;
                goto L_21D62CC;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 4), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x0 = t8;
            x21 = t7;
            L_21D62CC:
            if (this.itemToBuild == 0) goto L_21D63C4;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                f10 = MEM32(selected + 0x10);
                f8 = MEM32(selected + 0x18);
                f9 = MEM32(selected + 0x14);
                x22 = MEM64(this.itemToBuild + 0x10);
                x23 = MEM64(selected + 0x8);
                x24 = MEM64(this.itemToBuild + 0x18);
                goto L_21D6300;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            f10 = MEM32(selected + 0x10);
            f8 = MEM32(selected + 0x18);
            f9 = MEM32(selected + 0x14);
            x22 = MEM64(this.itemToBuild + 0x10);
            x23 = MEM64(selected + 0x8);
            x24 = MEM64(this.itemToBuild + 0x18);
            L_21D6300:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderBuildStation(x21, x24, x22, x23, (selected != 0 ? 1 : 0), 0);
            L_21D632C:
            if (MEM64(this + 0x30) == 0) goto L_21D63A4;
            t9 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            goto L_21D63A4;
            L_21D634C:
            if (*(0x3B067FC) != 0) goto L_21D636C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21D636C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_21D63C4;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), 0, 1, 0, 1, 0, 0x202);
            L_21D63A4:
            return;
            L_21D63C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D63C8 Offset: 0x21D63C8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21D63D0 Offset: 0x21D63D0
        private void <BuildModeScreenItemSelected>b__3_0(UniverseMapScreen universeMap)
        {
            if ((*(0x3B0C494) & 1) != 0) {
                x0 = this;
                x1 = universeMap;
                x19 = universeMap;
                x20 = this;
                goto L_21D6428;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.SectorPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Select sector to build in" /* string literal */);
            *(0x3B0C494) = 1;
            L_21D6428:
            if (universeMap == 0) goto L_21D64E8;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(universeMap, "Select sector to build in" /* string literal */);
            MEM8(universeMap + 0x158) = 1;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
                goto L_21D646C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
            L_21D646C:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetPlayerUniverseMapPickableSectors();
            MEM64(universeMap + 0x108) = t1;
            IL2CPP_WRITE_BARRIER((universeMap + 0x108), t1);
            MEM8(universeMap + 0x118) = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21D64E8;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.SectorPicked()));
            MEM64(universeMap + 0x120) = x0;
            IL2CPP_WRITE_BARRIER((universeMap + 0x120), x0);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SetSectorFromOrderTarget(universeMap, MEM64(this + 0x28));
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictNavigationAway(universeMap); // tail call
            return;
            L_21D64E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D64EC Offset: 0x21D64EC
        private void <ShowSectorMap>b__5_0(SectorMapScreen sectorMap)
        {
            if ((*(0x3B0C495) & 1) != 0) {
                x0 = this;
                x1 = sectorMap;
                x19 = sectorMap;
                x20 = this;
                goto L_21D6560;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.SectorMapItemPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorMapSelectionItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.<>c.<ShowSectorMap>b__5_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Select build location" /* string literal */);
            *(0x3B0C495) = 1;
            L_21D6560:
            if (sectorMap == 0) goto L_21D6690;
            if (MEM64(sectorMap + 0xB8) == 0) {
                x0 = MEM64(sectorMap + 0xB8);
                goto L_21D6690;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.set_Title(MEM64(sectorMap + 0xB8), "Select build location" /* string literal */);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21D6690;
            MEM8(MEM64(sectorMap + 0xB8) + 0x68) = 1;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.<>c);
                x21 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.<>c));
                goto L_21D65B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.<>c);
            x21 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.<>c));
            L_21D65B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21D6618;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
                goto L_21D65D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
            L_21D65D4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21D6690;
            System.Func<SectorMapSelectionItem, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.<>c.<ShowSectorMap>b__5_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_21D6618:
            if (x21 == 0) goto L_21D6690;
            MEM64(x21 + 0xE0) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0xE0), x22);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            if (x0 == 0) goto L_21D6690;
            System.Action<object, SectorMapSelectionItem>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.BuildStationOrderButton.SectorMapItemPicked()));
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21D6690;
            MEM64(MEM64(sectorMap + 0xB8) + 0x70) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(sectorMap + 0xB8) + 0x70), x0);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.RestrictNavigationAway(sectorMap); // tail call
            return;
            L_21D6690:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
