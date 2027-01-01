// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 622
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class MoveToSectorOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21DE240 Offset: 0x21DE240
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21DE268;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21DE274;
            }
            x0 = (MEM8(MEM64(this + 0x28) + 0x48) != 0 ? 1 : 0);
            goto L_21DE26C;
            L_21DE268:
            x0 = 0;
            L_21DE26C:
            return x0;
            L_21DE274:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DE278 Offset: 0x21DE278
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C503) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21DE2B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MoveToSectorOrderButton.<OnButtonClick>b__1_0()));
            *(0x3B0C503) = 1;
            L_21DE2B0:
            if (*(0x3B067FC) != 0) goto L_21DE2D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21DE2D0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21DE338;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_21DE338;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MoveToSectorOrderButton.<OnButtonClick>b__1_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0, 0); // tail call
            return;
            L_21DE338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DE33C Offset: 0x21DE33C
        private void SectorPicked(UniverseMapScreen universeMapScreen, Sector sector)
        {
            if ((*(0x3B0C504) & 1) != 0) {
                x0 = this;
                x1 = universeMapScreen;
                x19 = this;
                x2 = sector;
                x20 = sector;
                x21 = universeMapScreen;
                goto L_21DE380;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C504) = 1;
            L_21DE380:
            local_c = 0;
            if (universeMapScreen == 0) goto L_21DE454;
            MEM64(universeMapScreen + 0x120) = 0;
            IL2CPP_WRITE_BARRIER((universeMapScreen + 0x120), 0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_21DE3B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_21DE3B0:
            t1 = UnityEngine.Object.op_Inequality(sector, 0);
            if ((t1 & 1) == 0) goto L_21DE428;
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x21 = 1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21DE400;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x21 = (1 != 0 ? 1 : 0);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21DE400:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(this + 0x28);
                goto L_21DE414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(this + 0x28);
            L_21DE414:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderMoveToSector(x22, sector, x21);
            L_21DE428:
            if (MEM64(this + 0x30) == 0) goto L_21DE444;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21DE444:
            return;
            L_21DE454:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DE458 Offset: 0x21DE458
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21DE460 Offset: 0x21DE460
        private void <OnButtonClick>b__1_0(UniverseMapScreen universeMap)
        {
            if ((*(0x3B0C505) & 1) != 0) {
                x0 = this;
                x1 = universeMap;
                x19 = universeMap;
                x20 = this;
                goto L_21DE4C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MoveToSectorOrderButton.SectorPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Select Sector" /* string literal */);
            *(0x3B0C505) = 1;
            L_21DE4C4:
            if (universeMap == 0) goto L_21DE5A0;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(universeMap, "Select Sector" /* string literal */);
            MEM8(universeMap + 0x158) = 1;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
                goto L_21DE508;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = &slot(typeof(System.Action<UniverseMapScreen, Sector>));
            L_21DE508:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetPlayerUniverseMapPickableSectors();
            MEM64(universeMap + 0x108) = t1;
            IL2CPP_WRITE_BARRIER((universeMap + 0x108), t1);
            MEM8(universeMap + 0x118) = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21DE5A0;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MoveToSectorOrderButton.SectorPicked()));
            MEM64(universeMap + 0x120) = x0;
            IL2CPP_WRITE_BARRIER((universeMap + 0x120), x0);
            if (MEM64(this + 0x28) == 0) goto L_21DE5A0;
            t2 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(MEM64(this + 0x28) + 0x40));
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CenterOnSector(universeMap, t2);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictNavigationAway(universeMap); // tail call
            return;
            L_21DE5A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
