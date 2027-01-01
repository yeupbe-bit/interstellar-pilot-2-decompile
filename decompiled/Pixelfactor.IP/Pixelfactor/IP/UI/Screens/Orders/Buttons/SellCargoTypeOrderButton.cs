// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 648
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class SellCargoTypeOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21E1D78 Offset: 0x21E1D78
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21E1DA8;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21E1DB4;
            }
            if (MEM8(MEM64(this + 0x28) + 0x48) == 0) goto L_21E1DA8;
            x0 = (MEM8(MEM64(this + 0x28) + 0x49) != 0 ? 1 : 0);
            goto L_21E1DAC;
            L_21E1DA8:
            x0 = 0;
            L_21E1DAC:
            return x0;
            L_21E1DB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E1DB8 Offset: 0x21E1DB8
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C540) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21E1DF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<MultiCargoPickerScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.<OnButtonClick>b__1_0()));
            *(0x3B0C540) = 1;
            L_21E1DF0:
            if (*(0x3B067FC) != 0) goto L_21E1E10;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21E1E10:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21E1E74;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<MultiCargoPickerScreen>));
            if (x0 == 0) goto L_21E1E74;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.<OnButtonClick>b__1_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowMultiCargoPickerScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0); // tail call
            return;
            L_21E1E74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E1E78 Offset: 0x21E1E78
        private void Screen_Finished(MultiCargoPickerScreen sender, MultiCargoPickerResult result)
        {
            if ((*(0x3B0C541) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = result;
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.<>c__DisplayClass2_0));
                x21 = result;
                goto L_21E1EE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SellCargoOrder>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.<>c__DisplayClass2_0.<Screen_Finished>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.<>c__DisplayClass2_0));
            *(0x3B0C541) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.<>c__DisplayClass2_0));
            L_21E1EE8:
            local_c = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21E1FF8;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = result;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), result);
            if (MEM64((x0 + 0x10)) == 0) goto L_21E1FC8;
            if (MEM64(MEM64((x0 + 0x10)) + 0x10) == 0) goto L_21E1FF8;
            if (MEM32(MEM64(MEM64((x0 + 0x10)) + 0x10) + 0x18) < 1) goto L_21E1FC8;
            local_c = 1;
            if (MEM64(this + 0x38) == 0) {
                x20 = x0;
                x21 = 1;
                x23 = &slot(typeof(System.Action<SellCargoOrder>));
                goto L_21E1F70;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            x20 = x0;
            x21 = (1 != 0 ? 1 : 0);
            x23 = &slot(typeof(System.Action<SellCargoOrder>));
            L_21E1F70:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_21E1FF8;
            System.Action<object>.ctor(x0, x20, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.<>c__DisplayClass2_0.<Screen_Finished>b__0()));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x22 = MEM64(this + 0x28);
                x23 = x0;
                goto L_21E1FB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x22 = MEM64(this + 0x28);
            x23 = x0;
            L_21E1FB4:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderSellCargo(x22, x21, x23);
            L_21E1FC8:
            if (MEM64(this + 0x30) == 0) goto L_21E1FE4;
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21E1FE4:
            return;
            L_21E1FF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E2004 Offset: 0x21E2004
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21E200C Offset: 0x21E200C
        private void <OnButtonClick>b__1_0(MultiCargoPickerScreen screen)
        {
            if ((*(0x3B0C542) & 1) != 0) {
                x0 = this;
                x1 = screen;
                x19 = screen;
                x20 = this;
                goto L_21E20B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.CargoPickerFinishedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<CargoClass, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<CargoClass, MultiCargoPickerItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, MultiCargoPickerItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MultiCargoPickerItem>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.Screen_Finished()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.<>c.<OnButtonClick>b__1_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.<>c.<OnButtonClick>b__1_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Select cargo types..." /* string literal */);
            *(0x3B0C542) = 1;
            L_21E20B8:
            if (screen == 0) goto L_21E22A4;
            if (MEM64(screen + 0xE0) == 0) {
                x0 = MEM64(screen + 0xE0);
                goto L_21E22A4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(screen + 0xE0)) + 0x5E8))(MEM64(screen + 0xE0), "Select cargo types..." /* string literal */, MEM64(MEM64(MEM64(screen + 0xE0)) + 0x5F0), x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.CargoPickerFinishedHandler));
            if (x0 == 0) goto L_21E22A4;
            Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.CargoPickerFinishedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.Screen_Finished()));
            Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.add_Finished(screen, x0);
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21E22A4;
            }
            t2 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.GetAllCargoTypes(MEM64(this + 0x28));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.<>c) + 0xE0) != 0) {
                x19 = MEM64(screen + 0xC0);
                x20 = t2;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.<>c));
                x8 = typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.<>c);
                goto L_21E2158;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.<>c));
            x19 = MEM64(screen + 0xC0);
            x20 = t2;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.<>c));
            x8 = typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.<>c);
            L_21E2158:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_21E21C4;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<CargoClass, string>));
                goto L_21E2180;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<CargoClass, string>));
            x8 = MEM64(x23);
            L_21E2180:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21E22A4;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.<>c.<OnButtonClick>b__1_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_21E21C4:
            t3 = System.Linq.Enumerable.OrderBy<object, object>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                x8 = MEM64(x23);
                goto L_21E21F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            x8 = MEM64(x23);
            L_21E21F8:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_21E2264;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<CargoClass, MultiCargoPickerItem>));
                goto L_21E2220;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<CargoClass, MultiCargoPickerItem>));
            x8 = MEM64(x23);
            L_21E2220:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21E22A4;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.SellCargoTypeOrderButton.<>c.<OnButtonClick>b__1_2()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_21E2264:
            t4 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            if (x19 == 0) {
                x0 = t4;
                goto L_21E22A4;
            }
            System.Collections.Generic.List<object>.AddRange(x19, t4); // tail call
            return;
            L_21E22A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
