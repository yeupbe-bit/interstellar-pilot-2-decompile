// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 630
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class ProtectFleetOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21DF44C Offset: 0x21DF44C
        protected override bool ShouldBeInteractable()
        {
            if ((*(0x3B0C516) & 1) != 0) {
                x19 = this;
                goto L_21DF478;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Fleet>()));
            *(0x3B0C516) = 1;
            L_21DF478:
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21DF4A8;
            t2 = Pixelfactor.IP.UI.Screens.Orders.Buttons.ProtectFleetOrderButton.GetPickableFleets(this);
            t3 = System.Linq.Enumerable.Count<object>(t2);
            x0 = (t3 > 0 ? 1 : 0);
            goto L_21DF4AC;
            L_21DF4A8:
            x0 = 0;
            L_21DF4AC:
            return x0;
        }

        // RVA: 0x21DF56C Offset: 0x21DF56C
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C517) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21DF5C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen.FleetPickedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ProtectFleetOrderButton.OnFleetPicked()));
            IL2CPP_RUNTIME_CLASS_INIT("Select fleet to protect..." /* string literal */);
            *(0x3B0C517) = 1;
            L_21DF5C0:
            if (*(0x3B067FC) != 0) goto L_21DF5E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21DF5E0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21DF684;
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.ProtectFleetOrderButton.GetPickableFleets(this);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen.FleetPickedHandler));
            if (x0 == 0) goto L_21DF684;
            Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen.FleetPickedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ProtectFleetOrderButton.OnFleetPicked()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFleetPicker(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2, x0, 0, 0, "Select fleet to protect..." /* string literal */, 0); // tail call
            return;
            L_21DF684:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DF688 Offset: 0x21DF688
        private void OnFleetPicked(FleetPickerScreen sender, bool result, FleetPickerItem pickedFleet)
        {
            if ((*(0x3B0C518) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                x2 = result;
                x20 = pickedFleet;
                x21 = result;
                x3 = pickedFleet;
                goto L_21DF6CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorTarget));
            *(0x3B0C518) = 1;
            L_21DF6CC:
            local_c = 0;
            if ((result & 1) == 0) goto L_21DF7A0;
            if (pickedFleet == 0) goto L_21DF7B0;
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21DF7B0;
            }
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsFleetOrdered(MEM64(this + 0x28), MEM64(pickedFleet + 0x10));
            if ((t1 & 1) != 0) goto L_21DF7A0;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.SectorTarget));
            if (x0 == 0) goto L_21DF7B0;
            Pixelfactor.IP.Engine.SectorTarget.ctor(x0);
            MEM64(x0 + 0x38) = MEM64(pickedFleet + 0x10);
            IL2CPP_WRITE_BARRIER((x0 + 0x38), MEM64(pickedFleet + 0x10));
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x20 = 1;
                x21 = x0;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21DF75C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x20 = (1 != 0 ? 1 : 0);
            x21 = x0;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21DF75C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(this + 0x28);
                goto L_21DF770;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(this + 0x28);
            L_21DF770:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderProtectTarget(x22, x21, x20);
            if (MEM64(this + 0x30) == 0) goto L_21DF7A0;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21DF7A0:
            return;
            L_21DF7B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DF4B8 Offset: 0x21DF4B8
        private IEnumerable<Fleet> GetPickableFleets()
        {
            if ((*(0x3B0C519) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Func<Fleet, bool>));
                goto L_21DF508;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ProtectFleetOrderButton.<GetPickableFleets>b__3_0()));
            *(0x3B0C519) = 1;
            x20 = &slot(typeof(System.Func<Fleet, bool>));
            L_21DF508:
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.GetOrderedPlayerFleets(1);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21DF568;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ProtectFleetOrderButton.<GetPickableFleets>b__3_0()));
            return System.Linq.Enumerable.Where<object>(t1, x0); // tail call
            L_21DF568:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DF7B4 Offset: 0x21DF7B4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21DF7BC Offset: 0x21DF7BC
        private bool <GetPickableFleets>b__3_0(Fleet e)
        {
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                x1 = e;
                goto L_21DF7E0;
            }
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsFleetOrdered(MEM64(this + 0x28), e);
            return ((-t1) & 1);
            L_21DF7E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
