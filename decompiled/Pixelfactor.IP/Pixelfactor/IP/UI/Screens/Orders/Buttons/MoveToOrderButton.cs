// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 621
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class MoveToOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21DDB34 Offset: 0x21DDB34
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21DDB5C;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21DDB68;
            }
            x0 = (MEM8(MEM64(this + 0x28) + 0x48) != 0 ? 1 : 0);
            goto L_21DDB60;
            L_21DDB5C:
            x0 = 0;
            L_21DDB60:
            return x0;
            L_21DDB68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DDB6C Offset: 0x21DDB6C
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C4FC) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21DDBA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MoveToOrderButton.<OnButtonClick>b__1_0()));
            *(0x3B0C4FC) = 1;
            L_21DDBA4:
            if (*(0x3B067FC) != 0) goto L_21DDBC4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21DDBC4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21DDC2C;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_21DDC2C;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MoveToOrderButton.<OnButtonClick>b__1_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0, 0); // tail call
            return;
            L_21DDC2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DDC30 Offset: 0x21DDC30
        private void SectorPicked(UniverseMapScreen sender, Sector selectedSector)
        {
            if ((*(0x3B0C4FD) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selectedSector;
                x20 = selectedSector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21DDC6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C4FD) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21DDC6C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21DDC7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21DDC7C:
            t1 = UnityEngine.Object.op_Inequality(selectedSector, 0);
            if ((t1 & 1) == 0) goto L_21DDCA8;
            Pixelfactor.IP.UI.Screens.Orders.Buttons.MoveToOrderButton.ShowSectorMap(this, selectedSector); // tail call
            return;
            L_21DDCA8:
            if (MEM64(this + 0x30) == 0) goto L_21DDCD0;
            goto MEM64(MEM64(this + 0x30) + 0x18); // indirect jump / switch
            L_21DDCD0:
            return;
        }

        // RVA: 0x21DDCE0 Offset: 0x21DDCE0
        private void ShowSectorMap(Sector selectedSector)
        {
            if ((*(0x3B0C4FE) & 1) != 0) {
                x0 = this;
                x1 = selectedSector;
                x19 = selectedSector;
                x20 = this;
                goto L_21DDD20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MoveToOrderButton.<ShowSectorMap>b__3_0()));
            *(0x3B0C4FE) = 1;
            L_21DDD20:
            if (*(0x3B067FC) != 0) goto L_21DDD40;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21DDD40:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21DDDAC;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapScreen>));
            if (x0 == 0) goto L_21DDDAC;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MoveToOrderButton.<ShowSectorMap>b__3_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), selectedSector, x0); // tail call
            return;
            L_21DDDAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DDDB0 Offset: 0x21DDDB0
        private void SectorMapItemPicked(SectorMapForm sender, SectorMapSelectionItem selected)
        {
            if ((*(0x3B0C4FF) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = selected;
                x20 = &slot(typeof(UnityEngine.Object));
                x21 = selected;
                goto L_21DDE08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorTarget));
            *(0x3B0C4FF) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21DDE08:
            local_2c = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.SectorTarget));
                x22 = MEM64(selected);
                goto L_21DDE28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SectorTarget));
            x22 = MEM64(selected);
            L_21DDE28:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21DDF3C;
            Pixelfactor.IP.Engine.SectorTarget.ctor(x0);
            if ((t1 & 1) == 0) {
                x20 = x0;
                goto L_21DDE7C;
            }
            MEM64(x0 + 0x40) = x22;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), x22);
            MEM8((x0 + 0x40) - 0x30) = 1;
            x20 = x0;
            goto L_21DDEA8;
            L_21DDE7C:
            MEM64(x20 + 0x30) = MEM64(x21 + 0x8);
            IL2CPP_WRITE_BARRIER((x20 + 0x30), MEM64(x21 + 0x8));
            local_0 = MEM64(x21);
            local_8 = MEM64(x21 + 0x8);
            MEM32((x20 + 0x30) - 0x14) = local_18;
            MEM64((x20 + 0x30) - 0x1C) = local_10;
            L_21DDEA8:
            local_2c = 1;
            if (MEM64(this + 0x38) == 0) {
                x21 = 1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21DDEE4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 0x2c), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x21 = (1 != 0 ? 1 : 0);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21DDEE4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(this + 0x28);
                goto L_21DDEF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(this + 0x28);
            L_21DDEF8:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderMoveToSectorTarget(x22, x20, x21);
            if (MEM64(this + 0x30) == 0) goto L_21DDF28;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21DDF28:
            return;
            L_21DDF3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DDF40 Offset: 0x21DDF40
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21DDF48 Offset: 0x21DDF48
        private void <OnButtonClick>b__1_0(UniverseMapScreen universeMap)
        {
            if ((*(0x3B0C500) & 1) != 0) {
                x0 = this;
                x1 = universeMap;
                x19 = universeMap;
                x20 = this;
                goto L_21DDFA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MoveToOrderButton.SectorPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Select Sector" /* string literal */);
            *(0x3B0C500) = 1;
            L_21DDFA0:
            if (universeMap == 0) goto L_21DE060;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(universeMap, "Select Sector" /* string literal */);
            MEM8(universeMap + 0x158) = 1;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
                goto L_21DDFE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
            L_21DDFE4:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetPlayerUniverseMapPickableSectors();
            MEM64(universeMap + 0x108) = t1;
            IL2CPP_WRITE_BARRIER((universeMap + 0x108), t1);
            MEM8(universeMap + 0x118) = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21DE060;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MoveToOrderButton.SectorPicked()));
            MEM64(universeMap + 0x120) = x0;
            IL2CPP_WRITE_BARRIER((universeMap + 0x120), x0);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SetSectorFromOrderTarget(universeMap, MEM64(this + 0x28));
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictNavigationAway(universeMap); // tail call
            return;
            L_21DE060:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DE064 Offset: 0x21DE064
        private void <ShowSectorMap>b__3_0(SectorMapScreen sectorMap)
        {
            if ((*(0x3B0C501) & 1) != 0) {
                x0 = this;
                x1 = sectorMap;
                x19 = sectorMap;
                x20 = this;
                goto L_21DE0C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorMapSelectionItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MoveToOrderButton.SectorMapItemPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MoveToOrderButton.<ShowSectorMap>b__3_1()));
            IL2CPP_RUNTIME_CLASS_INIT("Select target to move to" /* string literal */);
            *(0x3B0C501) = 1;
            L_21DE0C8:
            if (sectorMap == 0) goto L_21DE1A0;
            if (MEM64(sectorMap + 0xB8) == 0) {
                x0 = MEM64(sectorMap + 0xB8);
                goto L_21DE1A0;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.set_Title(MEM64(sectorMap + 0xB8), "Select target to move to" /* string literal */);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21DE1A0;
            MEM8(MEM64(sectorMap + 0xB8) + 0x68) = 1;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorMapSelectionItem, bool>));
            if (x0 == 0) goto L_21DE1A0;
            System.Func<SectorMapSelectionItem, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MoveToOrderButton.<ShowSectorMap>b__3_1()));
            if (MEM64(MEM64(sectorMap + 0xB8) + 0x58) == 0) goto L_21DE1A0;
            MEM64(MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xE0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xE0), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<SectorMapForm, SectorMapSelectionItem>));
            if (x0 == 0) goto L_21DE1A0;
            System.Action<object, SectorMapSelectionItem>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MoveToOrderButton.SectorMapItemPicked()));
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21DE1A0;
            MEM64(MEM64(sectorMap + 0xB8) + 0x70) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(sectorMap + 0xB8) + 0x70), x0);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.RestrictNavigationAway(sectorMap); // tail call
            return;
            L_21DE1A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DE1A4 Offset: 0x21DE1A4
        private bool <ShowSectorMap>b__3_1(SectorMapSelectionItem item)
        {
            if ((*(0x3B0C502) & 1) != 0) {
                x1 = item;
                x19 = item;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21DE1E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C502) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21DE1E0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(item);
                goto L_21DE1F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(item);
            L_21DE1F4:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_21DE210;
            x0 = t1;
            x8 = 1;
            goto L_21DE228;
            L_21DE210:
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21DE23C;
            }
            t2 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsUnitOrdered(MEM64(this + 0x28), MEM64(item));
            x0 = t2;
            x8 = (t2 ^ 1);
            L_21DE228:
            return (x8 & 1);
            L_21DE23C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
