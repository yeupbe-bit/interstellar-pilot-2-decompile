// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 590
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class CollectCargoInSectorOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21D763C Offset: 0x21D763C
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21D766C;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21D7678;
            }
            if (MEM8(MEM64(this + 0x28) + 0x48) == 0) goto L_21D766C;
            x0 = (MEM8(MEM64(this + 0x28) + 0x4D) != 0 ? 1 : 0);
            goto L_21D7670;
            L_21D766C:
            x0 = 0;
            L_21D7670:
            return x0;
            L_21D7678:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D767C Offset: 0x21D767C
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C4A1) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21D76B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.CollectCargoInSectorOrderButton.<OnButtonClick>b__1_0()));
            *(0x3B0C4A1) = 1;
            L_21D76B4:
            if (*(0x3B067FC) != 0) goto L_21D76D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21D76D4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21D773C;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_21D773C;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.CollectCargoInSectorOrderButton.<OnButtonClick>b__1_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0, 0); // tail call
            return;
            L_21D773C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D7740 Offset: 0x21D7740
        private void SectorPicked(UniverseMapScreen universeMapScreen, Sector sector)
        {
            if ((*(0x3B0C4A2) & 1) != 0) {
                x0 = this;
                x1 = universeMapScreen;
                x19 = this;
                x2 = sector;
                x20 = sector;
                x21 = universeMapScreen;
                goto L_21D7784;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4A2) = 1;
            L_21D7784:
            local_c = 0;
            if (universeMapScreen == 0) goto L_21D7858;
            MEM64(universeMapScreen + 0x120) = 0;
            IL2CPP_WRITE_BARRIER((universeMapScreen + 0x120), 0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_21D77B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_21D77B4:
            t1 = UnityEngine.Object.op_Inequality(sector, 0);
            if ((t1 & 1) == 0) goto L_21D782C;
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x21 = 1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21D7804;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x21 = (1 != 0 ? 1 : 0);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21D7804:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(this + 0x28);
                goto L_21D7818;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(this + 0x28);
            L_21D7818:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderScavenge(x22, sector, x21);
            L_21D782C:
            if (MEM64(this + 0x30) == 0) goto L_21D7848;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21D7848:
            return;
            L_21D7858:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D785C Offset: 0x21D785C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21D7864 Offset: 0x21D7864
        private void <OnButtonClick>b__1_0(UniverseMapScreen universeMap)
        {
            if ((*(0x3B0C4A3) & 1) != 0) {
                x0 = this;
                x1 = universeMap;
                x19 = universeMap;
                x20 = this;
                goto L_21D78BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.CollectCargoInSectorOrderButton.SectorPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Select Sector" /* string literal */);
            *(0x3B0C4A3) = 1;
            L_21D78BC:
            if (universeMap == 0) goto L_21D797C;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(universeMap, "Select Sector" /* string literal */);
            MEM8(universeMap + 0x158) = 1;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
                goto L_21D7900;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
            L_21D7900:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetPlayerUniverseMapPickableSectors();
            MEM64(universeMap + 0x108) = t1;
            IL2CPP_WRITE_BARRIER((universeMap + 0x108), t1);
            MEM8(universeMap + 0x118) = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21D797C;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.CollectCargoInSectorOrderButton.SectorPicked()));
            MEM64(universeMap + 0x120) = x0;
            IL2CPP_WRITE_BARRIER((universeMap + 0x120), x0);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SetSectorFromOrderTarget(universeMap, MEM64(this + 0x28));
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictNavigationAway(universeMap); // tail call
            return;
            L_21D797C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
