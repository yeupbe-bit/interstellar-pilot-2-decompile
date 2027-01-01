// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo
// TypeDefIndex: 2252
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo
{
    public class CargoTradeOption : DynamicCommsStageOption
    {
        // ---- Fields ----
        private ICommsController commsController; // 0x28
        private TradeType aiTradeType; // 0x30
        private List<CommsTradeCargoItem> <CargoItems>k__BackingField; // 0x38

        // ---- Methods ----

        // RVA: 0x213EC98 Offset: 0x213EC98
        public TradeType get_AITradeType()
        {
            return this.aiTradeType;
        }

        // RVA: 0x213ECA0 Offset: 0x213ECA0
        public void set_AITradeType(TradeType value)
        {
            this.aiTradeType = value;
            return;
        }

        // RVA: 0x213ECA8 Offset: 0x213ECA8
        public override void Select(ICommsController commsController)
        {
            if ((*(0x3B0BEBA) & 1) != 0) {
                x19 = this;
                x20 = commsController;
                goto L_213ED34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoTradeOption.CargoItemPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoTradeOption.<Select>b__5_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<CommsTradeCargoItem, CargoPickerItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<CargoPickerItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CommsTradeCargoItem, CargoPickerItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            IL2CPP_RUNTIME_CLASS_INIT("Select Cargo..." /* string literal */);
            *(0x3B0BEBA) = 1;
            L_213ED34:
            this.commsController = commsController;
            IL2CPP_WRITE_BARRIER((this + 0x28), commsController);
            if (MEM64((this + 0x28) + 0x10) == 0) goto L_213EE2C;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CommsTradeCargoItem, CargoPickerItem>));
            if (x0 == 0) goto L_213EE40;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoTradeOption.<Select>b__5_0()));
            t1 = System.Linq.Enumerable.Select<object, object>(MEM64((this + 0x28) + 0x10), x0);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler));
            if (x0 == 0) goto L_213EE40;
            Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoTradeOption.CargoItemPicked()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoPickerScreen(MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator) + 0xB8)), t2, x0, "Select Cargo..." /* string literal */, 0, 0); // tail call
            return;
            L_213EE2C:
            return;
            L_213EE40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213EE44 Offset: 0x213EE44
        private void CargoItemPicked(CargoPickerScreen sender, CargoPickerResult result)
        {
            if ((*(0x3B0BEBB) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = result;
                x20 = sender;
                x21 = result;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler));
                goto L_213EE94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoTradeOption.CargoItemPicked()));
            *(0x3B0BEBB) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler));
            L_213EE94:
            local_8 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_213EF24;
            Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.CargoPickerFinishedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoTradeOption.CargoItemPicked()));
            if (sender == 0) goto L_213EF24;
            Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerScreen.remove_Finished(sender, x0);
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoTradeOption.TryPickItemFromCargoPicker(this, result, (sp + 8));
            if ((t1 & 1) == 0) goto L_213EF04;
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1E8))(this, 0, MEM64(MEM64(this) + 0x1F0), x3, x4, x5, x6, x7);
            goto L_213EF10;
            L_213EF04:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(sender);
            L_213EF10:
            return;
            L_213EF24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213EF28 Offset: 0x213EF28
        private bool TryPickItemFromCargoPicker(CargoPickerResult result, out CommsTradeCargoItem selectedItem)
        {
            if ((*(0x3B0BEBC) & 1) != 0) {
                x1 = result;
                x19 = selectedItem;
                x2 = selectedItem;
                x20 = this;
                x21 = result;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoTradeOption.<>c__DisplayClass7_0));
                goto L_213EF90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<CommsTradeCargoItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CommsTradeCargoItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoTradeOption.<>c__DisplayClass7_0.<TryPickItemFromCargoPicker>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoTradeOption.<>c__DisplayClass7_0));
            *(0x3B0BEBC) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoTradeOption.<>c__DisplayClass7_0));
            L_213EF90:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_213F064;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = result;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), result);
            MEM64(selectedItem) = 0;
            IL2CPP_WRITE_BARRIER(selectedItem, 0);
            if (MEM64((x0 + 0x10)) == 0) goto L_213F04C;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CommsTradeCargoItem, bool>));
            if (x0 == 0) goto L_213F064;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoTradeOption.<>c__DisplayClass7_0.<TryPickItemFromCargoPicker>b__0()));
            t1 = System.Linq.Enumerable.FirstOrDefault<object>(this.<CargoItems>k__BackingField, x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_213F050;
            }
            if (MEM64((x0 + 0x10)) == 0) {
                x0 = t1;
                goto L_213F064;
            }
            MEM32(t1 + 0x1C) = MEM32(MEM64((x0 + 0x10)) + 0x18);
            MEM64(selectedItem) = t1;
            IL2CPP_WRITE_BARRIER(selectedItem, t1);
            x0 = 1;
            goto L_213F050;
            L_213F04C:
            x0 = 0;
            L_213F050:
            return x0;
            L_213F064:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213F070 Offset: 0x213F070
        protected virtual void OnCargoItemPicked(CommsTradeCargoItem cargoItem)
        {
            if ((*(0x3B0BEBD) & 1) != 0) {
                x1 = cargoItem;
                x20 = this;
                x21 = cargoItem;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.ConfirmCargoTradeStage));
                goto L_213F0C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.ConfirmCargoTradeStage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            *(0x3B0BEBD) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.ConfirmCargoTradeStage));
            L_213F0C4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_213F21C;
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.ConfirmCargoTradeStage.ctor(x0);
            MEM64(x0 + 0x28) = cargoItem;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), cargoItem);
            MEM32((x0 + 0x28) - 0x8) = this.aiTradeType;
            if (this.commsController == 0) goto L_213F21C;
            if (MEM16(MEM64(this.commsController) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
                x19 = x0;
                x21 = this.commsController;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
                goto L_213F134;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
            x10 = (MEM64(MEM64(this.commsController) + 0xB0) + 8);
            x19 = x0;
            x21 = this.commsController;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            x8 = MEM64(this.commsController);
            x9 = MEM16(MEM64(this.commsController) + 0x12A);
            L_213F11C:
            if (MEM64(x10 - 0x8) == x1) goto L_213F144;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213F11C;
            }
            L_213F134:
            il2cpp_helper_0xB00148(x21);
            goto L_213F154;
            L_213F144:
            x0 = ((x8 + (MEM32(x10) + 5)) + 0x138);
            L_213F154:
            t1 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x8 = t1;
                goto L_213F19C;
            }
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler);
                x8 = t1;
                goto L_213F220;
            }
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler)) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler);
                x8 = t1;
                goto L_213F220;
            }
            x8 = t1;
            L_213F19C:
            MEM64(x19 + 0x10) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x10), x8);
            if (this.commsController == 0) goto L_213F21C;
            if (MEM16(MEM64(this.commsController) + 0x12A) == 0) {
                x1 = MEM64(x22);
                x20 = this.commsController;
                goto L_213F1E4;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(this.commsController) + 0xB0) + 8);
            x20 = this.commsController;
            x8 = MEM64(this.commsController);
            x9 = MEM16(MEM64(this.commsController) + 0x12A);
            L_213F1CC:
            if (MEM64(x10 - 0x8) == x1) goto L_213F1F4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213F1CC;
            }
            L_213F1E4:
            il2cpp_helper_0xB00148(x20);
            goto L_213F200;
            L_213F1F4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_213F200:
            goto MEM64(x0); // indirect jump / switch
            L_213F21C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213F220:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x213F288 Offset: 0x213F288
        public List<CommsTradeCargoItem> get_CargoItems()
        {
            return this.<CargoItems>k__BackingField;
        }

        // RVA: 0x213F290 Offset: 0x213F290
        public void set_CargoItems(List<CommsTradeCargoItem> value)
        {
            this.<CargoItems>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x38), value); // tail call
            return;
        }

        // RVA: 0x213E58C Offset: 0x213E58C
        public void .ctor()
        {
            this.aiTradeType = 1;
            System.Object.ctor(this); // tail call
            return;
        }

        // RVA: 0x213F298 Offset: 0x213F298
        private CargoPickerItem <Select>b__5_0(CommsTradeCargoItem e)
        {
            if ((*(0x3B0BEBE) & 1) != 0) {
                x1 = e;
                x19 = this;
                x20 = e;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerItem));
                goto L_213F2EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerItem));
            IL2CPP_RUNTIME_CLASS_INIT("can be bought" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("can be sold" /* string literal */);
            *(0x3B0BEBE) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerItem));
            L_213F2EC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_213F368;
            Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerItem.ctor(x0);
            if (e == 0) goto L_213F368;
            MEM64(x0 + 0x10) = MEM64(e + 0x10);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(e + 0x10));
            MEM32(x0 + 0x18) = 1;
            MEM32(x0 + 0x1C) = MEM32(e + 0x1C);
            MEM64(x0 + 0x20) = MEM64((this.aiTradeType == 1 ? &slot("can be bought" /* string literal */) : &slot("can be sold" /* string literal */)));
            IL2CPP_WRITE_BARRIER((x0 + 0x20), MEM64((this.aiTradeType == 1 ? &slot("can be bought" /* string literal */) : &slot("can be sold" /* string literal */))));
            return x0;
            L_213F368:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
