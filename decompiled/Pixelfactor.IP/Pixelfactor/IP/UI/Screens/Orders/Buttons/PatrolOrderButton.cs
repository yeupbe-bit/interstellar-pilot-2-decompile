// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 629
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class PatrolOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21DF1B0 Offset: 0x21DF1B0
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21DF1D8;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21DF1E4;
            }
            x0 = (MEM8(MEM64(this + 0x28) + 0x48) != 0 ? 1 : 0);
            goto L_21DF1DC;
            L_21DF1D8:
            x0 = 0;
            L_21DF1DC:
            return x0;
            L_21DF1E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DF1E8 Offset: 0x21DF1E8
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C513) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21DF220;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<PatrolOrderCreatorScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.PatrolOrderButton.<OnButtonClick>b__1_0()));
            *(0x3B0C513) = 1;
            L_21DF220:
            if (*(0x3B067FC) != 0) goto L_21DF240;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21DF240:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21DF2A4;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<PatrolOrderCreatorScreen>));
            if (x0 == 0) goto L_21DF2A4;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.PatrolOrderButton.<OnButtonClick>b__1_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowPatrolOrderCreatorScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0); // tail call
            return;
            L_21DF2A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DF2A8 Offset: 0x21DF2A8
        private void OnPatrolRouteConfirmed(IEnumerable<SectorTarget> patrolNodes, bool isLoop, bool repeat)
        {
            if ((*(0x3B0C514) & 1) != 0) {
                x1 = patrolNodes;
                x19 = this;
                x2 = isLoop;
                x20 = patrolNodes;
                x21 = repeat;
                x22 = isLoop;
                x3 = repeat;
                goto L_21DF2E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C514) = 1;
            L_21DF2E8:
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x23 = 1;
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21DF324;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x23 = (1 != 0 ? 1 : 0);
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21DF324:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x24 = MEM64(this + 0x28);
                goto L_21DF338;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x24 = MEM64(this + 0x28);
            L_21DF338:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderPatrol(x24, patrolNodes, (isLoop & 1), (repeat & 1), x23);
            if (MEM64(this + 0x30) == 0) goto L_21DF370;
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21DF370:
            return;
        }

        // RVA: 0x21DF384 Offset: 0x21DF384
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21DF38C Offset: 0x21DF38C
        private void <OnButtonClick>b__1_0(PatrolOrderCreatorScreen patrolOrderCreatorScreen)
        {
            if ((*(0x3B0C515) & 1) != 0) {
                x1 = patrolOrderCreatorScreen;
                x19 = patrolOrderCreatorScreen;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.OnPatrolRouteConfirmedHandler));
                goto L_21DF3E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.OnPatrolRouteConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.PatrolOrderButton.OnPatrolRouteConfirmed()));
            *(0x3B0C515) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.OnPatrolRouteConfirmedHandler));
            L_21DF3E0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21DF448;
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.OnPatrolRouteConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.PatrolOrderButton.OnPatrolRouteConfirmed()));
            if (patrolOrderCreatorScreen == 0) goto L_21DF448;
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.add_OnPatrolRouteConfirmed(patrolOrderCreatorScreen, x0);
            if (MEM64(this + 0x28) == 0) goto L_21DF448;
            t1 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(MEM64(this + 0x28) + 0x40));
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.SelectSector(patrolOrderCreatorScreen, t1); // tail call
            return;
            L_21DF448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
