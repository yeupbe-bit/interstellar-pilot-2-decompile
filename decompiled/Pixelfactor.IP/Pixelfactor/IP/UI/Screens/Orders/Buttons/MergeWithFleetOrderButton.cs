// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 614
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class MergeWithFleetOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21DC60C Offset: 0x21DC60C
        protected override bool ShouldBeInteractable()
        {
            if ((*(0x3B0C4E9) & 1) != 0) {
                x19 = this;
                goto L_21DC638;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Fleet>()));
            *(0x3B0C4E9) = 1;
            L_21DC638:
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21DC668;
            t2 = Pixelfactor.IP.UI.Screens.Orders.Buttons.MergeWithFleetOrderButton.GetMergeFleetTargets(this);
            t3 = System.Linq.Enumerable.Count<object>(t2);
            x0 = (t3 > 0 ? 1 : 0);
            goto L_21DC66C;
            L_21DC668:
            x0 = 0;
            L_21DC66C:
            return x0;
        }

        // RVA: 0x21DC72C Offset: 0x21DC72C
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C4EA) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21DC780;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen.FleetPickedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MergeWithFleetOrderButton.OnFleetPicked()));
            IL2CPP_RUNTIME_CLASS_INIT("Select fleet to merge into..." /* string literal */);
            *(0x3B0C4EA) = 1;
            L_21DC780:
            if (*(0x3B067FC) != 0) goto L_21DC7A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21DC7A0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21DC844;
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.MergeWithFleetOrderButton.GetMergeFleetTargets(this);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen.FleetPickedHandler));
            if (x0 == 0) goto L_21DC844;
            Pixelfactor.IP.UI.Screens.FleetPicker.FleetPickerScreen.FleetPickedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MergeWithFleetOrderButton.OnFleetPicked()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFleetPicker(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t2, x0, 0, 0, "Select fleet to merge into..." /* string literal */, 0); // tail call
            return;
            L_21DC844:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DC848 Offset: 0x21DC848
        private void OnFleetPicked(FleetPickerScreen sender, bool result, FleetPickerItem pickedFleet)
        {
            if ((*(0x3B0C4EB) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                x2 = result;
                x20 = pickedFleet;
                x21 = result;
                x3 = pickedFleet;
                goto L_21DC880;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4EB) = 1;
            L_21DC880:
            local_c = 0;
            if ((result & 1) == 0) goto L_21DC928;
            if (pickedFleet == 0) goto L_21DC938;
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21DC938;
            }
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsFleetOrdered(MEM64(this + 0x28), MEM64(pickedFleet + 0x10));
            if ((t1 & 1) != 0) goto L_21DC928;
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x21 = 1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21DC8E0;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x21 = (1 != 0 ? 1 : 0);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21DC8E0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(pickedFleet + 0x10);
                x22 = MEM64(this + 0x28);
                goto L_21DC8F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(pickedFleet + 0x10);
            x22 = MEM64(this + 0x28);
            L_21DC8F8:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderMergeWithFleet(x22, x20, x21);
            if (MEM64(this + 0x30) == 0) goto L_21DC928;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21DC928:
            return;
            L_21DC938:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DC678 Offset: 0x21DC678
        private IEnumerable<Fleet> GetMergeFleetTargets()
        {
            if ((*(0x3B0C4EC) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Func<Fleet, bool>));
                goto L_21DC6C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MergeWithFleetOrderButton.<GetMergeFleetTargets>b__3_0()));
            *(0x3B0C4EC) = 1;
            x20 = &slot(typeof(System.Func<Fleet, bool>));
            L_21DC6C8:
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.GetOrderedPlayerFleets(1);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21DC728;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.MergeWithFleetOrderButton.<GetMergeFleetTargets>b__3_0()));
            return System.Linq.Enumerable.Where<object>(t1, x0); // tail call
            L_21DC728:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DC93C Offset: 0x21DC93C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21DC944 Offset: 0x21DC944
        private bool <GetMergeFleetTargets>b__3_0(Fleet e)
        {
            if ((*(0x3B0C4ED) & 1) != 0) {
                x1 = e;
                x19 = this;
                x20 = e;
                goto L_21DC980;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            *(0x3B0C4ED) = 1;
            L_21DC980:
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21DC9E4;
            }
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsFleetOrdered(MEM64(this + 0x28), e);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21DC9A0;
            }
            x0 = 0;
            goto L_21DC9D8;
            L_21DC9A0:
            if (e == 0) goto L_21DC9E4;
            if (MEM64(e + 0x128) == 0) goto L_21DC9E4;
            if (MEM64(this + 0x28) == 0) goto L_21DC9E4;
            t2 = System.Linq.Enumerable.Count<object>(MEM64(MEM64(this + 0x28) + 0x20));
            x0 = ((t2 + MEM32(MEM64(e + 0x128) + 0x18)) < 9 ? 1 : 0);
            L_21DC9D8:
            return x0;
            L_21DC9E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
