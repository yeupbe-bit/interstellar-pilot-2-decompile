// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 583
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class AttackOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21D5378 Offset: 0x21D5378
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21D53A8;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21D53B4;
            }
            if (MEM8(MEM64(this + 0x28) + 0x48) == 0) goto L_21D53A8;
            x0 = (MEM8(MEM64(this + 0x28) + 0x4B) != 0 ? 1 : 0);
            goto L_21D53AC;
            L_21D53A8:
            x0 = 0;
            L_21D53AC:
            return x0;
            L_21D53B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D53B8 Offset: 0x21D53B8
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C485) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21D53F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.AttackOrderButton.<OnButtonClick>b__1_0()));
            *(0x3B0C485) = 1;
            L_21D53F0:
            if (*(0x3B067FC) != 0) goto L_21D5410;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21D5410:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21D5478;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_21D5478;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.AttackOrderButton.<OnButtonClick>b__1_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0, 0); // tail call
            return;
            L_21D5478:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D547C Offset: 0x21D547C
        private void SectorPicked(UniverseMapScreen sender, Sector selectedSector)
        {
            if ((*(0x3B0C486) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selectedSector;
                x20 = selectedSector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21D54B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C486) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21D54B8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21D54C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21D54C8:
            t1 = UnityEngine.Object.op_Inequality(selectedSector, 0);
            if ((t1 & 1) == 0) goto L_21D54F4;
            Pixelfactor.IP.UI.Screens.Orders.Buttons.AttackOrderButton.ShowSectorMap(this, selectedSector); // tail call
            return;
            L_21D54F4:
            if (MEM64(this + 0x30) == 0) goto L_21D551C;
            goto MEM64(MEM64(this + 0x30) + 0x18); // indirect jump / switch
            L_21D551C:
            return;
        }

        // RVA: 0x21D552C Offset: 0x21D552C
        private void ShowSectorMap(Sector selectedSector)
        {
            if ((*(0x3B0C487) & 1) != 0) {
                x0 = this;
                x1 = selectedSector;
                x19 = selectedSector;
                x20 = this;
                goto L_21D556C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.AttackOrderButton.<ShowSectorMap>b__3_0()));
            *(0x3B0C487) = 1;
            L_21D556C:
            if (*(0x3B067FC) != 0) goto L_21D558C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21D558C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21D55F8;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapScreen>));
            if (x0 == 0) goto L_21D55F8;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.AttackOrderButton.<ShowSectorMap>b__3_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), selectedSector, x0); // tail call
            return;
            L_21D55F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D561C Offset: 0x21D561C
        private void SectorMapItemPicked(SectorMapForm sender, SectorMapSelectionItem selected)
        {
            if ((*(0x3B0C488) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selected;
                x20 = selected;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21D5664;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C488) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21D5664:
            local_c = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(selected);
                goto L_21D567C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(selected);
            L_21D567C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21D56F4;
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x21 = 1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21D56CC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x21 = (1 != 0 ? 1 : 0);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21D56CC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(this + 0x28);
                goto L_21D56E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(this + 0x28);
            L_21D56E0:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderAttackUnit(x22, x20, x21);
            L_21D56F4:
            if (MEM64(this + 0x30) == 0) goto L_21D5710;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21D5710:
            return;
        }

        // RVA: 0x21D5720 Offset: 0x21D5720
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21D5728 Offset: 0x21D5728
        private void <OnButtonClick>b__1_0(UniverseMapScreen universeMap)
        {
            if ((*(0x3B0C489) & 1) != 0) {
                x0 = this;
                x1 = universeMap;
                x19 = universeMap;
                x20 = this;
                goto L_21D5780;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.AttackOrderButton.SectorPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Select Sector" /* string literal */);
            *(0x3B0C489) = 1;
            L_21D5780:
            if (universeMap == 0) goto L_21D5840;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(universeMap, "Select Sector" /* string literal */);
            MEM8(universeMap + 0x158) = 1;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
                goto L_21D57C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
            L_21D57C4:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetPlayerUniverseMapPickableSectors();
            MEM64(universeMap + 0x108) = t1;
            IL2CPP_WRITE_BARRIER((universeMap + 0x108), t1);
            MEM8(universeMap + 0x118) = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21D5840;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.AttackOrderButton.SectorPicked()));
            MEM64(universeMap + 0x120) = x0;
            IL2CPP_WRITE_BARRIER((universeMap + 0x120), x0);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SetSectorFromOrderTarget(universeMap, MEM64(this + 0x28));
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictNavigationAway(universeMap); // tail call
            return;
            L_21D5840:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D5844 Offset: 0x21D5844
        private void <ShowSectorMap>b__3_0(SectorMapScreen sectorMap)
        {
            if ((*(0x3B0C48A) & 1) != 0) {
                x0 = this;
                x1 = sectorMap;
                x19 = sectorMap;
                x20 = this;
                goto L_21D58C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.AttackOrderButton.SectorMapItemPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.AttackOrderButton.<ShowSectorMap>b__3_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.AttackOrderButton.<ShowSectorMap>b__3_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorMapSelectionItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT("Select target to attack" /* string literal */);
            *(0x3B0C48A) = 1;
            L_21D58C0:
            if (sectorMap == 0) goto L_21D59E8;
            if (MEM64(sectorMap + 0xB8) == 0) {
                x0 = MEM64(sectorMap + 0xB8);
                goto L_21D59E8;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.set_Title(MEM64(sectorMap + 0xB8), "Select target to attack" /* string literal */);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21D59E8;
            MEM8(MEM64(sectorMap + 0xB8) + 0x68) = 1;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_21D59E8;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.AttackOrderButton.<ShowSectorMap>b__3_1()));
            if (MEM64(MEM64(sectorMap + 0xB8) + 0x58) == 0) goto L_21D59E8;
            MEM64(MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xD0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xD0), x0);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21D59E8;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorMapSelectionItem, bool>));
            if (x0 == 0) goto L_21D59E8;
            System.Func<SectorMapSelectionItem, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.AttackOrderButton.<ShowSectorMap>b__3_2()));
            if (MEM64(MEM64(sectorMap + 0xB8) + 0x58) == 0) goto L_21D59E8;
            MEM64(MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xE0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xE0), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            if (x0 == 0) goto L_21D59E8;
            System.Action<object, SectorMapSelectionItem>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.AttackOrderButton.SectorMapItemPicked()));
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21D59E8;
            MEM64(MEM64(sectorMap + 0xB8) + 0x70) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(sectorMap + 0xB8) + 0x70), x0);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.RestrictNavigationAway(sectorMap); // tail call
            return;
            L_21D59E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D59EC Offset: 0x21D59EC
        private bool <ShowSectorMap>b__3_1(Unit unit)
        {
            if ((*(0x3B0C48B) & 1) != 0) {
                x19 = unit;
                x20 = this;
                goto L_21D5A1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C48B) = 1;
            L_21D5A1C:
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.PreferToShowUnitOnMap(unit, MEM64(this + 0x28));
            if ((t1 & 1) == 0) goto L_21D5A40;
            return 1;
            L_21D5A40:
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = MEM64(this + 0x28);
                goto L_21D5A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = MEM64(this + 0x28);
            L_21D5A5C:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderAttackTarget(x20, unit); // tail call
        }

        // RVA: 0x21D5A74 Offset: 0x21D5A74
        private bool <ShowSectorMap>b__3_2(SectorMapSelectionItem item)
        {
            if ((*(0x3B0C48C) & 1) != 0) {
                x1 = item;
                x19 = item;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21D5AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C48C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21D5AB0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(item);
                x20 = MEM64(this + 0x28);
                goto L_21D5AC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(item);
            x20 = MEM64(this + 0x28);
            L_21D5AC8:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderAttackTarget(x20, x19); // tail call
        }
    }
}
