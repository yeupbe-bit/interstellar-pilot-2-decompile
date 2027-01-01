// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 655
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class TradeCargoTypesOrderButton : OrderButton
    {
        // ---- Methods ----

        // RVA: 0x21E421C Offset: 0x21E421C
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21E4250;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21E425C;
            }
            if (MEM8(MEM64(this + 0x28) + 0x48) == 0) goto L_21E4250;
            x0 = (MEM8(MEM64(this + 0x28) + 0x49) != 0 ? 1 : 0);
            goto L_21E4254;
            L_21E4250:
            x0 = 0;
            L_21E4254:
            return x0;
            L_21E425C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E4260 Offset: 0x21E4260
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C553) & 1) != 0) {
                x19 = this;
                goto L_21E4298;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<MultiCargoPickerScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<OnButtonClick>b__1_0()));
            *(0x3B0C553) = 1;
            L_21E4298:
            Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OnButtonClick(this);
            if (*(0x3B067FC) != 0) goto L_21E42C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21E42C4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21E4328;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<MultiCargoPickerScreen>));
            if (x0 == 0) goto L_21E4328;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<OnButtonClick>b__1_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowMultiCargoPickerScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0); // tail call
            return;
            L_21E4328:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E432C Offset: 0x21E432C
        private void Screen_Finished(MultiCargoPickerScreen sender, MultiCargoPickerResult result)
        {
            if ((*(0x3B0C554) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = result;
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<>c__DisplayClass2_0));
                x21 = result;
                goto L_21E439C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<AutonomousTradeOrder>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<>c__DisplayClass2_0.<Screen_Finished>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<>c__DisplayClass2_0));
            *(0x3B0C554) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<>c__DisplayClass2_0));
            L_21E439C:
            local_c = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21E4490;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = result;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), result);
            if (MEM64((x0 + 0x10)) == 0) goto L_21E4470;
            if (MEM64(MEM64((x0 + 0x10)) + 0x10) == 0) goto L_21E4490;
            if (MEM32(MEM64(MEM64((x0 + 0x10)) + 0x10) + 0x18) < 1) goto L_21E4470;
            Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OnOrderIssuing(this, (sp + 12));
            il2cpp_helper_0xB0EBB0(typeof(System.Action<AutonomousTradeOrder>));
            if (x0 == 0) goto L_21E4490;
            System.Action<object>.ctor(x0, x0, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<>c__DisplayClass2_0.<Screen_Finished>b__0()));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = MEM64(this + 0x28);
                x22 = x0;
                goto L_21E4448;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = MEM64(this + 0x28);
            x22 = x0;
            L_21E4448:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderAutonomousTrade(x21, (x23 != 0 ? 1 : 0), x22);
            Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OnOrderIssued(this);
            goto L_21E447C;
            L_21E4470:
            Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OnOrderCancelled(this);
            L_21E447C:
            return;
            L_21E4490:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E449C Offset: 0x21E449C
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ctor(this); // tail call
            return;
        }

        // RVA: 0x21E44A4 Offset: 0x21E44A4
        private void <OnButtonClick>b__1_0(MultiCargoPickerScreen screen)
        {
            if ((*(0x3B0C555) & 1) != 0) {
                x0 = this;
                x1 = screen;
                x19 = screen;
                x20 = this;
                goto L_21E455C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.CargoPickerFinishedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<CargoClass, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<CargoClass, MultiCargoPickerItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, MultiCargoPickerItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MultiCargoPickerItem>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.Screen_Finished()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<>c.<OnButtonClick>b__1_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<>c.<OnButtonClick>b__1_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Select cargo types..." /* string literal */);
            *(0x3B0C555) = 1;
            L_21E455C:
            if (screen == 0) goto L_21E4790;
            if (MEM64(screen + 0xE0) == 0) {
                x0 = MEM64(screen + 0xE0);
                goto L_21E4790;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(screen + 0xE0)) + 0x5E8))(MEM64(screen + 0xE0), "Select cargo types..." /* string literal */, MEM64(MEM64(MEM64(screen + 0xE0)) + 0x5F0), x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.CargoPickerFinishedHandler));
            if (x0 == 0) goto L_21E4790;
            Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.CargoPickerFinishedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.Screen_Finished()));
            Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.add_Finished(screen, x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = MEM64(screen + 0xC0);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21E45D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = MEM64(screen + 0xC0);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21E45D8:
            if (*(0x3B067FB) != 0) goto L_21E45F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21E45F8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21E460C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21E460C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21E4790;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_TradableCargoClasses(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<>c) + 0xE0) != 0) {
                x20 = t2;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<>c));
                x8 = typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<>c);
                goto L_21E4644;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<>c));
            x20 = t2;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<>c));
            x8 = typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<>c);
            L_21E4644:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_21E46B0;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<CargoClass, string>));
                goto L_21E466C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<CargoClass, string>));
            x8 = MEM64(x23);
            L_21E466C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21E4790;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<>c.<OnButtonClick>b__1_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_21E46B0:
            t3 = System.Linq.Enumerable.OrderBy<object, object>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                x8 = MEM64(x23);
                goto L_21E46E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            x8 = MEM64(x23);
            L_21E46E4:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_21E4750;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<CargoClass, MultiCargoPickerItem>));
                goto L_21E470C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<CargoClass, MultiCargoPickerItem>));
            x8 = MEM64(x23);
            L_21E470C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21E4790;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.TradeCargoTypesOrderButton.<>c.<OnButtonClick>b__1_2()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_21E4750:
            t4 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            if (x19 == 0) {
                x0 = t4;
                goto L_21E4790;
            }
            System.Collections.Generic.List<object>.AddRange(x19, t4); // tail call
            return;
            L_21E4790:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
